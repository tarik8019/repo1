using System.Net;
using System.Text.Json.Serialization;


namespace WPF.DTO
{
    public class ResponseApi<T>
    {


        [JsonPropertyName("statusCode")]
        public HttpStatusCode StatusCode { get; set; }

        [JsonPropertyName("isSuccess")]
        public bool IsSuccess { get; set; } = true;

        [JsonPropertyName("errorMessages")]
        public List<string> ErrorMessages { get; set; }

        [JsonPropertyName("result")]
        public T Result { get; set; }

    }

}
