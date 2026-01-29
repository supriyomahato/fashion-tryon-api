using Microsoft.AspNetCore.Mvc;

namespace FashionTryOn.Api.Controllers;

[ApiController]
[Route("api/images")]
public class ImagesController : ControllerBase
{
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No image uploaded");

        // MVP: just simulate storage
        var imageUrl = $"https://fake-storage.com/{Guid.NewGuid()}_{file.FileName}";

        return Ok(new { imageUrl });
    }
}
