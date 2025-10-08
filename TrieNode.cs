namespace NeuroTrie
{
    [Serializable]
    public class TrieNode
    {
        public bool IsWord;
        public Dictionary<char, TrieNode> Children = new();
    }
}
