using ApiParser.Models;

namespace ApiParser.Services
{
    public interface IContentParser
    {
        ParseResponse Parse(ParseRequest request);
    }
}
