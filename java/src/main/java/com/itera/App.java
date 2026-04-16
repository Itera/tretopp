package com.itera;

import io.javalin.Javalin;

public class App {

    public static void main(String[] args) {
        LlmClient llmClient = new LlmClient();

        Javalin app = Javalin.create().start(8080);

        app.get("/ask", ctx -> {
            String prompt = ctx.queryParam("prompt");
            if (prompt == null || prompt.isBlank()) {
                ctx.status(400).result("Missing query parameter: prompt");
                return;
            }
            String response = llmClient.ask(prompt);
            ctx.result(response);
        });
    }
}
