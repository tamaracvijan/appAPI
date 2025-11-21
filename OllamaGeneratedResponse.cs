using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace appAPI
{
    public class OllamaGeneratedResponse
    {
        [JsonPropertyName("response")] // eksplicitno mapiranje
        public string Response { get; set; }
    }
}
