using Etsasy.DTOs;
using Etsasy.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Data;


namespace Etsasy.Service
{
    public static class EtsasyService
    {
        public static (int, ProduitsDTO) UpdateProduit(long userId, long productId, ProduitsDTO produit)
        {
            using SqlConnection conn = new(new ConfigurationBuilder()
                                           .AddJsonFile("appsettings.json")
                                           .Build()
                                           .GetConnectionString("Context")!);

            using SqlCommand cmd = new(
                @"UPDATE Produits SET produit_nom = @nom , produit_description = @desc , produit_prix = @prix ,
                  produit_categorie = @categorie WHERE produit_id = @id ", conn);

            cmd.Parameters.AddRange(new[]
            {
                new SqlParameter("@id", productId),
                new SqlParameter("@nom", produit.Nom),
                new SqlParameter("@desc", produit.Description),
                new SqlParameter("@prix", produit.Prix),
                new SqlParameter("@categorie", produit.Categorie)
            });
            conn.Open();

            int res = cmd.ExecuteNonQuery();

            conn.Dispose();
            return (res, produit);
        }

     
    }
}
