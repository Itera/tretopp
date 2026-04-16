using System.ClientModel;
using System.Text;
using Azure.AI.OpenAI;
using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Options;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace HuMotivatoren.Core.Services;

/// <summary>
/// Primary production implementation. Talks to Azure OpenAI (gpt-4o-mini or whichever
/// deployment is configured) and asks for a structured JSON response that maps
/// directly to <see cref="MotivationResponse"/>.
/// </summary>
public sealed class AzureOpenAiMotivationService : IMotivationService
{
    // Oslo — hardcoded default until the frontend passes a location.
    private const double DefaultLatitude = 59.9139;
    private const double DefaultLongitude = 10.7522;

    private readonly ChatClient _chat;
    private readonly PersonaFileLoader _personas;
    private readonly IWeatherService _weather;
    private readonly ILogger<AzureOpenAiMotivationService> _logger;

    public AzureOpenAiMotivationService(
        AzureOpenAiOptions options,
        PersonaFileLoader personas,
        IWeatherService weather,
        ILogger<AzureOpenAiMotivationService> logger)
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
        _personas = personas;
        _weather = weather;
        _logger = logger;
    }

    public async Task<MotivationResponse> MotivateAsync(MotivationRequest request, CancellationToken ct = default)
    {
        var systemTemplate = _personas.LoadMotivationSystemTemplate();
        var personaMd = _personas.TryLoadPersona(request.Persona);
        var weather = await TryFetchWeatherAsync(ct).ConfigureAwait(false);

        var systemMessage = PersonaPrompt.BuildSystemPrompt(systemTemplate, personaMd, weather);

        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(systemMessage),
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

    private async Task<WeatherSnapshot?> TryFetchWeatherAsync(CancellationToken ct)
    {
        try
        {
            return await _weather.GetAsync(DefaultLatitude, DefaultLongitude, ct).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Weather fetch failed — falling back to prompt without weather.");
            return null;
        }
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
