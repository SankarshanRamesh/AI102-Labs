using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        string endpoint = "https://ai102-practice-testtt.cognitiveservices.azure.com/";
        string apiKey = "ARnJPnBtTXuRRJYvRpS25N0VGGQ45V8uiA6gF7Ug6gZH4QIGCsppJQQJ99BHACYeBjFXJ3w3AAAAACOGACZZ";

        AzureKeyCredential credential = new AzureKeyCredential(apiKey);

        // Initialize the AzureOpenAIClient
        AzureOpenAIClient azureClient = new(new Uri(endpoint), credential);

        // Initialize the ChatClient with the specified deployment name
        ChatClient chatClient = azureClient.GetChatClient("gpt-4.1");

        // List of messages to send
        var messages = new List<ChatMessage>
    {
        new SystemChatMessage(@"You are an AI assistant that helps people find information."),
              new UserChatMessage(@"hello"),
              new AssistantChatMessage(@"Hello! How can I help you today?"),
              new UserChatMessage(@"What is Azure?"),
    };

        var options = new ChatCompletionOptions
        {
            Temperature = (float)0.7,
            MaxOutputTokenCount = 13107,

            TopP = (float)0.95,
            FrequencyPenalty = (float)0,
            PresencePenalty = (float)0
        };

        try
        {
            // Create the chat completion request
            ChatCompletion completion = await chatClient.CompleteChatAsync(messages, options);

            // Print the response
            if (completion != null)
            {
                Console.WriteLine(JsonSerializer.Serialize(completion, new JsonSerializerOptions() { WriteIndented = true }));
            }
            else
            {
                Console.WriteLine("No response received.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        //Run a multi-turn conversation
        List<ChatMessage> multiTurn= new List<ChatMessage>()
        {
            new SystemChatMessage("You are a helpful assistant."),
            new UserChatMessage("I am going to Paris, what should I see?"),
        };

        var multiTurnResponse = chatClient.CompleteChat(multiTurn);
        System.Console.WriteLine(multiTurnResponse.Value.Content[0].Text);
        // Append the model response to the chat history.
        multiTurn.Add(new AssistantChatMessage(multiTurnResponse.Value.Content[0].Text));
        // Append new user question.
        multiTurn.Add(new UserChatMessage("What is so great about #1?"));

        multiTurnResponse = chatClient.CompleteChat(multiTurn);
        System.Console.WriteLine(multiTurnResponse.Value.Content[0].Text);

        //Stream the output
        List<ChatMessage> messagesForStream = new List<ChatMessage>()
        {
            new SystemChatMessage("You are a helpful assistant."),
            new UserChatMessage("I am going to Paris, what should I see?"),
        };

        var response = chatClient.CompleteChatStreaming(messagesForStream);

        foreach (StreamingChatCompletionUpdate update in response)
        {
            foreach (ChatMessageContentPart updatePart in update.ContentUpdate)
            {
                System.Console.Write(updatePart.Text);
            }
        }
        System.Console.WriteLine("");
    }
}
