using ApiParser.Models;
using ApiParser.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiParser.Controllers;

[ApiController]
[Route("api/v1/parse-content")]
public class ParseController : ControllerBase
{
    private readonly IContentParser _parser;

    public ParseController(IContentParser parser)
    {
        _parser = parser;
    }

    [HttpPost]
    public IActionResult Parse([FromBody] ParseRequest request)
    {
        try
        {
            var result = _parser.Parse(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
