using System.Data;

namespace Etsasy.DTOs;

public class ProduitsDTO
{
    public long Id { get; set; }
    public required string Nom { get; set; }
    public string? Description { get; set; }
    public decimal Prix { get; internal set; }
    public int Categorie { get; internal set; }
}