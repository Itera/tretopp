using System.ClientModel;
using System.Text;
using Azure.AI.OpenAI;
using HuMotivatoren.Core.Models;
using HuMotivatoren.Core.Options;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace HuMotivatoren.Core.Services;

/// <summary>
/// Produces a short, persona-voiced weather comment. Mirrors
/// <see cref="AzureOpenAiMotivationService"/> but uses the shorter
/// weather-comment system template and a simpler {comment} JSON schema.
/// </summary>
public sealed class AzureOpenAiWeatherCommentService : IWeatherCommentService
{
    private readonly ChatClient _chat;
    private readonly PersonaFileLoader _personas;
    private readonly IWeatherService _weather;
    private readonly ILogger<AzureOpenAiWeatherCommentService> _logger;

    public AzureOpenAiWeatherCommentService(
        AzureOpenAiOptions options,
        PersonaFileLoader personas,
        IWeatherService weather,
        ILogger<AzureOpenAiWeatherCommentService> logger)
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

    public async Task<WeatherCommentResponse> CommentAsync(WeatherCommentRequest request, CancellationToken ct = default)
    {
        var weather = await _weather.GetAsync(request.Lat, request.Lon, ct).ConfigureAwait(false);

        var systemTemplate = _personas.LoadWeatherSystemTemplate();
        var personaMd = _personas.TryLoadPersona(request.Persona);
        var systemMessage = PersonaPrompt.BuildSystemPrompt(systemTemplate, personaMd, weather);

        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(systemMessage),
            new UserChatMessage("Gi én kort værkommentar i persona-stemmen."),
        };

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "weather_comment_response",
                jsonSchema: BinaryData.FromString(WeatherCommentJsonSchema),
                jsonSchemaFormatDescription: "Single-line persona-voiced weather comment.",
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

        var comment = WeatherCommentPrompt.ParseResponse(text.ToString());
        _logger.LogDebug("Weather comment produced for persona={Persona}", request.Persona ?? "<none>");

        return new WeatherCommentResponse(Comment: comment, Attribution: weather.Attribution);
    }

    // JSON Schema for the OpenAI structured-outputs feature. Keep in sync with
    // WeatherCommentDto in WeatherCommentPrompt.cs.
    private const string WeatherCommentJsonSchema = """
        {
          "type": "object",
          "additionalProperties": false,
          "properties": {
            "comment": { "type": "string" }
          },
          "required": ["comment"]
        }
        """;
}
