# 🚀 Guia de Uso Rápido

## 📋 Passo a Passo para Usar o OCR

### **1. Configurar o Azure**
1. Crie um recurso **Cognitive Services** no Azure
2. Obtenha o **endpoint** e **API key**
3. Substitua no `Program.cs`:
   ```csharp
   string endpoint = "https://seu-recurso.cognitiveservices.azure.com/";
   string apiKey = "sua-chave-aqui";
   ```

### **2. Preparar o Documento**
1. Coloque seu arquivo (PDF, JPG, PNG, etc.) na pasta do projeto
2. Atualize o caminho no `Program.cs`:
   ```csharp
   string documentPath = @"meu_documento.pdf";
   ```

### **3. Executar**
```bash
dotnet run
```

## 📄 **Tipos de Documento Suportados**

| **Formato** | **Extensão** | **Exemplo** |
|-------------|--------------|-------------|
| PDF | `.pdf` | `documento.pdf` |
| Imagem JPEG | `.jpg`, `.jpeg` | `foto.jpg` |
| Imagem PNG | `.png` | `scan.png` |
| Imagem BMP | `.bmp` | `arquivo.bmp` |
| Imagem TIFF | `.tiff`, `.tif` | `documento.tiff` |

## 🎯 **O que o Sistema Extrai**

### **Automático para Qualquer Documento:**
- ✅ Todo o texto visível
- ✅ Informações de páginas, linhas, palavras
- ✅ Tempo de processamento e métricas
- ✅ Estruturação inteligente em campos

### **Campos Reconhecidos Automaticamente:**
- **Pessoais:** Nome, CPF, RG, Data de Nascimento
- **Contato:** Telefone, Email, Endereço, CEP
- **Documentais:** Números de registro, códigos, datas
- **Específicos:** Órgão emissor, categoria, validade

## 📊 **Saídas Geradas**

### **1. Console (Tempo Real):**
```
📋 Informações do arquivo: arquivo.pdf (152 KB)
⏱️ Tempo de processamento: 2.3s
📝 Campos identificados: 8
📄 JSON estruturado disponível
```

### **2. Arquivo Completo (.txt):**
- Texto completo extraído
- Dados estruturados organizados
- Estatísticas detalhadas
- JSON incorporado

### **3. Arquivo JSON Puro (.json):**
```json
{
  "NOME": "João Silva",
  "CPF": "123.456.789-01",
  "DATA_NASCIMENTO": "01/01/1990"
}
```

## 🔧 **Configurações Avançadas**

### **Modelos Diferentes:**
```csharp
// Para documentos com layout complexo
string modelId = "prebuilt-layout";

// Para faturas/notas fiscais
string modelId = "prebuilt-invoice";

// Para documentos de identidade
string modelId = "prebuilt-idDocument";
```

### **Processamento em Lote:**
Modifique o `Program.cs` para processar múltiplos arquivos:
```csharp
string[] documentPaths = {
    "documento1.pdf",
    "documento2.jpg", 
    "documento3.png"
};

foreach (var path in documentPaths)
{
    var result = await ocrProcessor.ProcessDocumentAsync(path);
    // Processar resultado...
}
```

## ⚠️ **Dicas Importantes**

### **Qualidade da Imagem:**
- ✅ Use alta resolução (mín. 300 DPI)
- ✅ Evite imagens borradas ou distorcidas
- ✅ Certifique-se de boa iluminação
- ✅ Texto deve estar legível

### **Tamanho dos Arquivos:**
- Máximo recomendado: 50MB por arquivo
- Para arquivos grandes, considere dividir em páginas

### **API Limits:**
- Verifique os limites da sua assinatura Azure
- Para uso intensivo, considere implementar retry logic

## 🎯 **Casos de Uso Comuns**

1. **Digitalização de Formulários**
2. **Extração de Dados de Documentos**
3. **Automação de Cadastros**
4. **Processamento de Faturas/Recibos**
5. **Análise de Documentos de Identidade**
6. **Conversão de PDF para Dados Estruturados**

## 🚀 **Próximos Passos**

Após extrair os dados, você pode:
- Integrar com APIs REST
- Salvar em banco de dados
- Enviar por email
- Processar em workflows automatizados
- Validar informações extraídas

O sistema está pronto para qualquer tipo de documento! 🎯