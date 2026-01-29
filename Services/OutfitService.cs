using FashionTryOn.Api.DTOs;
using FashionTryOn.Api.Repositories;

namespace FashionTryOn.Api.Services;

public class OutfitService : IOutfitService
{
    private readonly IOutfitRepository _repository;

    public OutfitService(IOutfitRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<OutfitResponseDto> GetAllOutfits()
    {
        return _repository.GetAll()
            .Select(o => new OutfitResponseDto
            {
                Id = o.Id,
                Name = o.Name,
                ImageUrl = o.ImageUrl,
                AffiliateUrl = o.AffiliateUrl
            });
    }

    public OutfitResponseDto? GetOutfitById(int id)
    {
        var outfit = _repository.GetById(id);
        if (outfit == null) return null;

        return new OutfitResponseDto
        {
            Id = outfit.Id,
            Name = outfit.Name,
            ImageUrl = outfit.ImageUrl,
            AffiliateUrl = outfit.AffiliateUrl
        };
    }
}
