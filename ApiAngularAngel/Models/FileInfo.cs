using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace ApiAngularAngel.Models
{
    public class FileModel
    {
        [JsonPropertyName("filename")]
        public string Filename { get; set; } = string.Empty;

        [JsonPropertyName("filecontent")]
        public string Filecontent { get; set; } = string.Empty;
    }

    public class FileInfo
    {
        [JsonPropertyName("fileName")]
        public string FileName { get; set; } = string.Empty;

        [JsonPropertyName("urlPath")]
        public string UrlPath { get; set; } = string.Empty;
    }
}
