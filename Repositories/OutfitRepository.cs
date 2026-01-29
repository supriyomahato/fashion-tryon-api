using FashionTryOn.Api.Models;

namespace FashionTryOn.Api.Repositories;

public class OutfitRepository : IOutfitRepository
{
    private readonly List<Outfit> _outfits = new()
    {
        new Outfit
        {
            Id = 1,
            Name = "Casual Denim Jacket",
            Category = "Men",
            ImageUrl = "https://example.com/jacket.png",
            AffiliateUrl = "https://affiliate-link.com/jacket"
        },
        new Outfit
        {
            Id = 2,
            Name = "Summer Floral Dress",
            Category = "Women",
            ImageUrl = "https://example.com/dress.png",
            AffiliateUrl = "https://affiliate-link.com/dress"
        }
    };

    public IEnumerable<Outfit> GetAll()
    {
        return _outfits;
    }

    public Outfit? GetById(int id)
    {
        return _outfits.FirstOrDefault(o => o.Id == id);
    }
}
