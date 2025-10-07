using ScreenSound_04.Modelos;

namespace ScreenSound_04.Filtros;

internal class LinqOrder
{
    public static void ExibirListaDeArtistasOrdenados(List<Musica> musicas)
    {
        var artistasOrdenados = musicas.OrderBy(musica => 
        musica.Artista).Select(musica => musica.Artista).Distinct().ToList(); // ordena pela propriedade Artista (musica.Artista)
                                                                              // seleciona apenas a propriedade artista (Select(musica => musica.Artista)
                                                                              // não repete o mesmo artista caso apareça mais de uma vez (Distinct())
                                                                              // transforma em uma lista (ToList())
        Console.WriteLine("Lista de artistas ordenados");
        foreach (var artista in artistasOrdenados)
        {
            Console.WriteLine($"- {artista}");
        }
    }

    
}
