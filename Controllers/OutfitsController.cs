using Microsoft.AspNetCore.Mvc;
using FashionTryOn.Api.Services;

namespace FashionTryOn.Api.Controllers;

[ApiController]
[Route("api/outfits")]
public class OutfitsController : ControllerBase
{
    private readonly IOutfitService _outfitService;

    public OutfitsController(IOutfitService outfitService)
    {
        _outfitService = outfitService;
    }

    // GET: /api/outfits
    [HttpGet]
    public IActionResult GetAll()
    {
        var outfits = _outfitService.GetAllOutfits();
        return Ok(outfits);
    }

    // GET: /api/outfits/{id}
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var outfit = _outfitService.GetOutfitById(id);
        if (outfit == null)
            return NotFound();

        return Ok(outfit);
    }
}
