namespace NeuroTrie
{
    public static class TrieBuilder
    {
        public static Trie Build(IEnumerable<string> words)
        {
            var trie = new Trie();

            foreach (var word in words)
            {
                string w = word.Trim().ToLower();
                if (!string.IsNullOrEmpty(w))
                    trie.Insert(w);
            }

            return trie;
        }
    }
}
