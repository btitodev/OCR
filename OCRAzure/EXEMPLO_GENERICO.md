# 🧪 Exemplo de Uso - Sistema OCR Genérico

## 📋 Código Atual (Program.cs)

```csharp
using OCRAzure;

// Configurações do Azure OCR
string endpoint = "https://r-ocrecmcin.cognitiveservices.azure.com/";
string apiKey = "SUA_API_KEY_AQUI"; // Substitua pela sua API Key
string modelId = "prebuilt-read";

// Caminho do documento - substitua pelo seu arquivo
string documentPath = @"documento_teste.pdf"; // Coloque seu arquivo aqui

try
{
    // Criar instância do processador OCR
    var ocrProcessor = new OcrProcessor(endpoint, apiKey, modelId);
    
    // Processar o documento
    var result = await ocrProcessor.ProcessDocumentAsync(documentPath);
    
    if (result.Success)
    {
        Console.WriteLine("\n🎯 Processamento concluído com sucesso!");
        Console.WriteLine($"📊 Total de campos extraídos: {result.KeyValuePairs?.Count(kv => kv.HasKey) ?? 0}");
        Console.WriteLine($"⏱️ Tempo de processamento: {result.ProcessingTime.TotalSeconds:F2}s");
        Console.WriteLine($"📄 Arquivo processado: {result.FileSizeBytes / 1024.0:F1} KB");
        
        // Exibir JSON resumido se houver dados estruturados
        if (result.KeyValuePairs?.Any(kv => kv.HasKey) == true)
        {
            Console.WriteLine("\n📄 Dados estruturados disponíveis nos arquivos gerados!");
        }
    }
    else
    {
        Console.WriteLine($"❌ Falha no processamento: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Erro crítico: {ex.Message}");
}

Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();
```

## 🎯 **Como Personalizar**

### **1. Configurar suas Credenciais:**
```csharp
string endpoint = "https://seu-recurso.cognitiveservices.azure.com/";
string apiKey = "sua-chave-real-aqui";
```

### **2. Definir seu Documento:**
```csharp
string documentPath = @"C:\Documentos\meu_arquivo.pdf";
// ou
string documentPath = @".\documento_local.jpg";
```

### **3. Escolher Modelo (Opcional):**
```csharp
// Para OCR básico (padrão)
string modelId = "prebuilt-read";

// Para documentos estruturados
string modelId = "prebuilt-document";

// Para formulários complexos
string modelId = "prebuilt-layout";
```

## 📊 **Exemplo de Saída no Console**

```
=== Cliente OCR Azure Document Intelligence ===
Endpoint: https://seu-recurso.cognitiveservices.azure.com/
Modelo: prebuilt-read
Documento: documento_teste.pdf

📋 Informações do arquivo:
   Nome: documento_teste.pdf
   Tamanho: 248,932 bytes (243.10 KB / 0.24 MB)
   Criado em: 06/10/2025 15:30:45
   Modificado em: 06/10/2025 15:35:12

🔄 Carregando documento...
📤 Enviando documento para análise OCR...
⏳ Aguardando resultado da análise...
✅ Análise concluída!

⏱️ Métricas de Performance:
   Tempo total: 3.21 segundos
   Tempo de upload e processamento: 2.87 segundos
   Taxa de processamento: 0.07 MB/s
   Velocidade: 76 KB/s

📊 === RESULTADOS DO OCR ===

📄 Arquivo: documento_teste.pdf
📦 Tamanho: 248,932 bytes (243.10 KB / 0.24 MB)
⏱️ Tempo de processamento: 3.21 segundos
🚀 Velocidade: 76 KB/s
📑 Páginas analisadas: 2

--- Página 1 ---
Dimensões: 612.0 x 792.0
Linhas encontradas: 15
Palavras encontradas: 45

📝 Texto extraído:
==================================================
DOCUMENTO EXEMPLO
Nome: João Silva Santos
CPF: 123.456.789-01
Data de Nascimento: 15/03/1985
Telefone: (11) 99999-8888
==================================================

🔑 === DADOS ESTRUTURADOS (CHAVE-VALOR) ===

📝 Campos Identificados:
------------------------------------------------------------
🔸 NOME: João Silva Santos
🔸 CPF: 123.456.789-01
🔸 DATA_NASCIMENTO: 15/03/1985
🔸 TELEFONE: (11) 99999-8888

📊 Estatísticas:
   Total de linhas processadas: 15
   Campos com rótulo: 4
   Campos sem rótulo: 11
   Taxa de identificação: 26.7%

📄 === SAÍDA JSON ESTRUTURADA ===

{
  "NOME": "João Silva Santos",
  "CPF": "123.456.789-01",
  "DATA_NASCIMENTO": "15/03/1985",
  "TELEFONE": "(11) 99999-8888"
}

📊 Campos extraídos: 4
📋 Dados não estruturados: 11
🎯 Taxa de estruturação: 26.7%

💾 Resultado completo salvo em: ocr_resultado_documento_teste_20251006_153045.txt
📄 Arquivo JSON salvo em: json_resultado_documento_teste_20251006_153045.json

✨ Processo concluído com sucesso!

🎯 Processamento concluído com sucesso!
📊 Total de campos extraídos: 4
⏱️ Tempo de processamento: 3.21s
📄 Arquivo processado: 243.1 KB

📄 Dados estruturados disponíveis nos arquivos gerados!

Pressione qualquer tecla para sair...
```

## 📁 **Arquivos Gerados**

### **1. Relatório Completo (.txt):**
```
=== RESULTADO OCR AZURE DOCUMENT INTELLIGENCE ===
Data/Hora: 06/10/2025 15:30:45
Arquivo Original: documento_teste.pdf
Tamanho do Arquivo: 248,932 bytes (243.10 KB / 0.24 MB)
Tempo de Processamento: 3.21 segundos
Velocidade de Processamento: 76 KB/s
Páginas: 2

--- PÁGINA 1 ---
Dimensões: 612.0 x 792.0
Linhas: 15
Palavras: 45

DOCUMENTO EXEMPLO
Nome: João Silva Santos
CPF: 123.456.789-01
Data de Nascimento: 15/03/1985
Telefone: (11) 99999-8888
...

=== TEXTO COMPLETO ===
DOCUMENTO EXEMPLO Nome: João Silva Santos CPF: 123.456.789-01...

=== RELATÓRIO DE DADOS ESTRUTURADOS ===
CAMPOS IDENTIFICADOS:
----------------------------------------
NOME: João Silva Santos
CPF: 123.456.789-01
DATA_NASCIMENTO: 15/03/1985
TELEFONE: (11) 99999-8888

=== SAÍDA JSON ESTRUTURADA ===
{
  "NOME": "João Silva Santos",
  "CPF": "123.456.789-01",
  "DATA_NASCIMENTO": "15/03/1985",
  "TELEFONE": "(11) 99999-8888"
}
```

### **2. Arquivo JSON Puro (.json):**
```json
{
  "NOME": "João Silva Santos",
  "CPF": "123.456.789-01",
  "DATA_NASCIMENTO": "15/03/1985",
  "TELEFONE": "(11) 99999-8888"
}
```

## 🚀 **Próximos Passos**

1. **Substitua** as credenciais pelas suas reais
2. **Coloque** seu documento na pasta
3. **Execute** com `dotnet run`
4. **Verifique** os arquivos gerados
5. **Use** o JSON para integração

O sistema está completamente genérico e pronto para qualquer documento! 🎯