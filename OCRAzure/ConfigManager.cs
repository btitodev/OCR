using Microsoft.Extensions.Configuration;

namespace OCRAzure
{
    public class AppConfig
    {
        public AzureOcrConfig AzureOcr { get; set; } = new();
        public string DocumentPath { get; set; } = string.Empty;
    }

    public class AzureOcrConfig
    {
        public string Endpoint { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string ModelId { get; set; } = "prebuilt-read";
    }

    public static class ConfigManager
    {
        private static AppConfig? _config;

        public static AppConfig GetConfig()
        {
            if (_config == null)
            {
                LoadConfig();
            }
            return _config!;
        }

        private static void LoadConfig()
        {
            try
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                _config = new AppConfig();
                configuration.Bind(_config);

                // Validar configurações obrigatórias
                ValidateConfig(_config);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("❌ Arquivo appsettings.json não encontrado!");
                Console.WriteLine("📋 Crie o arquivo baseado em appsettings.example.json");
                Console.WriteLine("🔧 Configure seu endpoint e API key do Azure");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao carregar configurações: {ex.Message}");
                throw;
            }
        }

        private static void ValidateConfig(AppConfig config)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(config.AzureOcr.Endpoint))
                errors.Add("- Endpoint do Azure não configurado");

            if (string.IsNullOrWhiteSpace(config.AzureOcr.ApiKey) || 
                config.AzureOcr.ApiKey == "SUA_API_KEY_AQUI")
                errors.Add("- API Key do Azure não configurada");

            if (string.IsNullOrWhiteSpace(config.DocumentPath))
                errors.Add("- Caminho do documento não configurado");

            if (!File.Exists(config.DocumentPath))
                errors.Add($"- Arquivo não encontrado: {config.DocumentPath}");

            if (errors.Any())
            {
                Console.WriteLine("❌ Erros de configuração encontrados:");
                foreach (var error in errors)
                {
                    Console.WriteLine(error);
                }
                Console.WriteLine("\n🔧 Verifique o arquivo appsettings.json");
                throw new InvalidOperationException("Configuração inválida");
            }
        }

        public static void DisplayConfig()
        {
            var config = GetConfig();
            
            Console.WriteLine("⚙️ === CONFIGURAÇÕES CARREGADAS ===");
            Console.WriteLine($"📡 Endpoint: {MaskSensitiveData(config.AzureOcr.Endpoint)}");
            Console.WriteLine($"🔑 API Key: {MaskApiKey(config.AzureOcr.ApiKey)}");
            Console.WriteLine($"🤖 Modelo: {config.AzureOcr.ModelId}");
            Console.WriteLine($"📄 Documento: {config.DocumentPath}");
            Console.WriteLine();
        }

        private static string MaskSensitiveData(string data)
        {
            if (string.IsNullOrEmpty(data) || data.Length <= 10)
                return data;
            
            return data[..10] + "***" + data[^4..];
        }

        private static string MaskApiKey(string apiKey)
        {
            if (string.IsNullOrEmpty(apiKey) || apiKey.Length <= 8)
                return "***";
            
            return apiKey[..4] + "***" + apiKey[^4..];
        }
    }
}