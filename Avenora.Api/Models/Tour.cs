namespace Avenora.Api.Models;

public class Tour
{
    public int Id { get; set; }

    public required string Name { get; set; } // required əlavə edildi

    public required string Description { get; set; }

    public required string ImagePath { get; set; }

    public required string Category { get; set; }

    public decimal Price { get; set; }

    public bool IsVisaRequired { get; set; }

    public double Rating { get; set; }
}