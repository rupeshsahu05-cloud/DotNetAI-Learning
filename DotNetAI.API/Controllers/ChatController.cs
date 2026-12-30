using Azure.AI.OpenAI;
using Microsoft.AspNetCore.Mvc;
using OpenAI;
using OpenAI.Chat;
using static DotNetAI.API.Models.ChatModels;

namespace DotNetAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : Controller
    {
        private readonly AzureOpenAIClient _azureClinet;
        private readonly OpenAIClient _openAIClient;
        private readonly IConfiguration _config;

        public ChatController(AzureOpenAIClient azureClinet, OpenAIClient openAIClient, IConfiguration config)
        {
            _azureClinet = azureClinet;
            _openAIClient = openAIClient;
            _config = config;
        }

        [HttpPost]
        public async Task<ActionResult<ChatResponse>> Post([FromBody] ChatRequest request,
            [FromQuery] string provider = "azure")
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message cannot be empty.");

            //var chatClient = _azureClinet 
            //    .GetChatClient(_config["AzureOpenAI:DeploymentName"]);

            (ChatClient chatClient, string providerName) = provider.ToLower() switch
            {
                "azure" => (_azureClinet.GetChatClient(_config["AzureOpenAI:DeploymentName"]), "Azure OpenAI"),
                "openai" => (_openAIClient.GetChatClient(_config["OpenAI:DeploymentName"]), "OpenAI"),
                _ => throw new ArgumentException("Invalid provider specified.")
            };

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("You are a helpful .NET developer assistant. Keep answers concise."),
                new UserChatMessage(request.Message)
            };

            var result = await chatClient.CompleteChatAsync(messages);

            return Ok(new ChatResponse(result.Value.Content[0].Text, "Azure OpenAI"));
        }
    }
}
