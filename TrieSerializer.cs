using System.Runtime.Serialization.Formatters.Binary;

#pragma warning disable SYSLIB0011

namespace NeuroTrie
{
    public static class TrieSerializer
    {
        public static void Save(Trie trie, string filePath)
        {
            using var fs = new FileStream(filePath, FileMode.Create);
            var bf = new BinaryFormatter();
            bf.Serialize(fs, trie);
        }

        public static Trie Load(string filePath)
        {
            using var fs = new FileStream(filePath, FileMode.Open);
            var bf = new BinaryFormatter();
            return (Trie)bf.Deserialize(fs);
        }
    }
}
