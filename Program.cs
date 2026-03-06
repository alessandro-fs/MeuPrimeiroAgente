using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

// 1. Configurar o Kernel para usar o Ollama local
var builder = Kernel.CreateBuilder();

// O Ollama aceita o formato da OpenAI, então usamos o conector de OpenAI 
// apontando para o endpoint local do Ollama
builder.AddOpenAIChatCompletion(
    modelId: "llama3", 
    apiKey: "no-key-needed", // Ollama não pede chave
    endpoint: new Uri("http://localhost:11434/v1/") 
);

var kernel = builder.Build();
var chatService = kernel.GetRequiredService<IChatCompletionService>();

// 2. Iniciar uma conversa simples
ChatHistory history = new("Você é um assistente técnico de programação C#.");

Console.WriteLine("Agente Local Pronto! Digite algo:");

while (true)
{
    Console.Write("\nVocê: ");
    var pergunta = Console.ReadLine();
    history.AddUserMessage(pergunta!);

    var resposta = await chatService.GetChatMessageContentAsync(history, kernel: kernel);
    
    Console.WriteLine($"\nIA: {resposta}");
    history.AddAssistantMessage(resposta.ToString());
}