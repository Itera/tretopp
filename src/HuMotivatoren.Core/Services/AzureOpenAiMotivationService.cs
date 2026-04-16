using System.ClientModel;
using System.Text;
using Azure.AI.OpenAI;
using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Options;
using OpenAI.Chat;

namespace HuMotivatoren.Core.Services;

/// <summary>
/// Primary production implementation. Talks to Azure OpenAI (gpt-4o-mini or whichever
/// deployment is configured) and asks for a structured JSON response that maps
/// directly to <see cref="MotivationResponse"/>.
/// </summary>
public sealed class AzureOpenAiMotivationService : IMotivationService
{
    private readonly ChatClient _chat;

    public AzureOpenAiMotivationService(AzureOpenAiOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Endpoint))
            throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT is not configured.");
        if (string.IsNullOrWhiteSpace(options.Deployment))
            throw new InvalidOperationException("AZURE_OPENAI_DEPLOYMENT is not configured.");
        if (string.IsNullOrWhiteSpace(options.ApiKey))
            throw new InvalidOperationException("AZURE_OPENAI_API_KEY is not configured.");

        var azure = new AzureOpenAIClient(
            new Uri(options.Endpoint),
            new ApiKeyCredential(options.ApiKey));
        _chat = azure.GetChatClient(options.Deployment);
    }

    public async Task<MotivationResponse> MotivateAsync(MotivationRequest request, CancellationToken ct = default)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(MotivationPrompt.GetSystemPrompt(request.Persona)),
            new UserChatMessage(MotivationPrompt.BuildUserContent(request)),
        };

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "motivation_response",
                jsonSchema: BinaryData.FromString(MotivationJsonSchema),
                jsonSchemaFormatDescription: "Structured HuMotivatoren response payload.",
                jsonSchemaIsStrict: true),
        };

        ClientResult<ChatCompletion> result = await _chat.CompleteChatAsync(messages, options, ct).ConfigureAwait(false);

        var content = result.Value.Content;
        var text = new StringBuilder();
        foreach (var part in content)
        {
            if (part.Kind == ChatMessageContentPartKind.Text)
                text.Append(part.Text);
        }

        return MotivationPrompt.ParseResponse(text.ToString());
    }

    // JSON Schema for the OpenAI structured-outputs feature. Keep in sync with
    // MotivationResponseDto in MotivationPrompt.cs.
    private const string MotivationJsonSchema = """
        {
          "type": "object",
          "additionalProperties": false,
          "properties": {
            "headline": { "type": "string" },
            "pep": { "type": "string" },
            "facts": {
              "type": "array",
              "minItems": 2,
              "items": { "type": "string" }
            },
            "suggestions": {
              "type": "array",
              "minItems": 2,
              "items": { "type": "string" }
            }
          },
          "required": ["headline", "pep", "facts", "suggestions"]
        }
        """;
}
