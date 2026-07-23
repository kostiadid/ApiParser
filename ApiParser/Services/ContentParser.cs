using ApiParser.Models;
using ApiParser.Services;
using System.Text;
using System.Text.Json;
using ApiParser.Enums;
public class ContentParser : IContentParser
{
    public ParseResponse Parse(ParseRequest request)
    {

        if (!IsSupportedType(request.Type))
            return Error("Unsupported type");

        string decoded;
        try
        {
            var bytes = Convert.FromBase64String(request.Content);
            decoded = Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            return Error("Encoding error");
        }

        object data;
        int count;

        if (request.Type == ContentType.CSV)
        {
            var lines = decoded.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var parsed = lines.Select(line => line.Split(',', StringSplitOptions.TrimEntries)).ToList();

            data = parsed;
            count = parsed.Count;
        }
        else
        {
            try
            {
                var json = JsonSerializer.Deserialize<object>(decoded);
                data = json;
                count = 1;
            }
            catch (JsonException ex)
            {
                return Error("Invalid JSON format");
            }
        }

        return Ok(data, count);
    }


    private bool IsSupportedType(ContentType type)
    {
        return type == ContentType.CSV || type == ContentType.JSON;
    }

    private string DecodeBase64(string base64)
    {
        var bytes = Convert.FromBase64String(base64);
        return Encoding.UTF8.GetString(bytes);
    }


    private ParseResponse Ok(object data, int count)
    {
        return new ParseResponse
        {
            Status = "OK",
            Count = count,
            Data = data
        };
    }
    private ParseResponse Error(string message)
    {
        return new ParseResponse
        {
            Status = "ERROR",
            Count = 0,
            Data = new { message }
        };
    }

}
