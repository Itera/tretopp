using HuMotivatoren.Core.Models;

namespace HuMotivatoren.Core.Services;

public class MotivationService
{
    public MotivationResponse Motivate(MotivationRequest request)
    {
        var task = string.IsNullOrWhiteSpace(request.Task) ? "whatever you're about to do" : request.Task.Trim();

        return new MotivationResponse(
            Headline: $"Tid for å knuse: {task}",
            Pep: "Du har gjort vanskeligere ting før frokost. Igang!",
            Facts: new[]
            {
                "94% av alle store bragder starter med det første steget (kilde: vel... sunn fornuft).",
                "Hjernen bruker ca. 20% av kroppens energi — den er designet for å løse akkurat dette."
            },
            Suggestions: new[]
            {
                "Sett en 15-min timer og bare begynn.",
                "Si oppgaven høyt som om du allerede har fikset den."
            });
    }
}
