using System.Text.Json;
using System.Text.Json.Serialization;

namespace NeuroTrie
{
    public static class TrieSerializer
    {
        private static readonly JsonSerializerOptions options = new()
        {
            WriteIndented = false,
            IncludeFields = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
        };

        public static void Save(Trie trie, string filePath)
        {
            var json = JsonSerializer.Serialize(trie, options);
            File.WriteAllText(filePath, json);
        }

        public static Trie Load(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл не найден", filePath);

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Trie>(json, options)
                   ?? throw new InvalidOperationException("Ошибка при загрузке trie");
        }
    }
}
