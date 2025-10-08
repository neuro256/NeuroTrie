using System.Text.Json.Serialization;

namespace NeuroTrie
{
    [Serializable]
    public class TrieNode
    {
        [JsonPropertyName("w")]
        public bool IsWord;

        [JsonPropertyName("c")]
        public Dictionary<char, TrieNode> Children = new();
    }
}
