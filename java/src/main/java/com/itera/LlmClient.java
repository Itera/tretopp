package com.itera;

import com.fasterxml.jackson.databind.ObjectMapper;

import java.net.URI;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.util.List;
import java.util.Map;

public class LlmClient {

    private static final String ENDPOINT =
        "https://openai-itera-hackathon-dev.openai.azure.com/openai/deployments/gpt-4o-mini/chat/completions?api-version=2025-01-01-preview";
    private static final String API_KEY =
        "FaLKul23dDwg16YdKK6Q7lLX3gT27y8yUyumKQp0ElFeZwqGs9fuJQQJ99CDACfhMk5XJ3w3AAABACOGikdh";

    private final HttpClient http = HttpClient.newHttpClient();
    private final ObjectMapper mapper = new ObjectMapper();

    private static final String SYSTEM_PROMPT = System.getenv().getOrDefault(
        "SYSTEM_PROMPT",
        "Present yourself as Chuck Norris, and answer as Chuck Norris, adding some stupid Chuck Norris related jokes"
    );

    public String ask(String prompt, String inject) throws Exception {
        String userContent = (inject != null && !inject.isBlank())
            ? prompt + "\n\n" + inject
            : prompt;

        Map<String, Object> body = Map.of(
            "messages", List.of(
                Map.of("role", "system", "content", SYSTEM_PROMPT),
                Map.of("role", "user", "content", userContent)
            )
        );

        String json = mapper.writeValueAsString(body);

        HttpRequest request = HttpRequest.newBuilder()
            .uri(URI.create(ENDPOINT))
            .header("Content-Type", "application/json")
            .header("api-key", API_KEY)
            .POST(HttpRequest.BodyPublishers.ofString(json))
            .build();

        HttpResponse<String> response = http.send(request, HttpResponse.BodyHandlers.ofString());

        var root = mapper.readTree(response.body());
        return root.at("/choices/0/message/content").asText();
    }
}
