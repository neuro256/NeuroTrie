namespace NeuroTrie
{
    public class Program
    {
        private static Trie trie = new Trie();

        static void Main()
        {
            while(true)
            {
                Console.Clear();
                Console.WriteLine("==== МЕНЮ ====");
                Console.WriteLine("1. Загрузить словарь (.txt)");
                Console.WriteLine("2. Загрузить trie (.bin)");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        LoadDictionary();
                        MenuOperations();
                        break;
                    case "2":
                        LoadTrie();
                        MenuOperations();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }

        static void LoadDictionary()
        {
            Console.Write("Введите путь к txt-файлу: ");

            try
            {
                string? path = Console.ReadLine();

                if (path == null || !File.Exists(path))
                {
                    Console.WriteLine("Файл не найден.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("Загрузка словаря...");
                var words = File.ReadAllLines(path);
                trie = TrieBuilder.Build(words);
                Console.WriteLine($"Загружено {words.Length} слов.");
                Console.ReadKey();
            }
            catch (IOException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        static void LoadTrie()
        {
            try
            {
                Console.Write("Введите путь к бинарному файлу (.bin): ");
                string? path = Console.ReadLine();

                if (path == null || !File.Exists(path))
                {
                    Console.WriteLine("Файл не найден.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("Загрузка trie...");
                trie = TrieSerializer.Load(path);
                Console.WriteLine("Trie успешно загружен.");
                Console.ReadKey();
            }
            catch (IOException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        static void MenuOperations()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==== ОПЕРАЦИИ ====");
                Console.WriteLine("1. Проверить наличие слова");
                Console.WriteLine("2. Найти слова по префиксу");
                Console.WriteLine("3. Сохранить trie");
                Console.WriteLine("0. Назад");
                Console.Write("Выбор: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CheckWord();
                        break;
                    case "2":
                        SearchByPrefix();
                        break;
                    case "3":
                        SaveTrie();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }

        static void CheckWord()
        {
            Console.Write("Введите слово: ");
            string? word = Console.ReadLine()?.Trim().ToLower();

            if(!string.IsNullOrEmpty(word))
            {
                bool exists = trie.Contains(word);
                Console.WriteLine(exists ? "Слово найдено!" : "Слова нет в словаре.");
            }
            
            Console.ReadKey();
        }

        static void SearchByPrefix()
        {
            Console.Write("Введите префикс: ");
            string? prefix = Console.ReadLine()?.Trim().ToLower();

            if (!string.IsNullOrEmpty(prefix))
            {
                var results = trie.GetByPrefix(prefix);
                Console.WriteLine($"Найдено {results.Count} слов:");
                foreach (var w in results)
                    Console.WriteLine(w);
            }

            Console.ReadKey();
        }

        static void SaveTrie()
        {
            Console.Write("Введите путь для сохранения (.bin): ");
            string? path = Console.ReadLine();

            if (path != null)
            {
                TrieSerializer.Save(trie, path);
                Console.WriteLine("Trie сохранён успешно.");
            }
            
            Console.ReadKey();
        }
    }
}