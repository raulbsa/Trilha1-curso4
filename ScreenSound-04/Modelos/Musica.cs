using System.Text.Json.Serialization;

namespace ScreenSound_04.Modelos;

internal class Musica
{
    [JsonPropertyName("song")] // É um atributo que representa um metadado específico para a propriedade nome
    public string? Nome { get; set; } // O ? indica que a propriedade pode ser nula
    [JsonPropertyName("artist")]
    public string? Artista { get; set; }

    [JsonPropertyName("duration_ms")]
    public int Duracao { get; set; }
    [JsonPropertyName("genre")]
    public string? Genero { get; set; }
    [JsonPropertyName("key")]
    public int Key { get; set; }

    public void ExibirDetalhesDaMusica()
    {
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Música: {Nome}");
        Console.WriteLine($"Duração em segundos: {Duracao /1000}");
        Console.WriteLine($"Gênero musical: {Genero}");
        string chave = "";
        if (Key == 0)
        {
            chave = "C";
        }
        else if (Key == 1) {
            chave= "C#";
        }
        else if (Key == 2)
        {
            chave = "D";
        }
        else if (Key == 3)
        {
            chave = "D#";
        }
        else if (Key == 4)
        {
            chave = "E";
        }
        else if (Key == 5)
        {
            chave = "F";
        }
        Console.WriteLine($"Código: {chave}");
    }
}
