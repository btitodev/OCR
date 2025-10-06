using Azure;
using Azure.AI.DocumentIntelligence;
using System.Diagnostics;
using System.Text;

namespace OCRAzure
{
    public class OcrProcessor
    {
        private readonly string _endpoint;
        private readonly string _apiKey;
        private readonly string _modelId;
        private readonly DocumentIntelligenceClient _client;

        public OcrProcessor(string endpoint, string apiKey, string modelId = "prebuilt-read")
        {
            _endpoint = endpoint;
            _apiKey = apiKey;
            _modelId = modelId;
            
            var credential = new AzureKeyCredential(_apiKey);
            _client = new DocumentIntelligenceClient(new Uri(_endpoint), credential);
        }

        public async Task<OcrResult> ProcessDocumentAsync(string documentPath)
        {
            try
            {
                Console.WriteLine("=== Cliente OCR Azure Document Intelligence ===");
                Console.WriteLine($"Endpoint: {_endpoint}");
                Console.WriteLine($"Modelo: {_modelId}");
                Console.WriteLine($"Documento: {documentPath}");

                if (!File.Exists(documentPath))
                {
                    throw new FileNotFoundException($"Arquivo não encontrado: {documentPath}");
                }

                var fileInfo = new FileInfo(documentPath);
                long fileSizeBytes = fileInfo.Length;
                double fileSizeMB = fileSizeBytes / (1024.0 * 1024.0);
                double fileSizeKB = fileSizeBytes / 1024.0;

                Console.WriteLine($"\n📋 Informações do arquivo:");
                Console.WriteLine($"   Nome: {fileInfo.Name}");
                Console.WriteLine($"   Tamanho: {fileSizeBytes:N0} bytes ({fileSizeKB:F2} KB / {fileSizeMB:F2} MB)");
                Console.WriteLine($"   Criado em: {fileInfo.CreationTime:dd/MM/yyyy HH:mm:ss}");
                Console.WriteLine($"   Modificado em: {fileInfo.LastWriteTime:dd/MM/yyyy HH:mm:ss}");

                Console.WriteLine("\n🔄 Carregando documento...");

                var stopwatch = Stopwatch.StartNew();

                using FileStream documentStream = File.OpenRead(documentPath);
                var documentData = BinaryData.FromStream(documentStream);

                var uploadStopwatch = Stopwatch.StartNew();
                Console.WriteLine("📤 Enviando documento para análise OCR...");

                var operation = _client.AnalyzeDocument(WaitUntil.Completed, _modelId, documentData);
                uploadStopwatch.Stop();

                Console.WriteLine("⏳ Aguardando resultado da análise...");

                var result = operation.Value;
                stopwatch.Stop();

                Console.WriteLine("✅ Análise concluída!\n");

                Console.WriteLine($"⏱️ Métricas de Performance:");
                Console.WriteLine($"   Tempo total: {stopwatch.Elapsed.TotalSeconds:F2} segundos");
                Console.WriteLine($"   Tempo de upload e processamento: {uploadStopwatch.Elapsed.TotalSeconds:F2} segundos");
                Console.WriteLine($"   Taxa de processamento: {fileSizeMB / stopwatch.Elapsed.TotalSeconds:F2} MB/s");
                Console.WriteLine($"   Velocidade: {fileSizeKB / stopwatch.Elapsed.TotalSeconds:F0} KB/s");
                Console.WriteLine();

                ProcessOcrResults(result, documentPath, fileSizeBytes, stopwatch.Elapsed);

                var keyValuePairs = KeyValueExtractor.ExtractKeyValuePairs(result);

                KeyValueExtractor.DisplayKeyValuePairs(keyValuePairs);

                KeyValueExtractor.DisplayJsonOutput(keyValuePairs);

                await SaveResultsToFile(result, documentPath, fileSizeBytes, stopwatch.Elapsed, keyValuePairs);

                Console.WriteLine("\n✨ Processo concluído com sucesso!");

                return new OcrResult
                {
                    Success = true,
                    AnalyzeResult = result,
                    KeyValuePairs = keyValuePairs,
                    ProcessingTime = stopwatch.Elapsed,
                    FileSizeBytes = fileSizeBytes,
                    JsonOutput = KeyValueExtractor.GenerateJsonOutput(keyValuePairs)
                };
            }
            catch (RequestFailedException ex)
            {
                var errorMessage = $"Erro na API do Azure: {ex.Message} (Código: {ex.ErrorCode}, Status: {ex.Status})";
                Console.WriteLine($"❌ {errorMessage}");
                return new OcrResult { Success = false, ErrorMessage = errorMessage };
            }
            catch (FileNotFoundException ex)
            {
                var errorMessage = $"Arquivo não encontrado: {ex.Message}";
                Console.WriteLine($"❌ {errorMessage}");
                return new OcrResult { Success = false, ErrorMessage = errorMessage };
            }
            catch (Exception ex)
            {
                var errorMessage = $"Erro inesperado: {ex.Message}";
                Console.WriteLine($"❌ {errorMessage}");
                return new OcrResult { Success = false, ErrorMessage = errorMessage };
            }
        }

