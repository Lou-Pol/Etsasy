using Etsasy.Enums;
namespace Etsasy.Models;

public class Produits
{
    public long Id { get; set; }
    public required string Nom { get; set; }
    public string? Description { get; set; }
    public decimal Prix { get; set; }
    public EnumCategories? Categorie { get; set; }
}