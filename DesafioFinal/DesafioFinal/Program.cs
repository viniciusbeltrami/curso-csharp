Dictionary<string, List<double>> bandasRegistradas = new Dictionary<string, List<double>>();

bandasRegistradas.Add("The Beatles", new List<double> { 9.5, 10, 10 });
bandasRegistradas.Add("Nirvana", new List<double> { 8, 7.5, 9 });
bandasRegistradas.Add("Banda sem notas", new List<double>());

MediasBandas(bandasRegistradas);

void ExibirTitulo(string titulo)
{
    int quantidadeDeLetras = titulo.Length;
    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*');
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n");
}

void MediasBandas(Dictionary<string, List<double>> bandas)
{
    List<double> avaliacoesEncontradas;
    string bandaDesejada;
    Console.Clear();

    Console.WriteLine("Qual banda você deseja ver a média de avaliações?");
    bandaDesejada = Console.ReadLine()!;

    if (bandas.TryGetValue(bandaDesejada, out avaliacoesEncontradas!))
    {
        Console.WriteLine($"Banda '{bandaDesejada}' encontrada!");

        if (avaliacoesEncontradas != null && avaliacoesEncontradas.Any())
        {         
            Console.WriteLine("Suas avaliações são: " + string.Join(", ", avaliacoesEncontradas));
            Console.WriteLine($"A média da banda {bandaDesejada} é: {avaliacoesEncontradas.Average():F2}");
        }
        else
        {
            Console.WriteLine($"A banda {bandaDesejada} foi encontrada, mas não possui avaliações registradas.");
        }
    }
    else
    {
        Console.WriteLine($"Banda '{bandaDesejada}' não encontrada.");
    }

    Thread.Sleep(5000);
    Console.Clear();
}