        private static void ProcessOcrResults(AnalyzeResult result, string documentPath, long fileSizeBytes, TimeSpan executionTime)
        {
            Console.WriteLine("📊 === RESULTADOS DO OCR ===\n");

            var fileInfo = new FileInfo(documentPath);
            double fileSizeMB = fileSizeBytes / (1024.0 * 1024.0);
            double fileSizeKB = fileSizeBytes / 1024.0;

            Console.WriteLine($"📄 Arquivo: {Path.GetFileName(documentPath)}");
            Console.WriteLine($"📦 Tamanho: {fileSizeBytes:N0} bytes ({fileSizeKB:F2} KB / {fileSizeMB:F2} MB)");
            Console.WriteLine($"⏱️ Tempo de processamento: {executionTime.TotalSeconds:F2} segundos");
            Console.WriteLine($"🚀 Velocidade: {fileSizeKB / executionTime.TotalSeconds:F0} KB/s");
            Console.WriteLine($"📑 Páginas analisadas: {result.Pages?.Count ?? 0}");

            if (result.Pages != null)
            {
                foreach (var page in result.Pages)
                {
                    Console.WriteLine($"\n--- Página {page.PageNumber} ---");
                    Console.WriteLine($"Dimensões: {page.Width} x {page.Height}");
                    Console.WriteLine($"Linhas encontradas: {page.Lines?.Count ?? 0}");
                    Console.WriteLine($"Palavras encontradas: {page.Words?.Count ?? 0}");

                    if (page.Lines != null && page.Lines.Count > 0)
                    {
                        Console.WriteLine("\n📝 Texto extraído:");
                        Console.WriteLine(new string('=', 50));

                        foreach (var line in page.Lines)
                        {
                            Console.WriteLine(line.Content);
                        }

                        Console.WriteLine(new string('=', 50));
                    }
                }
            }

            if (!string.IsNullOrEmpty(result.Content))
            {
                Console.WriteLine("\n📋 TEXTO COMPLETO:");
                Console.WriteLine(new string('-', 60));
                Console.WriteLine(result.Content);
                Console.WriteLine(new string('-', 60));
            }
        }

        private static async Task SaveResultsToFile(AnalyzeResult result, string originalFilePath, long fileSizeBytes, TimeSpan executionTime, List<KeyValueField> keyValuePairs)
        {
            try
            {
                string outputFileName = $"ocr_resultado_{Path.GetFileNameWithoutExtension(originalFilePath)}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                double fileSizeMB = fileSizeBytes / (1024.0 * 1024.0);
                double fileSizeKB = fileSizeBytes / 1024.0;

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("=== RESULTADO OCR AZURE DOCUMENT INTELLIGENCE ===");
                stringBuilder.AppendLine($"Data/Hora: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                stringBuilder.AppendLine($"Arquivo Original: {Path.GetFileName(originalFilePath)}");
                stringBuilder.AppendLine($"Tamanho do Arquivo: {fileSizeBytes:N0} bytes ({fileSizeKB:F2} KB / {fileSizeMB:F2} MB)");
                stringBuilder.AppendLine($"Tempo de Processamento: {executionTime.TotalSeconds:F2} segundos");
                stringBuilder.AppendLine($"Velocidade de Processamento: {fileSizeKB / executionTime.TotalSeconds:F0} KB/s");
                stringBuilder.AppendLine($"Páginas: {result.Pages?.Count ?? 0}");
                stringBuilder.AppendLine();

                if (result.Pages != null)
                {
                    foreach (var page in result.Pages)
                    {
                        stringBuilder.AppendLine($"--- PÁGINA {page.PageNumber} ---");
                        stringBuilder.AppendLine($"Dimensões: {page.Width} x {page.Height}");
                        stringBuilder.AppendLine($"Linhas: {page.Lines?.Count ?? 0}");
                        stringBuilder.AppendLine($"Palavras: {page.Words?.Count ?? 0}");
                        stringBuilder.AppendLine();

                        if (page.Lines != null)
                        {
                            foreach (var line in page.Lines)
                            {
                                stringBuilder.AppendLine(line.Content);
                            }
                        }
                        stringBuilder.AppendLine();
                    }
                }

                stringBuilder.AppendLine("=== TEXTO COMPLETO ===");
                stringBuilder.AppendLine(result.Content ?? "Nenhum texto extraído");
                stringBuilder.AppendLine();

                stringBuilder.AppendLine(KeyValueExtractor.GenerateKeyValueReport(keyValuePairs));

                stringBuilder.AppendLine();
                stringBuilder.AppendLine("=== SAÍDA JSON ESTRUTURADA ===");
                stringBuilder.AppendLine(KeyValueExtractor.GenerateJsonOutput(keyValuePairs));

                await File.WriteAllTextAsync(outputFileName, stringBuilder.ToString(), Encoding.UTF8);

                string jsonFileName = $"json_resultado_{Path.GetFileNameWithoutExtension(originalFilePath)}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                await File.WriteAllTextAsync(jsonFileName, KeyValueExtractor.GenerateJsonOutput(keyValuePairs), Encoding.UTF8);

                Console.WriteLine($"💾 Resultado completo salvo em: {outputFileName}");
                Console.WriteLine($"📄 Arquivo JSON salvo em: {jsonFileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erro ao salvar arquivo: {ex.Message}");
            }
        }
    }

    public class OcrResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public AnalyzeResult? AnalyzeResult { get; set; }
        public List<KeyValueField>? KeyValuePairs { get; set; }
        public TimeSpan ProcessingTime { get; set; }
        public long FileSizeBytes { get; set; }
        public string? JsonOutput { get; set; }
    }
}