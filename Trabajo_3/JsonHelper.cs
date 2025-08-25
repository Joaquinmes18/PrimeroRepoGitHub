public class JsonHelper
{
    public string name { get; set; }
}
public class NombreRequest
{
    public string Nombre { get; set; } = string.Empty;
}
public class CalculationRequest
{
    public double Number1 { get; set; }
    public double Number2 { get; set; }
    public string Operator { get; set; }
}

