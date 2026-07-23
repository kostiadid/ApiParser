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
            decoded = DecodeBase64(request.Content);
        }
        catch
        {
            return Error("Invalid Base64 content");
        }

        try
        {
            return request.Type == ContentType.CSV
                ? ParseCsv(decoded)
                : ParseJson(decoded);
        }
        catch
        {
            return Error("Invalid data format");
        }
    }

    // validators
    private bool IsSupportedType(ContentType type)
    {
        return type == ContentType.CSV || type == ContentType.JSON;
    }

    private string DecodeBase64(string base64)
    {
        var bytes = Convert.FromBase64String(base64);
        return Encoding.UTF8.GetString(bytes);
    }

    //parser helpers 
    private ParseResponse ParseCsv(string decoded)
    {
        var lines = decoded.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var parsed = lines.Select(line => line.Split(',', StringSplitOptions.TrimEntries)).ToList();

        return Ok(parsed, parsed.Count);
    }

    private ParseResponse ParseJson(string decoded)
    {
        var json = JsonSerializer.Deserialize<object>(decoded);
        return Ok(json, 1);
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
