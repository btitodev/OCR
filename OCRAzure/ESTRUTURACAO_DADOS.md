# 🔑 Extração de Dados Estruturados (Chave-Valor)

## 📋 Visão Geral

O sistema agora inclui funcionalidade avançada para estruturar automaticamente os dados extraídos pelo OCR em pares **chave-valor**, facilitando a identificação e organização das informações do documento.

## 🎯 Funcionalidades

### ✅ **Identificação Automática de Campos**

O sistema reconhece automaticamente diversos padrões de campos:

#### **1. Separadores Explícitos**
- `Campo: Valor`
- `Campo - Valor` 
- `Campo = Valor`
- `Campo | Valor`
- `Campo _____ Valor` (linhas)
- `Campo ..... Valor` (pontos)

#### **2. Campos Sem Separador**
- `Nome João Silva`
- `CPF 12345678901`
- `Data 01/01/2025`

#### **3. Campos Reconhecidos**
O sistema identifica automaticamente campos comuns:
- **Pessoais**: Nome, CPF, RG, Data de Nascimento, Sexo, Idade
- **Contato**: Telefone, Email, Endereço, CEP, Cidade, Estado
- **Profissionais**: Empresa, Cargo, Salário, Matrícula
- **Documentais**: Código, Número, Valor, Total, Documento

### 📊 **Saída Estruturada**

#### **Console**
```
🔑 === DADOS ESTRUTURADOS (CHAVE-VALOR) ===

📝 Campos Identificados:
------------------------------------------------------------
🔸 Nome: João Silva Santos
🔸 CPF: 123.456.789-01
🔸 Data de Nascimento: 01/01/1990
🔸 Telefone: (11) 99999-9999

📄 Conteúdo sem Rótulo:
------------------------------------------------------------
• Linha 5: Informação adicional sem campo
• Linha 8: Outro texto livre

📊 Estatísticas:
   Total de linhas processadas: 12
   Campos com rótulo: 8
   Campos sem rótulo: 4
   Taxa de identificação: 66.7%
```

#### **Arquivo de Resultado**
O arquivo TXT salvo inclui:
1. **Informações básicas** (tamanho, tempo de processamento)
2. **Texto completo** extraído pelo OCR
3. **Dados estruturados** organizados em seções
4. **Estatísticas** de identificação

## 🔧 **Implementação Técnica**

### **Classe `KeyValueField`**
```csharp
public class KeyValueField
{
    public string Key { get; set; }           // Nome do campo
    public string Value { get; set; }         // Valor do campo
    public bool HasKey { get; set; }          // Se tem chave identificada
    public int LineNumber { get; set; }       // Número da linha original
    public string OriginalText { get; set; }  // Texto original
}
```

### **Classe `KeyValueExtractor`**
- `ExtractKeyValuePairs()` - Extrai pares chave-valor do resultado OCR
- `DisplayKeyValuePairs()` - Exibe dados estruturados no console
- `GenerateKeyValueReport()` - Gera relatório para arquivo

## 🎮 **Como Usar**

O sistema funciona automaticamente! Quando você executar:
```bash
dotnet run
```

O programa irá:
1. ✅ Fazer OCR do documento
2. 🔄 Analisar automaticamente o texto extraído
3. 🔍 Identificar campos chave-valor
4. 📊 Exibir dados estruturados no console
5. 💾 Salvar relatório completo em arquivo

## 📈 **Métricas de Qualidade**

O sistema fornece métricas para avaliar a qualidade da estruturação:

- **Total de linhas processadas**: Quantidade de linhas de texto
- **Campos com rótulo**: Campos identificados com sucesso
- **Campos sem rótulo**: Conteúdo não estruturado
- **Taxa de identificação**: Percentual de sucesso na identificação

## 🛠️ **Personalização**

### **Adicionar Novos Padrões**
Para reconhecer novos tipos de campos, edite o arquivo `KeyValueExtractor.cs`:

```csharp
private static readonly string[] fieldIndicators = new[] 
{ 
    "nome", "cpf", "rg", "data", 
    "seu_novo_campo_aqui"  // Adicione aqui
};
```

### **Novos Separadores**
Para reconhecer novos padrões de separação:

```csharp
var patterns = new[]
{
    @"^(.+?)\s*:\s*(.+)$",           // Campo: Valor
    @"^(.+?)\s*seu_padrao\s*(.+)$"  // Seu padrão aqui
};
```

## 🎯 **Benefícios**

1. **📋 Organização Automática**: Converte texto livre em dados estruturados
2. **🔍 Identificação Inteligente**: Reconhece campos mesmo sem separadores óbvios
3. **📊 Relatórios Detalhados**: Estatísticas completas de processamento
4. **💾 Persistência**: Salva resultados estruturados em arquivo
5. **🔧 Flexibilidade**: Fácil de personalizar para novos tipos de documento

## 🚀 **Casos de Uso**

- **📄 Formulários**: Identificação automática de campos preenchidos
- **🆔 Documentos de Identidade**: Extração de dados pessoais
- **📋 Fichas Cadastrais**: Organização de informações de clientes
- **📊 Relatórios**: Estruturação de dados para análise posterior
- **🔄 Automação**: Integração com sistemas de gestão de dados