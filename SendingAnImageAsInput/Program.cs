// Initialize the ChatClient
using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using System.Text.Json;

string endpoint = "https://ai102-practice-testtt.cognitiveservices.azure.com/";
string apiKey = "ARnJPnBtTXuRRJYvRpS25N0VGGQ45V8uiA6gF7Ug6gZH4QIGCsppJQQJ99BHACYeBjFXJ3w3AAAAACOGACZZ";

AzureKeyCredential credential = new AzureKeyCredential(apiKey);
AzureOpenAIClient azureClient = new(new Uri(endpoint), credential);

ChatClient chatClient = azureClient.GetChatClient("gpt-4.1");

string basePath = AppContext.BaseDirectory;
string filePath = Path.Combine(basePath, "img1.jpg");
if (!File.Exists(filePath))
{
    Console.WriteLine("File not found: " + filePath);
    return;
}

byte[] imageBytes = File.ReadAllBytes(filePath);
BinaryData imageData = new BinaryData(imageBytes);

var textPart = ChatMessageContentPart.CreateTextPart("Describe this picture:");
var imgPart = ChatMessageContentPart.CreateImagePart(imageData, "image.jpg", ChatImageDetailLevel.High);

var chatMessages = new List<ChatMessage>
{
    new SystemChatMessage("You are an assistant who helps to describe images."),
    new UserChatMessage(textPart, imgPart)
};

var options = new ChatCompletionOptions
{
    Temperature = 0.7f,
    MaxOutputTokenCount = 1024
};

try
{
    ChatCompletion chatCompletion = await chatClient.CompleteChatAsync(chatMessages, options);

    if (chatCompletion != null)
    {
        Console.WriteLine($"[ASSISTANT]:");
        Console.WriteLine(JsonSerializer.Serialize(chatCompletion, new JsonSerializerOptions { WriteIndented = true }));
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