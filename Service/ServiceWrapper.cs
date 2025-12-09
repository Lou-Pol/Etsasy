using Etsasy.DTOs;
using Etsasy.Models;
using Etsasy.Service;

namespace Etsasy.Service
{
    public static class ServiceWrapper
    {
        public static Task<(int, ProduitsDTO)> UpdateProduit(long userId, long productId , ProduitsDTO produit)
        => Task.Run(() => Service.EtsasyService.UpdateProduit(userId, productId, produit));
    }
}
