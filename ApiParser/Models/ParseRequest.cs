using System.Net.Mime;

namespace ApiParser.Models
{

    public class ParseRequest
    {
        public ContentType Type { get; set; }
        public string Content { get; set; }
    }
}
