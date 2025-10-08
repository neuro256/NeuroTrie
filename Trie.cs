namespace NeuroTrie
{
    [Serializable]
    public class Trie
    {
        public TrieNode Root { get; set; } = new TrieNode();

        public void Insert(string word)
        {
            var node = Root;
            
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
            var node = Root;

            try
            {
                foreach (var symbol in word)
                {
                    if (!node.Children.TryGetValue(symbol, out var next))
                        return false;

                    node = next;
                }
            }
            catch (KeyNotFoundException exception)
            {
                Console.WriteLine(exception.Message);
                return false;
            }

            return node != null && node.IsWord;
        }

        public List<string> GetByPrefix(string prefix)
        {
            var result = new List<string>();
            var node = Root;

            foreach (var symbol in prefix)
            {
                if (!node.Children.TryGetValue(symbol, out var next))
                    return result;

                node = next;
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
