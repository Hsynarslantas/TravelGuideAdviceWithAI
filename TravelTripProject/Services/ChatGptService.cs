using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json.Linq;

namespace TravelTripProject.Services
{
    public class ChatGptService
    {
        private readonly HttpClient _client;

        public ChatGptService()
        {
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Add("x-rapidapi-key", "1b01b4abbfmsh618c142c34ac024p1583c7jsn34ff990c3e13");
            _client.DefaultRequestHeaders.Add("x-rapidapi-host", "chatgpt-42.p.rapidapi.com");
        }

        public async Task<string> GetChatReplyAsync(string userMessage)
        {
            var requestBody = $@"{{
            ""messages"": [
                {{""role"": ""system"", ""content"": ""Sen bir tatil ve seyahat rehberisin. Kullanıcılara ucuz tatil rotaları, gezi planları ve destinasyon önerileri ver.""}},
                {{""role"": ""user"", ""content"": ""{userMessage}""}}
            ],
            ""model"": ""gpt-4o-mini""
        }}";

            var request = new HttpRequestMessage(HttpMethod.Post, "https://chatgpt-42.p.rapidapi.com/chat")
            {
                Content = new StringContent(requestBody, Encoding.UTF8, "application/json")
            };

            var response = await _client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();

            // 🧠 JSON içinden sadece cevabı çekelim
            var json = JObject.Parse(jsonString);
            var reply = json["choices"]?[0]?["message"]?["content"]?.ToString();

            return reply ?? "Bir hata oluştu, cevap alınamadı.";
        }
    }
}