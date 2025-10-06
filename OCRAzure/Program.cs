using OCRAzure;

Console.WriteLine("=== Cliente OCR Azure Document Intelligence ===\n");

var config = ConfigManager.GetConfig();
ConfigManager.DisplayConfig(); 

try
{
    var ocrProcessor = new OcrProcessor(
        config.AzureOcr.Endpoint, 
        config.AzureOcr.ApiKey, 
        config.AzureOcr.ModelId
    );
    
    var result = await ocrProcessor.ProcessDocumentAsync(config.DocumentPath);
    
    if (result.Success)
    {
        Console.WriteLine("\n🎯 Processamento concluído com sucesso!");
        Console.WriteLine($"📊 Total de campos extraídos: {result.KeyValuePairs?.Count(kv => kv.HasKey) ?? 0}");
        Console.WriteLine($"⏱️ Tempo de processamento: {result.ProcessingTime.TotalSeconds:F2}s");
        Console.WriteLine($"📄 Arquivo processado: {result.FileSizeBytes / 1024.0:F1} KB");
        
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