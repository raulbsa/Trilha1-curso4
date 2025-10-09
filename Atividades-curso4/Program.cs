//try
//{
//    for (int i = 3; i >= 0; i--)
//    {
//        Console.WriteLine($"{10 / i}");
//    }
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Tivemos um problema: {ex.Message}");
//}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//using (HttpClient client = new HttpClient())
//{
//    try
//    {
//        string resposta = await client.GetStringAsync("https://www.cheapshark.com/api/1.0/deals");
//        Console.WriteLine(resposta);
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Temos um problema: {ex.Message}");
//    }
//}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//try
//{
//    Console.Write("Digite um número: ");
//    int a = int.Parse(Console.ReadLine()!);
//    Console.Write("Digite outro número: ");
//    int b = int.Parse(Console.ReadLine()!);

//    int resultado = a / b;
//    Console.WriteLine($"O resultado da divisão é {resultado}");
//} catch (Exception ex)
//{
//    Console.WriteLine($"Tivemos um problema: {ex.Message}");
//}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//List<int> numero = new List<int> { 1, 2, 3, 4, 5 };
//try
//{
//    Console.WriteLine(numero[6]);
//} catch (Exception ex)
//{
//    Console.WriteLine($"Tivemos um problema: {ex.Message}");
//}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//using Atividades_curso4;

//List<int> numeros = new List<int>();
//Teste teste = new Teste(numeros);


//try
//{
//    Console.WriteLine(numeros[0]);
//    Console.WriteLine(numeros[1]);
//    Console.WriteLine(numeros[2]);
//} catch (Exception ex)
//{
//    Console.WriteLine($"Tivemos um problema: {ex.Message}");
//}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//using (HttpClient client = new HttpClient())
//{
//    try
//    {
//        string resposta = await client.GetStringAsync("https://theaxolotlapi.netlify.app/");
//        Console.WriteLine(resposta);
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Temos um problema: {ex.Message}");
//    }
//}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//using System.Text.Json;

//using (HttpClient client = new HttpClient())
//{
//    try
//    {
//        // métodos que terminam com Async são assíncronos
//        // await espera a terefa ser concluída
//        string resposta = await client.GetStringAsync("https://www.anapioficeandfire.com/api/characters/16");
//        Console.WriteLine(resposta);
//        var filmes = JsonSerializer.Deserialize<List<string>>(resposta); // converter o JSON em objetos manipulavéis no C# (Desserialização)
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Temos um problema: {ex.Message}");
//    }


//}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//using System.Text.Json;
//using Atividades_curso4;

//using (HttpClient client = new HttpClient())
//{
//    try
//    {
//        string resposta = await client.GetStringAsync("https://www.anapioficeandfire.com/api/characters/16");
//        //Console.WriteLine(resposta);
//        var got = JsonSerializer.Deserialize<GameOfThrones>(resposta)!;
//        got.ExibirInformacoes();
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Temos um problema: {ex.Message}");
//    }
    
//}

