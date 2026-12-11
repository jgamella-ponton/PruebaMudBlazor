namespace PruebaMud.Models;

public class AlgoritmoResponse
{
    public string Status { get; set; } = "ok";
    public string Message { get; set; } = "";
    public string Version { get; set; } = "";
    public DateTimeOffset PublicationDate { get; set; }
    public long? RequestId { get; set; }
    public string? PlateCode { get; set; }
    public List<CurveResult> Results { get; set; } = new();
}

public class CurveResult
{
    public string? ImsName { get; set; }

    public double? Potencia { get; set; }

    public double? Sensibilidad { get; set; }
}