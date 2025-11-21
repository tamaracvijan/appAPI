using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using appAPI;
using System.Globalization;
using System.Net.Http;
using Facebook;

namespace appApi
{
    public class Program
    {
        private static readonly HttpClient _client = new HttpClient();
        private const string _ollamaApiUrl = "http://localhost:11434/api/generate";
        private const string _ollamaModel = "llama2";

        static async Task Main(string[] args)
        {
            Console.WriteLine("UNESITE ZELJENU TEMU: ");
            string topic = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(topic)) {
                Console.WriteLine("Niste uneli temu.");
                return;
            }


            var OllamaData = new OllamaGenerateRequest
            {
                Model = _ollamaModel,
                Prompt = $"Odgovaraj ISKLJUČIVO na SRPSKOM jeziku. Napiši detaljan, pun i jasan tekst o temi: {topic} sa naslovom i tekstom u punim rečenicama, bez engleskih delova.",
                Stream = false
            };
            
            string json = JsonSerializer.Serialize(OllamaData);// saljem mu format koji ocekuje
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _client.PostAsync(_ollamaApiUrl, content);

            if(response.IsSuccessStatusCode)
            {
                string responseContent = await response.Content.ReadAsStringAsync();
                OllamaGeneratedResponse? ollamaResponse = JsonSerializer.Deserialize<OllamaGeneratedResponse>(responseContent);

                //ollama vrati sve u stringu pa to parsiramo

                string fullGeneratedText = ollamaResponse?.Response?.Trim() ?? "Nije generisan tekst";

                string[] lines = fullGeneratedText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                string title = lines.Length > 0 ? lines[0] : "Nema nasova";
                string body = lines.Length > 1 ? string.Join("\n", lines, 1, lines.Length - 1) : "Nema teksta";

                PostResult postResult = new PostResult { Title = title, Body = body, FullResponse = fullGeneratedText };

                Console.WriteLine("OLLAMA\n");
                Console.WriteLine($"Naslov: **{postResult.Title}**");
                Console.WriteLine($"Tekst: {postResult.Body}");
            } 
            else
            {
                Console.WriteLine("Greska: " + response.StatusCode);
            }

            FacebookClient fb = new FacebookClient();
        }
    }
}

