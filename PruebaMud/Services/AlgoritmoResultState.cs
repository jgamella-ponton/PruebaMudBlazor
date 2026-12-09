using PruebaMud.Models;

namespace PruebaMud.Services;

public class AlgoritmoResultState
{
    public AlgoritmoResponse? Resultado { get; set; }

    public void Limpiar()
    {
        Resultado = null;
    }
}