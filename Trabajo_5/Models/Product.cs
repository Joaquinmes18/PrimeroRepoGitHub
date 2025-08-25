public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }  // ← corregido aquí
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty; // ← para evitar CS8618
}