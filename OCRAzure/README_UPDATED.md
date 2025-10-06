# 📄 Cliente OCR Azure Document Intelligence

Este projeto implementa um cliente completo para extração de texto e dados estruturados usando Azure Document Intelligence.

## 🎯 Funcionalidades

### ✅ **OCR Avançado**
- Extração de texto de imagens (JPG, PNG, BMP, TIFF)
- Processamento de documentos PDF
- Suporte a múltiplas páginas
- Métricas de performance (tempo, velocidade)

### 🔑 **Estruturação Inteligente de Dados**
- **Identificação automática** de campos chave-valor
- **Normalização** de nomes de campos
- **Saída JSON** estruturada para integração
- **Tratamento de campos sem rótulo**

### 📊 **Relatórios Completos**
- Texto completo extraído
- Dados estruturados em pares chave-valor
- Saída JSON padronizada
- Estatísticas de processamento

## ⚙️ Configuração

### 1. **Configurar Credenciais Azure**
Edite o arquivo `Program.cs`:
```csharp
string endpoint = "https://seu-recurso.cognitiveservices.azure.com/";
string apiKey = "SUA_API_KEY_AQUI"; // Substitua pela sua chave
```

### 2. **Preparar Documento**
Coloque seu arquivo na pasta do projeto:
```csharp
string documentPath = @"seu_documento.pdf"; // ou .jpg, .png, etc.
```

## 🚀 Execução

```bash
dotnet run
```

## 📋 Exemplo de Saída

### **Console:**
```
=== Cliente OCR Azure Document Intelligence ===
Endpoint: https://seu-recurso.cognitiveservices.azure.com/
Modelo: prebuilt-read
Documento: documento_teste.pdf

📋 Informações do arquivo:
   Nome: documento_teste.pdf
   Tamanho: 156,432 bytes (152.77 KB / 0.15 MB)

⏱️ Métricas de Performance:
   Tempo total: 2.34 segundos
   Taxa de processamento: 0.06 MB/s
   Velocidade: 65 KB/s

📝 Campos Identificados:
🔸 NOME: João Silva
🔸 CPF: 123.456.789-01
🔸 DATA_NASCIMENTO: 01/01/1990

📄 === SAÍDA JSON ESTRUTURADA ===
{
  "NOME": "João Silva",
  "CPF": "123.456.789-01", 
  "DATA_NASCIMENTO": "01/01/1990"
}

📊 Campos extraídos: 3
🎯 Taxa de estruturação: 87.5%
```

### **Arquivos Gerados:**
- `ocr_resultado_documento_YYYYMMDD_HHMMSS.txt` - Relatório completo
- `json_resultado_documento_YYYYMMDD_HHMMSS.json` - JSON puro

## 🔧 Modelos Disponíveis

| **Modelo** | **Descrição** | **Uso Recomendado** |
|-----------|---------------|-------------------|
| `prebuilt-read` | OCR geral | Documentos diversos, texto livre |
| `prebuilt-document` | Análise estrutural | Contratos, relatórios |
| `prebuilt-layout` | Layout + tabelas | Formulários complexos |
| `prebuilt-invoice` | Faturas específicas | Notas fiscais, faturas |
| `prebuilt-receipt` | Cupons fiscais | Recibos, cupons |
| `prebuilt-idDocument` | Documentos identidade | RG, CNH, passaportes |

Para usar um modelo diferente:
```csharp
string modelId = "prebuilt-layout"; // Exemplo
```

## 📊 Tipos de Campo Reconhecidos

### **Identificação:**
- Nome, Nome do Pai, Nome da Mãe
- CPF, RG, Renach, Registro

### **Datas:**
- Data de Nascimento
- Data da Solicitação
- Validade, Vencimento

### **Contato:**
- Telefone, Email
- Endereço, CEP, Cidade, Estado

### **Específicos:**
- Detran, Categoria, Órgão Emissor
- Requerente, Candidato

## 🛠️ Personalização

### **Adicionar Novos Campos:**
Edite `KeyValueExtractor.cs`:
```csharp
var knownFields = new[]
{
    "NOVO_CAMPO", // Adicione aqui
    "OUTRO_CAMPO"
};
```

### **Novos Padrões de Separação:**
```csharp
var patterns = new[]
{
    @"^(.+?)\s*seu_separador\s*(.+)$" // Novo padrão
};
```

## 📁 Estrutura do Projeto

```
OCRAzure/
├── Program.cs              # Entrada principal
├── OcrProcessor.cs         # Lógica de processamento OCR
├── KeyValueExtractor.cs    # Extração de dados estruturados
├── OcrResult.cs           # Modelos de resultado
└── OCRAzure.csproj        # Configuração do projeto
```

## 🔍 Solução de Problemas

### **Erro de API Key:**
```
❌ Erro na API do Azure: Access denied
```
**Solução:** Verificar se a chave e endpoint estão corretos

### **Arquivo não encontrado:**
```
❌ Arquivo não encontrado: documento_teste.pdf
```
**Solução:** Verificar se o arquivo existe no caminho especificado

### **Formato não suportado:**
**Formatos suportados:** PDF, JPG, JPEG, PNG, BMP, TIFF

## 🚀 Integração

### **API REST:**
```csharp
var json = File.ReadAllText("json_resultado_documento.json");
await httpClient.PostAsync("/api/upload", new StringContent(json));
```

### **Banco de Dados:**
```csharp
var dados = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
// Inserir no banco...
```

## 📚 Recursos

- [Azure Document Intelligence](https://docs.microsoft.com/azure/applied-ai-services/form-recognizer/)
- [Azure SDK for .NET](https://docs.microsoft.com/dotnet/api/overview/azure/)
- [Pricing](https://azure.microsoft.com/pricing/details/form-recognizer/)

## 🏷️ Versão

- **.NET:** 8.0
- **Azure.AI.DocumentIntelligence:** 1.0.0
- **Newtonsoft.Json:** 13.0.3