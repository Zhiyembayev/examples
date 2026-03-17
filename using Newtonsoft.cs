using Newtonsoft.Json;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace FormSubmission
{
    // Data Classes
    [Serializable]
    public class Title
    {
        [JsonProperty("ru")]
        public string Ru { get; set; }

        [JsonProperty("kz")]
        public string Kz { get; set; }

        [JsonProperty("en")]
        public string En { get; set; }

        public Title() { }
    }

    [Serializable]
    public class FormData
    {
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("title")]
        public Title Title { get; set; }

        [JsonProperty("recommender")]
        public int Recommender { get; set; }

        [JsonProperty("contributionRole")]
        public int ContributionRole { get; set; }

        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("filePath")]
        public string FilePath { get; set; }

        [JsonProperty("authorId")]
        public string AuthorId { get; set; }

        [JsonProperty("jobIds")]
        public string[] JobIds { get; set; }

        public FormData() { }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            var formUrl = "https://example.com/api/submit-form";
            var bearerToken = "your_bearer_token_here";

            var formData = new FormData
            {
                UniqueNumber = "",
                Title = new Title
                {
                    Ru = "",
                    Kz = "",
                    En = ""
                },
                Recommender = 1,
                ContributionRole = 1,
                Date = DateTime.Parse(""),
                Link = "https://example.com",
                FilePath = "file.pdf",
                AuthorId = "",
                JobIds = new[] { "" }
            };

            var json = JsonConvert.SerializeObject(formData, Newtonsoft.Json.Formatting.Indented);
            Console.WriteLine("JSON Payload:");
            Console.WriteLine(json);

            string jsonFilePath = "postData.json";
            await File.WriteAllTextAsync(jsonFilePath, json);
            Console.WriteLine($"JSON payload saved to {jsonFilePath}");

            string xml = JsonConvert.DeserializeXNode(json, "data").ToString();
            Console.WriteLine("XML Payload:");
            Console.WriteLine(xml);

            string xmlFilePath = "postData.xml";
            await File.WriteAllTextAsync(xmlFilePath, xml);
            Console.WriteLine($"XML payload saved to {xmlFilePath}");

            var base64Xml = Convert.ToBase64String(Encoding.UTF8.GetBytes(xml));
            var data = new StringContent(base64Xml, Encoding.UTF8, "text/plain");

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

                var response = await client.PostAsync(formUrl, data);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Form submitted successfully!");
                }
                else
                {
                    Console.WriteLine($"Failed to submit form: {response.StatusCode} - {response.ReasonPhrase}");
                    Console.WriteLine($"Response content: {result}");
                }
            }
        }
    }
}