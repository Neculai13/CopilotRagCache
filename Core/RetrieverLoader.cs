using System.Reflection;
using CopilotRagCache.Contracts;

namespace CopilotRagCache.Core;
public static class RetrieverLoader
{
    public static List<IRetriever> LoadAll(string pluginPath)
    {
        var result = new List<IRetriever>();
        if (!Directory.Exists(pluginPath)) return result;

        foreach (var file in Directory.GetFiles(pluginPath, "*.dll"))
        {
            var asm = Assembly.LoadFrom(file);
            var types = asm.GetTypes().Where(t => t.GetCustomAttribute<RetrieverAttribute>() != null);
            foreach (var t in types)
                if (Activator.CreateInstance(t) is IRetriever r) result.Add(r);
        }
        return result;
    }
}
