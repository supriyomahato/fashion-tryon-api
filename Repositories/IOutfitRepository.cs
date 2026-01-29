using FashionTryOn.Api.Models;

namespace FashionTryOn.Api.Repositories;

public interface IOutfitRepository
{
    IEnumerable<Outfit> GetAll();
    Outfit? GetById(int id);
}
