using Azure.AI.DocumentIntelligence;
using System.Text.RegularExpressions;

namespace OCRAzure
{
    // Classe para representar um par chave-valor
    public class KeyValueField
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public bool HasKey { get; set; } = false;
        public int LineNumber { get; set; }
        public string OriginalText { get; set; } = string.Empty;
    }

    public static class KeyValueExtractor
    {
        public static List<KeyValueField> ExtractKeyValuePairs(AnalyzeResult result)
        {
            var keyValuePairs = new List<KeyValueField>();
            
            if (result.Pages == null) return keyValuePairs;
            
            var allLines = new List<string>();
            
            // Coletar todas as linhas não vazias
            foreach (var page in result.Pages)
            {
                if (page.Lines == null) continue;
                
                foreach (var line in page.Lines)
                {
                    var text = line.Content?.Trim() ?? "";
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        allLines.Add(text);
                    }
                }
            }
            
            // Estratégia melhorada: processar em pares inteligentes
            int lineNumber = 0;
            
            for (int i = 0; i < allLines.Count; i++)
            {
                lineNumber++;
                var currentLine = allLines[i];
                
                // 1. Primeiro tentar identificar campo na própria linha (ex: "Nome: João")
                var sameLineField = TryParseSameLine(currentLine, lineNumber);
                if (sameLineField != null)
                {
                    keyValuePairs.Add(sameLineField);
                    continue;
                }
                
                // 2. Verificar se é um rótulo seguido de valor na próxima linha
                if (i + 1 < allLines.Count)
                {
                    var nextLine = allLines[i + 1];
                    var adjacentField = TryParseAdjacentLines(currentLine, nextLine, lineNumber);
                    if (adjacentField != null)
                    {
                        keyValuePairs.Add(adjacentField);
                        i++; // Pular próxima linha
                        continue;
                    }
                }
                
                // 3. Se não conseguiu identificar como campo, marcar como conteúdo livre
                // mas só se não for um rótulo óbvio sem valor
                if (!IsObviousLabel(currentLine))
                {
                    var field = new KeyValueField
                    {
                        Key = $"CAMPO_LINHA_{lineNumber}",
                        Value = currentLine,
                        HasKey = false,
                        LineNumber = lineNumber,
                        OriginalText = currentLine
                    };
                    keyValuePairs.Add(field);
                }
            }
            
            return keyValuePairs;
        }

        private static KeyValueField? TryParseSameLine(string line, int lineNumber)
        {
            // Tentar identificar campo:valor na mesma linha
            var patterns = new[]
            {
                @"^(.+?)\s*:\s*(.+)$",           // Campo: Valor
                @"^(.+?)\s*[-–]\s*(.+)$",       // Campo - Valor
                @"^(.+?)\s*=\s*(.+)$",          // Campo = Valor
                @"^(.+?)\s*\|\s*(.+)$"          // Campo | Valor
            };
            
            foreach (var pattern in patterns)
            {
                var match = Regex.Match(line, pattern);
                if (match.Success)
                {
                    var key = match.Groups[1].Value.Trim();
                    var value = match.Groups[2].Value.Trim();
                    
                    if (IsValidFieldName(key) && !string.IsNullOrWhiteSpace(value))
                    {
                        return new KeyValueField
                        {
                            Key = NormalizeFieldKey(key),
                            Value = value,
                            HasKey = true,
                            LineNumber = lineNumber,
                            OriginalText = line
                        };
                    }
                }
            }
            
            // Tentar padrão "Campo Valor" (sem separador óbvio) apenas para campos conhecidos
            var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length >= 2)
            {
                // Testar diferentes combinações de palavras como chave
                for (int keyLength = 1; keyLength <= Math.Min(4, words.Length - 1); keyLength++)
                {
                    var potentialKey = string.Join(" ", words.Take(keyLength));
                    var potentialValue = string.Join(" ", words.Skip(keyLength));
                    
                    if (IsKnownFieldName(potentialKey) && !string.IsNullOrWhiteSpace(potentialValue))
                    {
                        return new KeyValueField
                        {
                            Key = NormalizeFieldKey(potentialKey),
                            Value = potentialValue.Trim(),
                            HasKey = true,
                            LineNumber = lineNumber,
                            OriginalText = line
                        };
                    }
                }
            }
            
            return null;
        }

        private static KeyValueField? TryParseAdjacentLines(string labelLine, string valueLine, int lineNumber)
        {
            // Verificar se a primeira linha é um rótulo válido e a segunda é um valor
            if (IsKnownFieldName(labelLine) && !IsKnownFieldName(valueLine))
            {
                return new KeyValueField
                {
                    Key = NormalizeFieldKey(labelLine.Trim()),
                    Value = valueLine.Trim(),
                    HasKey = true,
                    LineNumber = lineNumber,
                    OriginalText = $"{labelLine} -> {valueLine}"
                };
            }
            
            return null;
        }

        private static bool IsObviousLabel(string line)
        {
            // Verificar se é um rótulo óbvio que não deveria ser incluído como conteúdo livre
            var cleanLine = line.Trim().ToUpper();
            
            var obviousLabels = new[]
            {
                "NOME", "NOME DO PAI", "NOME DA MAE", "NOME DA MÃE", "PAI", "MAE", "MÃE",
                "CPF", "RG", "RENACH", "DATA", "DATA NASCIMENTO", "DATA DE NASCIMENTO",
                "TELEFONE", "EMAIL", "ENDERECO", "ENDEREÇO", "CEP", "CIDADE", "ESTADO",
                "DETRAN", "CATEGORIA", "VALIDADE", "ORGAO EMISSOR", "ÓRGÃO EMISSOR",
                "REQUERENTE", "SOLICITACAO", "SOLICITAÇÃO"
            };
            
            return obviousLabels.Contains(cleanLine);
        }

        private static bool IsKnownFieldName(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            
            var cleanText = text.Trim().ToUpper();
            
            var knownFields = new[]
            {
                // Campos de identificação
                "NOME", "NOME DO PAI", "NOME DA MAE", "NOME DA MÃE", "PAI", "MAE", "MÃE",
                
                // Documentos
                "CPF", "RG", "RENACH", "REGISTRO", "NUMERO", "NÚMERO", "CODIGO", "CÓDIGO",
                
                // Datas
                "DATA", "DATA NASCIMENTO", "DATA DE NASCIMENTO", "NASCIMENTO",
                "DATA DA SOLICITACAO", "DATA DA SOLICITAÇÃO", "DATA SOLICITACAO", "DATA SOLICITAÇÃO",
                "VALIDADE", "VENCIMENTO",
                
                // Contato
                "TELEFONE", "CELULAR", "EMAIL", "ENDERECO", "ENDEREÇO", 
                "CEP", "CIDADE", "ESTADO", "UF", "PAIS", "PAÍS",
                
                // Específicos
                "DETRAN", "CATEGORIA", "CLASSE", "ORGAO EMISSOR", "ÓRGÃO EMISSOR",
                "REQUERENTE", "CANDIDATO", "SOLICITANTE", "PROFISSAO", "PROFISSÃO"
            };
            
            return knownFields.Contains(cleanText);
        }

        private static bool IsValidFieldName(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;
            if (key.Length > 50) return false; // Muito longo para ser campo
            
            // Verificar se não é um valor óbvio (como números, datas, etc.)
            if (Regex.IsMatch(key, @"^\d+$")) return false; // Apenas números
            if (Regex.IsMatch(key, @"^\d{2}/\d{2}/\d{4}$")) return false; // Data
            if (Regex.IsMatch(key, @"^\d{3}\.\d{3}\.\d{3}-\d{2}$")) return false; // CPF
            
            return true;
        }

        private static KeyValueField ParseLineForKeyValue(string text, int lineNumber)
        {
            var field = new KeyValueField
            {
                LineNumber = lineNumber,
                OriginalText = text
            };
            
            // Padrões comuns para identificar campos chave-valor
            var patterns = new[]
            {
                // Padrão: "Campo: Valor" ou "Campo : Valor"
                @"^(.+?)\s*:\s*(.+)$",
                // Padrão: "Campo - Valor" ou "Campo – Valor" 
                @"^(.+?)\s*[-–]\s*(.+)$",
                // Padrão: "Campo = Valor"
                @"^(.+?)\s*=\s*(.+)$",
                // Padrão: "Campo|Valor"
                @"^(.+?)\s*\|\s*(.+)$",
                // Padrão com underline: "Campo _____ Valor"
                @"^(.+?)\s*_{3,}\s*(.+)$",
                // Padrão com pontos: "Campo ..... Valor"
                @"^(.+?)\s*\.{3,}\s*(.+)$",
                // Padrão para campos em linhas separadas (campo seguido de valor na próxima verificação)
                @"^([A-ZÁÊÇÕÜ\s]{3,30})$"
            };
            
            foreach (var pattern in patterns)
            {
                var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    var potentialKey = match.Groups[1].Value.Trim();
                    var potentialValue = match.Groups[2].Value.Trim();
                    
                    // Verificar se parece realmente com um campo (chave não muito longa e valor não vazio)
                    if (IsValidKey(potentialKey) && !string.IsNullOrWhiteSpace(potentialValue))
                    {
                        field.Key = NormalizeFieldKey(CleanKey(potentialKey));
                        field.Value = potentialValue.Trim();
                        field.HasKey = true;
                        return field;
                    }
                }
            }
            
            // Se não encontrou padrão, verificar se é um campo com nome mas sem separador óbvio
            if (CouldBeFieldWithoutSeparator(text))
            {
                var parts = SplitFieldWithoutSeparator(text);
                if (parts.HasValue)
                {
                    field.Key = NormalizeFieldKey(parts.Value.Key);
                    field.Value = parts.Value.Value.Trim();
                    field.HasKey = true;
                    return field;
                }
            }
            
            // Campo sem nome identificado - usar linha como valor
            field.Key = $"CAMPO_LINHA_{lineNumber}";
            field.Value = text;
            field.HasKey = false;
            
            return field;
        }

        private static bool IsValidKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;
            
            // Chave muito longa provavelmente não é um nome de campo
            if (key.Length > 50) return false;
            
            // Verificar se contém palavras que indicam ser um nome de campo
            var fieldIndicators = new[] { 
                // Campos básicos
                "nome", "data", "cpf", "rg", "telefone", "email", "cep", "endereço", "endereco",
                // Campos do documento de exemplo
                "nome do pai", "pai", "nome da mae", "nome da mãe", "mae", "mãe", "renach", "nascimento",
                // Campos gerais
                "numero", "número", "código", "codigo", "valor", "total", "documento", "sexo", "idade",
                "estado", "cidade", "bairro", "rua", "avenida", "empresa", "cargo", "salario", "salário", 
                "matricula", "matrícula", "requerente", "candidato", "categoria", "validade", "registro",
                "orgao", "órgão", "emissor", "emissao", "emissão", "local", "nacionalidade", "profissao", "profissão"
            };
            var keyLower = key.ToLower();
            
            // Se contém indicadores de campo, é válida
            if (fieldIndicators.Any(indicator => keyLower.Contains(indicator))) return true;
            
            // Se tem formato de campo (poucas palavras, sem números no meio)
            var words = key.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length <= 3 && !Regex.IsMatch(key, @"\d+\s+\d+")) return true;
            
            return false;
        }

        private static string CleanKey(string key)
        {
            // Remover caracteres especiais do final
            return key.TrimEnd(':', '-', '=', '|', '.', '_').Trim();
        }

        private static string NormalizeFieldKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return key;
            
            var normalizedKey = key.ToUpper().Trim();
            
            // Mapeamento de campos para nomes padronizados
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // Campos básicos
                {"NOME", "NOME"},
                {"NOME DO PAI", "NOME_DO_PAI"},
                {"PAI", "NOME_DO_PAI"},
                {"NOME DA MAE", "NOME_DA_MAE"},
                {"NOME DA MÃE", "NOME_DA_MAE"},
                {"MAE", "NOME_DA_MAE"},
                {"MÃE", "NOME_DA_MAE"},
                
                // Documentos
                {"CPF", "CPF"},
                {"RG", "RG"},
                {"RENACH", "RENACH"},
                {"REGISTRO", "REGISTRO"},
                
                // Datas
                {"DATA NASCIMENTO", "DATA_NASCIMENTO"},
                {"DATA DE NASCIMENTO", "DATA_NASCIMENTO"},
                {"NASCIMENTO", "DATA_NASCIMENTO"},
                {"DATA DA SOLICITACAO", "DATA_DA_SOLICITACAO"},
                {"DATA SOLICITACAO", "DATA_DA_SOLICITACAO"},
                {"DATA", "DATA"},
                
                // Contato
                {"TELEFONE", "TELEFONE"},
                {"EMAIL", "EMAIL"},
                {"ENDERECO", "ENDERECO"},
                {"ENDEREÇO", "ENDERECO"},
                {"CEP", "CEP"},
                {"CIDADE", "CIDADE"},
                {"ESTADO", "ESTADO"},
                
                // Outros
                {"REQUERENTE", "REQUERENTE"},
                {"CATEGORIA", "CATEGORIA"},
                {"VALIDADE", "VALIDADE"},
                {"ORGAO EMISSOR", "ORGAO_EMISSOR"},
                {"ÓRGÃO EMISSOR", "ORGAO_EMISSOR"},
                {"LOCAL", "LOCAL"},
                {"NACIONALIDADE", "NACIONALIDADE"},
                {"PROFISSAO", "PROFISSAO"},
                {"PROFISSÃO", "PROFISSAO"}
            };
            
            // Verificar se existe mapeamento direto
            if (fieldMappings.TryGetValue(normalizedKey, out var mappedKey))
            {
                return mappedKey;
            }
            
            // Se não encontrou mapeamento, normalizar o nome
            return normalizedKey
                .Replace(" DO ", "_DO_")
                .Replace(" DA ", "_DA_")
                .Replace(" DE ", "_DE_")
                .Replace(" ", "_")
                .Replace("Ã", "A")
                .Replace("Ç", "C")
                .Replace("É", "E")
                .Replace("Ê", "E")
                .Replace("Í", "I")
                .Replace("Ó", "O")
                .Replace("Õ", "O")
                .Replace("Ú", "U")
                .Replace("Ü", "U");
        }

        private static bool CouldBeFieldWithoutSeparator(string text)
        {
            // Verificar se a linha pode conter um campo sem separador óbvio
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            if (words.Length < 2) return false;
            
            var textLower = text.ToLower();
            
            // Verificar campos compostos como "nome do pai", "nome da mãe"
            var compositeFieldNames = new[] { 
                "nome do pai", "nome da mae", "nome da mãe", "data de nascimento", 
                "data nascimento", "local nascimento", "orgao emissor", "órgão emissor"
            };
            
            foreach (var compositeField in compositeFieldNames)
            {
                if (textLower.StartsWith(compositeField + " "))
                    return true;
            }
            
            // Verificar campos simples
            var firstWord = words[0].ToLower();
            var fieldNames = new[] { 
                "nome", "cpf", "rg", "data", "telefone", "email", "cep", "endereco", "endereço", 
                "renach", "codigo", "número", "nascimento", "sexo", "idade", "profissao", "profissão", 
                "empresa", "cargo", "matricula", "matrícula", "requerente", "categoria", "pai", "mae", "mãe"
            };
            
            return fieldNames.Contains(firstWord);
        }

        private static (string Key, string Value)? SplitFieldWithoutSeparator(string text)
        {
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            if (words.Length < 2) return null;
            
            var textLower = text.ToLower();
            
            // Verificar campos compostos primeiro (ex: "NOME DO PAI Pai do Candidato")
            var compositeFields = new Dictionary<string, int>
            {
                { "nome do pai", 3 },
                { "nome da mae", 3 },
                { "nome da mãe", 3 },
                { "data de nascimento", 3 },
                { "data nascimento", 2 },
                { "local nascimento", 2 },
                { "orgao emissor", 2 },
                { "órgão emissor", 2 }
            };
            
            foreach (var composite in compositeFields)
            {
                if (textLower.StartsWith(composite.Key + " "))
                {
                    var keyWordsCount = composite.Value;
                    if (words.Length > keyWordsCount)
                    {
                        var key = string.Join(" ", words.Take(keyWordsCount));
                        var value = string.Join(" ", words.Skip(keyWordsCount));
                        return (key, value);
                    }
                }
            }
            
            // Para campos simples, primeira palavra como chave, resto como valor
            var simpleKey = words[0];
            var simpleValue = string.Join(" ", words.Skip(1));
            
            return (simpleKey, simpleValue);
        }

        private static bool CouldBeFieldLabel(string text)
        {
            // Verificar se uma linha parece ser apenas um rótulo de campo
            // (sem valor associado na mesma linha)
            
            if (string.IsNullOrWhiteSpace(text)) return false;
            
            var textLower = text.ToLower().Trim();
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            // Rótulos comuns de formulários
            var fieldLabels = new[] {
                "nome", "nome do pai", "nome da mae", "nome da mãe", "cpf", "rg", 
                "renach", "data nascimento", "data de nascimento", "telefone", 
                "email", "endereco", "endereço", "cep", "cidade", "estado", 
                "requerente", "categoria", "validade", "orgao emissor", "órgão emissor",
                "local", "nacionalidade", "profissao", "profissão", "empresa", "cargo"
            };
            
            // Verificar se é exatamente um rótulo conhecido
            if (fieldLabels.Contains(textLower)) return true;
            
            // Verificar se tem características de rótulo:
            // - Poucas palavras (1-4)
            // - Todas em maiúscula ou com primeira letra maiúscula
            // - Não contém números longos (CPF, telefone, etc.)
            if (words.Length <= 4 && 
                !Regex.IsMatch(text, @"\d{8,}") && // Não tem sequências longas de números
                !Regex.IsMatch(text, @"\d{2}/\d{2}/\d{4}") && // Não é uma data
                (text == text.ToUpper() || words.All(w => char.IsUpper(w[0])))) // Maiúscula
            {
                return true;
            }
            
            return false;
        }

        public static void DisplayKeyValuePairs(List<KeyValueField> keyValuePairs)
        {
            Console.WriteLine("\n🔑 === DADOS ESTRUTURADOS (CHAVE-VALOR) ===\n");
            
            var fieldsWithKeys = keyValuePairs.Where(f => f.HasKey).ToList();
            var fieldsWithoutKeys = keyValuePairs.Where(f => !f.HasKey).ToList();
            
            if (fieldsWithKeys.Any())
            {
                Console.WriteLine("📝 Campos Identificados:");
                Console.WriteLine(new string('-', 60));
                
                foreach (var field in fieldsWithKeys)
                {
                    Console.WriteLine($"🔸 {field.Key}: {field.Value}");
                }
                
                Console.WriteLine();
            }
            
            if (fieldsWithoutKeys.Any())
            {
                Console.WriteLine("📄 Conteúdo sem Rótulo:");
                Console.WriteLine(new string('-', 60));
                
                foreach (var field in fieldsWithoutKeys)
                {
                    Console.WriteLine($"• Linha {field.LineNumber}: {field.Value}");
                }
                
                Console.WriteLine();
            }
            
            // Estatísticas
            Console.WriteLine($"📊 Estatísticas:");
            Console.WriteLine($"   Total de linhas processadas: {keyValuePairs.Count}");
            Console.WriteLine($"   Campos com rótulo: {fieldsWithKeys.Count}");
            Console.WriteLine($"   Campos sem rótulo: {fieldsWithoutKeys.Count}");
            
            if (keyValuePairs.Count > 0)
            {
                Console.WriteLine($"   Taxa de identificação: {(fieldsWithKeys.Count / (double)keyValuePairs.Count * 100):F1}%");
            }
        }
        
        public static string GenerateKeyValueReport(List<KeyValueField> keyValuePairs)
        {
            var report = new System.Text.StringBuilder();
            
            report.AppendLine("=== RELATÓRIO DE DADOS ESTRUTURADOS ===");
            report.AppendLine($"Data/Hora: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            report.AppendLine();
            
            var fieldsWithKeys = keyValuePairs.Where(f => f.HasKey).ToList();
            var fieldsWithoutKeys = keyValuePairs.Where(f => !f.HasKey).ToList();
            
            if (fieldsWithKeys.Any())
            {
                report.AppendLine("CAMPOS IDENTIFICADOS:");
                report.AppendLine(new string('-', 40));
                
                foreach (var field in fieldsWithKeys)
                {
                    report.AppendLine($"{field.Key}: {field.Value}");
                }
                
                report.AppendLine();
            }
            
            if (fieldsWithoutKeys.Any())
            {
                report.AppendLine("CONTEÚDO SEM RÓTULO:");
                report.AppendLine(new string('-', 40));
                
                foreach (var field in fieldsWithoutKeys)
                {
                    report.AppendLine($"Linha {field.LineNumber}: {field.Value}");
                }
                
                report.AppendLine();
            }
            
            report.AppendLine("ESTATÍSTICAS:");
            report.AppendLine($"Total de linhas: {keyValuePairs.Count}");
            report.AppendLine($"Campos com rótulo: {fieldsWithKeys.Count}");
            report.AppendLine($"Campos sem rótulo: {fieldsWithoutKeys.Count}");
            
            if (keyValuePairs.Count > 0)
            {
                report.AppendLine($"Taxa de identificação: {(fieldsWithKeys.Count / (double)keyValuePairs.Count * 100):F1}%");
            }
            
            return report.ToString();
        }
        
        public static string GenerateJsonOutput(List<KeyValueField> keyValuePairs)
        {
            var fieldsWithKeys = keyValuePairs.Where(f => f.HasKey).ToList();
            var jsonBuilder = new System.Text.StringBuilder();
            
            jsonBuilder.AppendLine("{");
            
            for (int i = 0; i < fieldsWithKeys.Count; i++)
            {
                var field = fieldsWithKeys[i];
                var isLast = i == fieldsWithKeys.Count - 1;
                
                jsonBuilder.Append($"  \"{field.Key}\": \"{EscapeJsonString(field.Value)}\"");
                
                if (!isLast)
                {
                    jsonBuilder.AppendLine(",");
                }
                else
                {
                    jsonBuilder.AppendLine();
                }
            }
            
            jsonBuilder.AppendLine("}");
            
            return jsonBuilder.ToString();
        }
        
        private static string EscapeJsonString(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            
            return input
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }
        
        public static void DisplayJsonOutput(List<KeyValueField> keyValuePairs)
        {
            Console.WriteLine("\n📄 === SAÍDA JSON ESTRUTURADA ===\n");
            
            var jsonOutput = GenerateJsonOutput(keyValuePairs);
            Console.WriteLine(jsonOutput);
            
            // Mostrar também estatísticas
            var fieldsWithKeys = keyValuePairs.Where(f => f.HasKey).ToList();
            var fieldsWithoutKeys = keyValuePairs.Where(f => !f.HasKey).ToList();
            
            Console.WriteLine($"📊 Campos extraídos: {fieldsWithKeys.Count}");
            Console.WriteLine($"📋 Dados não estruturados: {fieldsWithoutKeys.Count}");
            
            if (keyValuePairs.Count > 0)
            {
                Console.WriteLine($"🎯 Taxa de estruturação: {(fieldsWithKeys.Count / (double)keyValuePairs.Count * 100):F1}%");
            }
        }
    }
}