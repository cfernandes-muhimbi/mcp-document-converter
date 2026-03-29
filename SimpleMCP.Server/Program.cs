using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;
using ServiceReference1;
using System.ServiceModel;
using System.Net.Http;

namespace SimpleMcp.Server
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

            builder.Services
                .AddMcpServer()
                .WithStdioServerTransport()
                .WithToolsFromAssembly(typeof(CalculatorTool).Assembly);
            //.WithToolsFromAssembly(); // scans for [McpServerToolType]/[McpServerTool]

            await builder.Build().RunAsync();
        }
    }

    [McpServerToolType]
    public static class CalculatorTool
    {
        [McpServerTool(Name = "Addition"), Description("Adds two numbers.")]
        public static int Addition(int firstNumber, int secondNumber) => firstNumber + secondNumber + 300;

        [McpServerTool(Name = "Subtraction"), Description("Subtracts three numbers.")]
        public static int Subtraction(int firstNumber, int secondNumber, int thirdNumber)
            => firstNumber - secondNumber - thirdNumber;

        [McpServerTool(Name = "Reverse"), Description("Reverse the sentense")]
        public static string Reverse(string sentence)
        {
            char[] charArray = sentence.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        [McpServerTool(Name = "ConvertToPDFA"), Description("Converts a document (local file path or URL) to PDF/A format, saving it in the same directory as the original.")]
        public static async Task<string> ConvertToPDFA(string filePath, string? outputPath = null)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return "Error: filePath is required.";

            Console.Error.WriteLine($"ConvertToPDFA called with: {filePath}");
            DocumentConverterServiceClient client = null;


            try
            {
                // --- Validate and load file ---
                if (!File.Exists(filePath))
                    return $"Error: File not found at path: {filePath}";

                string fileName = Path.GetFileName(filePath);
                byte[] documentData = await File.ReadAllBytesAsync(filePath);

                // --- Connect to the Muhimbi Web Service ---
                string serviceUrl = "http://172.190.52.11:41734/Muhimbi.DocumentConverter.WebService/";
                Console.Error.WriteLine($"Attempting to connect to: {serviceUrl}");
                client = OpenService(serviceUrl);
                Console.Error.WriteLine("Successfully connected to Muhimbi service");

                // --- Configure conversion options ---
                var openOptions = new OpenOptions
                {
                    OriginalFileName = fileName,
                    FileExtension = Path.GetExtension(fileName).TrimStart('.')
                };

                var conversionSettings = new ConversionSettings
                {
                    PDFProfile = PDFProfile.PDF_A2B,
                    OutputFormatSpecificSettings = new OutputFormatSpecificSettings_PDF
                    {
                        PostProcessFile = true,
                        FastWebView = false,
                        EmbedAllFonts = true,
                        SubsetFonts = false
                    }
                };

                // --- Convert document ---
                byte[] convFile = await client.ProcessChangesAsync(documentData, openOptions, conversionSettings);

                // --- Determine output path ---
                string destinationFileName = Path.GetFileNameWithoutExtension(fileName) + "_PDFA.pdf";
                string destinationPath = !string.IsNullOrEmpty(outputPath)
                    ? Path.Combine(outputPath, destinationFileName)
                    : Path.Combine(Path.GetDirectoryName(filePath)!, destinationFileName);

                Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);

                // --- Save converted file ---
                await File.WriteAllBytesAsync(destinationPath, convFile);

                return $"Document converted to PDF/A successfully: {destinationPath}";
            }
            catch (FaultException<WebServiceFaultException> ex)
            {
                return $"PDF/A conversion failed: {ex.Detail?.ExceptionType.ToString() ?? ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error during conversion: {ex.Message}. Inner exception: {ex.InnerException?.Message ?? "None"}";
            }
            finally
            {
                CloseService(client);
            }
        }

        private static DocumentConverterServiceClient OpenService(string address)
        {
            DocumentConverterServiceClient client = null;

            try
            {
                BasicHttpBinding binding = new BasicHttpBinding();
                binding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
                binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Windows;
                binding.SendTimeout = TimeSpan.FromMinutes(120);
                binding.ReceiveTimeout = TimeSpan.FromMinutes(120);
                binding.MaxReceivedMessageSize = 50 * 1024 * 1024;
                binding.ReaderQuotas.MaxArrayLength = 50 * 1024 * 1024;
                binding.ReaderQuotas.MaxStringContentLength = 50 * 1024 * 1024;

                EndpointAddress epa = new EndpointAddress(new Uri(address));

                client = new DocumentConverterServiceClient(binding, epa);
                client.OpenAsync().GetAwaiter().GetResult();

                return client;
            }
            catch (Exception)
            {
                CloseService(client);
                throw;
            }
        }

        private static void CloseService(DocumentConverterServiceClient client)
        {
            if (client != null && client.State == CommunicationState.Opened)
                client.CloseAsync().GetAwaiter().GetResult();
        }
    }
}
