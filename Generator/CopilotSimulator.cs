using CopilotRagCache.Contracts;
using CopilotRagCache.Core;
namespace CopilotRagCache;

public class CopilotSimulator
{
    private readonly CacheManager _cache;
    private readonly IEnumerable<IRetriever> _retrievers;
    private readonly LlmClient _llm;

    public CopilotSimulator(CacheManager cache, IEnumerable<IRetriever> retrievers, string apiKey)
    {
        _cache = cache;
        _retrievers = retrievers;
        _llm = new LlmClient(apiKey);
    }

    public async Task RunAsync()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Copilot RAG Simulator ===");
        Console.ResetColor();

        Console.WriteLine("Loaded retrievers: " +
            string.Join(", ", _retrievers.Select(r => r.SourceName)));

        while (true)
        {
            Console.Write("\n> Enter your query (or 'exit'): ");
            var query = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(query) || query.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            var allContexts = new List<CodeContext>();

            foreach (var retriever in _retrievers)
            {
                try
                {
                    var cacheKey = $"{retriever.SourceName}:{query}";
                    IEnumerable<CodeContext>? retrieved = null;

                    if (_cache is IDictionary<string, IEnumerable<CodeContext>> dictCache && dictCache.TryGetValue(cacheKey, out var cached))
                    {
                        retrieved = cached;
                    }
                    else
                    {
                        retrieved = await retriever.RetrieveAsync(query);
                    }

                    if (retrieved != null)
                        allContexts.AddRange(retrieved);
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Retriever '{retriever.SourceName}' failed: {ex.Message}");
                    Console.ResetColor();
                }
            }

            if (allContexts.Count == 0)
            {
                Console.WriteLine("No relevant context found in codebase. Sending raw query to LLM...");
            }

            var topContexts = allContexts.Take(3).ToList();
            var contextText = string.Join(
                "\n---\n",
                topContexts.Select(c => $"[{c.Source}]\n{TrimContent(c.Content)}")
            );

            var systemPrompt = "You are an assistant that answers questions using the local data if possible, If not you say about it and search something Interesting.";
            var userPrompt = $"User question: {query}\n\nRelevant context:\n{contextText}\n\nAnswer clearly using this code. If it is not posible say it and answer sonething apropriete";

            var answer = await _llm.GenerateAsync(systemPrompt, userPrompt);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n🧠 LLM Answer:\n{answer}\n");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Shortens code content for better prompt efficiency.
    /// </summary>
    private static string TrimContent(string content, int maxLength = 800)
    {
        if (content.Length <= maxLength)
            return content;
        return content.Substring(0, maxLength) + "\n// ... truncated ...";
    }
}
