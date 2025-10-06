# ⚙️ Configuração do Projeto OCR Azure

## 🔧 Configuração Inicial

### **1. Configurar Credenciais Azure**

1. **Copie o arquivo exemplo:**
   ```bash
   copy appsettings.example.json appsettings.json
   ```

2. **Edite o arquivo `appsettings.json`:**
   ```json
   {
     "AzureOcr": {
       "Endpoint": "https://seu-recurso.cognitiveservices.azure.com/",
       "ApiKey": "sua-chave-de-api-aqui",
       "ModelId": "prebuilt-read"
     },
     "DocumentPath": "caminho/para/seu/documento.pdf"
   }
   ```

### **2. Obter Credenciais Azure**

1. Acesse o [Portal Azure](https://portal.azure.com)
2. Crie um recurso **Cognitive Services** ou **Document Intelligence**
3. Vá em **Keys and Endpoint**
4. Copie:
   - **Endpoint**: URL do serviço
   - **Key 1** ou **Key 2**: Sua API Key

### **3. Preparar Documento**

1. Coloque seu arquivo (PDF, JPG, PNG, etc.) na pasta do projeto
2. Atualize o caminho no `appsettings.json`:
   ```json
   "DocumentPath": "meu_documento.pdf"
   ```

## 🔒 Segurança

### **Arquivo `appsettings.json`**
- ❌ **NUNCA** faça commit deste arquivo
- ✅ Já está no `.gitignore` para sua segurança
- ✅ Contém dados sensíveis (API Keys)

### **Arquivo `appsettings.example.json`**
- ✅ **Pode** fazer commit deste arquivo
- ✅ Serve como template para outros desenvolvedores
- ✅ Não contém dados reais

## 📁 Estrutura de Arquivos

```
OCRAzure/
├── appsettings.json          # ❌ Não versionar (dados reais)
├── appsettings.example.json  # ✅ Versionar (template)
├── .gitignore               # Proteção dos arquivos sensíveis
├── Program.cs               # Código principal 
├── ConfigManager.cs         # Gerenciador de configurações
└── ...
```

## 🚀 Execução

```bash
dotnet run
```

### **Saída Esperada:**
```
=== Cliente OCR Azure Document Intelligence ===

⚙️ === CONFIGURAÇÕES CARREGADAS ===
📡 Endpoint: https://seu***...com/
🔑 API Key: abc1***xyz9
🤖 Modelo: prebuilt-read
📄 Documento: documento_teste.pdf

📋 Informações do arquivo:
   Nome: documento_teste.pdf
   Tamanho: 248,932 bytes (243.10 KB / 0.24 MB)
...
```

## ⚠️ Solução de Problemas

### **Erro: "Arquivo appsettings.json não encontrado"**
```
❌ Arquivo appsettings.json não encontrado!
📋 Crie o arquivo baseado em appsettings.example.json
🔧 Configure seu endpoint e API key do Azure
```
**Solução:** Copie e configure o `appsettings.example.json`

### **Erro: "API Key do Azure não configurada"**
```
❌ Erros de configuração encontrados:
- API Key do Azure não configurada
```
**Solução:** Substitua `"SUA_API_KEY_AQUI"` pela sua chave real

### **Erro: "Arquivo não encontrado"**
```
❌ Erros de configuração encontrados:
- Arquivo não encontrado: documento_teste.pdf
```
**Solução:** Verifique se o arquivo existe no caminho especificado

## 🔄 Para Outros Desenvolvedores

### **Primeiro uso:**
1. Clone o repositório
2. Execute: `copy appsettings.example.json appsettings.json`
3. Configure suas credenciais no `appsettings.json`
4. Execute: `dotnet run`

### **Modelos Disponíveis:**
```json
"ModelId": "prebuilt-read"        // OCR básico
"ModelId": "prebuilt-document"    // Documentos estruturados  
"ModelId": "prebuilt-layout"      // Layout + tabelas
"ModelId": "prebuilt-invoice"     // Faturas
"ModelId": "prebuilt-receipt"     // Cupons fiscais
```

## 🛡️ Boas Práticas de Segurança

1. **Nunca** hardcode API keys no código
2. **Sempre** use arquivos de configuração
3. **Sempre** adicione arquivos sensíveis ao `.gitignore`
4. **Use** variáveis de ambiente em produção
5. **Rotacione** API keys regularmente

## 🎯 Benefícios desta Abordagem

- ✅ **Segurança**: Dados sensíveis protegidos
- ✅ **Flexibilidade**: Fácil mudança de configuração
- ✅ **Colaboração**: Outros devs podem usar facilmente
- ✅ **Produção**: Pronto para deploy seguro
- ✅ **Manutenção**: Configuração centralizada

Agora seu projeto está seguro para ser compartilhado no GitHub! 🚀