using FashionTryOn.Api.DTOs;

namespace FashionTryOn.Api.Services;

public interface IOutfitService
{
    IEnumerable<OutfitResponseDto> GetAllOutfits();
    OutfitResponseDto? GetOutfitById(int id);
}
