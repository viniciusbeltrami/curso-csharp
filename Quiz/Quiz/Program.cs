using System;
using System.Collections.Generic;

// --- INÍCIO DO PROGRAMA ---

// 1. CRIAÇÃO DO DICIONÁRIO DE PERGUNTAS E RESPOSTAS
// A chave (Key) é a pergunta (string).
// O valor (Value) é a resposta correta (string).
var quiz = new Dictionary<string, string>
{
    { "Qual é a cor do céu em um dia sem nuvens?", "Azul" },
    { "Qual é a capital do Brasil?", "Brasília" },
    { "Quanto é 5 * 5?", "25" },
    { "Qual linguagem de programação estamos usando para criar este quiz?", "C#" },
    { "Qual planeta é conhecido como 'Planeta Vermelho'?", "Marte" }
};

// Variável para armazenar a pontuação do jogador
int pontuacao = 0;

Console.WriteLine("--- Bem-vindo ao Quiz Super Rápido! ---");
Console.WriteLine("Responda às seguintes perguntas.\n");

// 2. LÓGICA PARA PERCORRER O QUIZ
// O loop 'foreach' vai passar por cada par de pergunta/resposta no dicionário.
foreach (var parPerguntaResposta in quiz)
{
    string pergunta = parPerguntaResposta.Key;
    string respostaCorreta = parPerguntaResposta.Value;

    // Mostra a pergunta para o usuário
    Console.WriteLine(pergunta);
    Console.Write("Sua resposta: ");
    string respostaDoUsuario = Console.ReadLine();

    // 3. VERIFICAÇÃO DA RESPOSTA
    // Comparamos a resposta do usuário com a resposta correta.
    // Usamos StringComparison.OrdinalIgnoreCase para que "c#" e "C#" sejam consideradas iguais.
    if (string.Equals(respostaDoUsuario, respostaCorreta, StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Correto! ✅\n");
        pontuacao++; // Incrementa a pontuação se a resposta estiver certa
    }
    else
    {
        Console.WriteLine($"Incorreto! ❌ A resposta correta era: {respostaCorreta}\n");
    }
}

// 4. EXIBIÇÃO DO RESULTADO FINAL
Console.WriteLine("--- Quiz Finalizado! ---");
// quiz.Count nos dá o número total de perguntas no dicionário.
Console.WriteLine($"Sua pontuação final é: {pontuacao} de {quiz.Count}.");

// Mensagem de encorajamento baseada na pontuação
if (pontuacao == quiz.Count)
{
    Console.WriteLine("Excelente! Você acertou todas!");
}
else
{
    Console.WriteLine("Continue estudando e tente novamente!");
}