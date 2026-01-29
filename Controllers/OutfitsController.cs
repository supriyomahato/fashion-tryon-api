using Microsoft.AspNetCore.Mvc;
using FashionTryOn.Api.DTOs;

namespace FashionTryOn.Api.Controllers;

[ApiController]
[Route("api/outfits")]
public class OutfitsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetOutfits()
    {
        var outfits = new List<OutfitResponseDto>
        {
            new()
            {
                Id = 1,
                Name = "Casual Denim Jacket",
                ImageUrl = "https://example.com/jacket.png",
                AffiliateUrl = "https://affiliate-link.com/jacket"
            },
            new()
            {
                Id = 2,
                Name = "Summer Floral Dress",
                ImageUrl = "https://example.com/dress.png",
                AffiliateUrl = "https://affiliate-link.com/dress"
            }
        };

        return Ok(outfits);
    }
}
