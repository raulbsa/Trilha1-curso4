namespace Atividades_curso4;
using System.Text.Json.Serialization;

internal class GameOfThrones
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("gender")]
    public string? Genero { get; set; }
    [JsonPropertyName("culture")]
    public string? Cultura { get; set; }
    [JsonPropertyName("titles")]
    public List<string>? Titulos { get; set; }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"Nome: {Name}");
        Console.WriteLine($"Gênero: {Genero}");
        Console.WriteLine($"Cultura: {Cultura}");
        Console.WriteLine($"Títulos: {string.Join(", ", Titulos ?? new List<string>())}");
    }

}
