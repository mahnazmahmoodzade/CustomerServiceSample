using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using Microsoft.Extensions.Configuration;
using System.ClientModel;

namespace CustomerServiceSample.Console.Services;

public class AzureOpenAIService
{
    private readonly ChatClient _chatClient;
    private readonly ChatCompletionOptions _requestOptions;

    public AzureOpenAIService(IConfiguration configuration)
    {
        var azureOpenAIConfig = configuration.GetSection("AzureOpenAI");
        var endpoint = new Uri(azureOpenAIConfig["Endpoint"]!);
        var deploymentName = azureOpenAIConfig["DeploymentName"]!;
        var apiKey = azureOpenAIConfig["ApiKey"]!;

        var azureClient = new AzureOpenAIClient(endpoint, new AzureKeyCredential(apiKey));
        _chatClient = azureClient.GetChatClient(deploymentName);

        _requestOptions = new ChatCompletionOptions()
        {
            MaxOutputTokenCount = 13107,
            Temperature = 1.0f,
            TopP = 1.0f,
            FrequencyPenalty = 0.0f,
            PresencePenalty = 0.0f,
        };
    }

    public ClientResult<ChatCompletion> CompleteChat(List<ChatMessage> messages)
    {
        return _chatClient.CompleteChat(messages, _requestOptions);
    }
}
