namespace Etsasy.Models;

public class Utilisateurs
{
    public long Id { get; set; }
    public required string Nom { get; set; }
    public required string Mail { get; set; }
    public required string MotDePasse { get; set; }
}