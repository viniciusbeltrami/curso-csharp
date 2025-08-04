// 1. CRIAÇÃO DO DICIONÁRIO
// A chave (Key) é o nome do aluno (string).
// O valor (Value) é uma LISTA de notas (List<double>).
var alunos = new Dictionary<string, List<double>>();

// 2. ADICIONANDO UM ALUNO E SUAS NOTAS
// Criamos uma lista de notas para o aluno "Carlos"
List<double> notasDoCarlos = new List<double> { 8.5, 9.0, 7.5, 10.0 };

// Adicionamos o aluno "Carlos" e sua lista de notas ao dicionário
alunos.Add("Carlos", notasDoCarlos);

// Você pode adicionar mais alunos para demonstrar a flexibilidade
alunos.Add("Ana", new List<double> { 7.0, 6.5, 8.0, 9.5 });

// --- AGORA VAMOS PROCESSAR O ALUNO "CARLOS" ---

// 3. RECUPERANDO OS DADOS DO ALUNO
string nomeDoAluno = "Carlos";

// Usamos TryGetValue para buscar o aluno de forma segura,
// evitando erros se o aluno não existir no dicionário.
if (alunos.TryGetValue(nomeDoAluno, out List<double> notasEncontradas))
{
    // Se o aluno foi encontrado, a variável 'notasEncontradas' agora contém a lista de suas notas.

    // 4. CALCULANDO A MÉDIA
    // O método .Average() da biblioteca LINQ calcula a média de uma lista de números.
    double media = notasEncontradas.Average();

    // Uma alternativa manual seria:
    // double soma = notasEncontradas.Sum();
    // double media = soma / notasEncontradas.Count;

    // 5. MOSTRANDO O RESULTADO
    Console.WriteLine($"Aluno: {nomeDoAluno}");
    Console.WriteLine($"Notas: {string.Join(", ", notasEncontradas)}"); // string.Join formata a lista para exibição
    Console.WriteLine($"Média: {media:F2}"); // :F2 formata o número para exibir apenas 2 casas decimais
}
else
{
    // Este bloco é executado se o aluno não for encontrado no dicionário
    Console.WriteLine($"O aluno '{nomeDoAluno}' não foi encontrado.");
}

