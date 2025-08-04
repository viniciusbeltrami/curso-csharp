using System;
using System.Collections.Generic;

// --- INÍCIO DO PROGRAMA ---

// 1. CRIAÇÃO E POPULAÇÃO DO ESTOQUE
// Vamos usar um dicionário onde:
// - A chave (Key) é o nome do produto (string).
// - O valor (Value) é a quantidade em estoque (int).
var estoque = new Dictionary<string, int>
{
    // Adicionando alguns produtos iniciais ao estoque
    { "Maçã", 50 },
    { "Banana", 75 },
    { "Laranja", 30 },
    { "Leite", 24 },
    { "Pão", 40 }
};

Console.WriteLine("--- Sistema de Gerenciamento de Estoque ---");

// 2. MOSTRAR PRODUTOS DISPONÍVEIS (opcional, mas útil para o usuário)
Console.WriteLine("\nProdutos disponíveis em nosso estoque:");
foreach (var produto in estoque.Keys) // .Keys retorna uma coleção apenas com as chaves
{
    Console.WriteLine($" - {produto}");
}

// 3. SOLICITAR A ENTRADA DO USUÁRIO
Console.Write("\nDigite o nome do produto que você deseja consultar: ");
string produtoProcurado = Console.ReadLine();

// 4. LÓGICA DE BUSCA E EXIBIÇÃO DO RESULTADO
// Usamos o método TryGetValue para buscar o produto de forma segura.
// Ele evita que o programa quebre se o produto não for encontrado.
if (estoque.TryGetValue(produtoProcurado, out int quantidadeEncontrada))
{
    // Este bloco SÓ é executado se a chave (produtoProcurado) for encontrada.
    // A variável 'quantidadeEncontrada' recebe o valor do estoque automaticamente.
    Console.WriteLine($"\n✅ SUCESSO: Temos {quantidadeEncontrada} unidades de '{produtoProcurado}' em estoque.");
}
else
{
    // Este bloco é executado se a chave NÃO for encontrada.
    Console.WriteLine($"\n❌ ERRO: Desculpe, o produto '{produtoProcurado}' não foi encontrado em nosso estoque.");
}

Console.WriteLine("\n--- Consulta finalizada. ---");