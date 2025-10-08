namespace NeuroTrie
{
    [Serializable]
    public class Trie
    {
        private readonly TrieNode _root;

        public Trie()
        {
            _root = new();
        }

        public void Insert(string word)
        {
            var node = _root;
            
            foreach (var symbol in word)
            {
                if (!node.Children.ContainsKey(symbol))
                {
                    node.Children[symbol] = new TrieNode();
                }

                node = node.Children[symbol];
            }

            node.IsWord = true;
        }

        public bool Contains(string word)
        {
            var node = _root;

            foreach(var symbol in word)
            {
                if (!node.Children.TryGetValue(symbol, out node))
                    return false;

                node = node.Children[symbol];
            }

            return node.IsWord;
        }

        public List<string> GetByPrefix(string prefix)
        {
            var result = new List<string>();
            var node = _root;

            foreach( var symbol in prefix)
            {
                if(!node.Children.TryGetValue(symbol, out node))
                    return result;
            }

            Collect(node, prefix, result);

            return result;
        }

        private void Collect(TrieNode node, string prefix, List<string> results)
        {
            if (node.IsWord)
                results.Add(prefix);

            foreach (var kvp in node.Children)
                Collect(kvp.Value, prefix + kvp.Key, results);
        }
    }
}
