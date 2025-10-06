# 🎯 Extração JSON Estruturada

## 📋 Nova Funcionalidade - Saída JSON Padronizada

O sistema agora gera saída em **formato JSON estruturado**, perfeito para integração com outros sistemas e APIs.

## 🚀 **Exemplo de Saída:**

### **Documento de Entrada:**
```
REQUERENTE

NOME
Fulano de Tal

NOME DO PAI  
Pai do Candidato

NOME DA MÃE
Mãe do Candidato

CPF
04677422516

RENACH
123456

DATA NASCIMENTO
01/01/1990
```

### **Saída JSON Gerada:**
```json
{
  "NOME": "Fulano de Tal",
  "NOME_DO_PAI": "Pai do Candidato", 
  "NOME_DA_MAE": "Mãe do Candidato",
  "CPF": "04677422516",
  "RENACH": "123456",
  "DATA_NASCIMENTO": "01/01/1990"
}
```

## 🔧 **Normalização Automática de Campos:**

| **Campo Original** | **Campo Normalizado** |
|-------------------|---------------------|
| `NOME DO PAI`     | `NOME_DO_PAI`       |
| `NOME DA MÃE`     | `NOME_DA_MAE`       |
| `DATA NASCIMENTO` | `DATA_NASCIMENTO`   |
| `DATA DE NASCIMENTO` | `DATA_NASCIMENTO` |
| `ÓRGÃO EMISSOR`   | `ORGAO_EMISSOR`     |
| `ENDEREÇO`        | `ENDERECO`          |

## 📊 **Saída no Console:**

```
📄 === SAÍDA JSON ESTRUTURADA ===

{
  "NOME": "Fulano de Tal",
  "NOME_DO_PAI": "Pai do Candidato",
  "NOME_DA_MAE": "Mãe do Candidato", 
  "CPF": "04677422516",
  "RENACH": "123456",
  "DATA_NASCIMENTO": "01/01/1990"
}

📊 Campos extraídos: 6
📋 Dados não estruturados: 1  
🎯 Taxa de estruturação: 85.7%
```

## 💾 **Arquivos Gerados:**

1. **`ocr_resultado_documento_YYYYMMDD_HHMMSS.txt`**
   - Relatório completo com texto, dados estruturados e JSON

2. **`json_resultado_documento_YYYYMMDD_HHMMSS.json`**
   - Arquivo JSON puro, pronto para uso em APIs

## 🎯 **Mapeamentos Inteligentes:**

### **Campos de Identificação:**
- `NOME` → `NOME`
- `NOME DO PAI` / `PAI` → `NOME_DO_PAI`
- `NOME DA MÃE` / `MÃE` → `NOME_DA_MAE`

### **Documentos:**
- `CPF` → `CPF`
- `RG` → `RG`
- `RENACH` → `RENACH`

### **Datas:**
- `DATA NASCIMENTO` → `DATA_NASCIMENTO`
- `DATA DE NASCIMENTO` → `DATA_NASCIMENTO`
- `DATA DA SOLICITAÇÃO` → `DATA_DA_SOLICITACAO`

### **Contato:**
- `TELEFONE` → `TELEFONE`
- `EMAIL` → `EMAIL`
- `ENDEREÇO` → `ENDERECO`

## 🔨 **Como Usar:**

1. Execute: `dotnet run`
2. O programa processará automaticamente o documento
3. Verá duas saídas no console:
   - Dados estruturados tradicionais
   - **JSON estruturado** 
4. Dois arquivos serão salvos:
   - Relatório completo (.txt)
   - **Arquivo JSON puro (.json)**

## 🚀 **Casos de Uso:**

### **Integração com APIs:**
```csharp
// Carregar JSON gerado
var json = File.ReadAllText("json_resultado_documento.json");
var dados = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

// Usar em requisições HTTP
var response = await httpClient.PostAsJsonAsync("/api/cadastro", dados);
```

### **Banco de Dados:**
```sql
INSERT INTO pessoas (nome, nome_pai, nome_mae, cpf, renach, data_nascimento)
VALUES (?, ?, ?, ?, ?, ?);
```

### **Automação:**
- ✅ Upload automático para sistemas
- ✅ Validação de dados
- ✅ Integração com workflows
- ✅ Processamento em lote

## 🎯 **Vantagens:**

1. **🔗 Integração Fácil**: JSON padrão para APIs
2. **📝 Campos Padronizados**: Nomes consistentes
3. **🧹 Dados Limpos**: Valores formatados
4. **📊 Estatísticas**: Métricas de qualidade
5. **💾 Dupla Saída**: Relatório + JSON puro
6. **🔧 Pronto para Uso**: Sem necessidade de pós-processamento

Agora seus dados extraídos estão prontos para qualquer integração! 🚀