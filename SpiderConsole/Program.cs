using System.Text.Json.Serialization;

using var httpClient = new HttpClient();

const string url =
    "https://servicodados.ibge.gov.br/api/v1/localidades/municipios?orderBy=nome";

try
{
    Console.WriteLine("Consultando municípios do IBGE...");

    var municipios = await httpClient.GetFromJsonAsync<List<Municipio>>(url);

    if (municipios == null || municipios.Count == 0)
    {
        Console.WriteLine("Nenhum município encontrado.");
        return;
    }

    Console.WriteLine($"\nTotal de municípios: {municipios.Count}\n");

    foreach (var municipio in municipios)
    {
        var uf = municipio.Microrregiao?.Mesorregiao?.UF;

        Console.WriteLine(
            $"{municipio.Id} | {municipio.Nome} | {uf?.Sigla} | {uf?.Nome}");
    }

    Console.WriteLine("\nConsulta finalizada.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Erro na requisição: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Erro: {ex.Message}");
}

public class Municipio
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("microrregiao")]
    public MicroRegiao? Microrregiao { get; set; }
}

public class MicroRegiao
{
    [JsonPropertyName("mesorregiao")]
    public MesoRegiao? Mesorregiao { get; set; }
}

public class MesoRegiao
{
    [JsonPropertyName("UF")]
    public UnidadeFederativa? UF { get; set; }
}

public class UnidadeFederativa
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("sigla")]
    public string Sigla { get; set; } = string.Empty;

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;
}
