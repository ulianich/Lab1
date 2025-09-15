namespace Library
{
    /// <summary>
    /// Класс, реализующий логику проверки слов и генерации условий
    /// </summary>
    public class criterion
    {
        private Random rnd = new Random(); // Генератор случайных чисел

        public List<string> AllWords; // Все слова словаря
        public List<string> CurrWords; // Текущий набор слов (определенной длины)
        bool switchLength = false; // Флаг для переключения длины слов
        public int Length = 3; // Текущая длина слов
        public int CurrHints = 1; // Количество необходимых букв
        public List<int> TargetPos { get; private set; } = new List<int>(); // Позиции букв-подсказок
        public List<Char> TargetLetter { get; private set; } = new List<Char>(); // Буквы-подсказки
        public char[] Letters = { 'а', 'б', 'в', 'г', 'д', 'е', 'ё', 'ж', 'з', 'и', 'й', 'к', 'л', 'м', 'н', 'о', 'п', 'р', 'с', 'т', 'у', 'ф', 'х', 'ц', 'ч', 'ш', 'щ', 'ъ', 'ы', 'ь', 'э', 'ю', 'я' }; // Допустимые буквы

        /// <summary>
        /// Конструктор критерия проверки
        /// </summary>
        /// <param name="input">Список всех слов словаря</param>
        public criterion(List<string> input)
        {
            AllWords = input;
            // Начинаем с 3-буквенных слов
            CurrWords = input.Where(word => word.Length == 3).ToList();
            // Генерируем первое условие (позиция и буква)
            do
            {
                TargetPos.Add(rnd.Next(0, Length));
                TargetLetter.Add(CurrWords[rnd.Next(CurrWords.Count)][TargetPos[0]]);
            } while (!Letters.Contains(TargetLetter[0])); // Проверяем, что буква допустима
        }

        /// <summary>
        /// Проверка соответствия слова критериям
        /// </summary>
        /// <param name="Word">Проверяемое слово</param>
        /// <returns>true если слово подходит, false если нет</returns>
        public bool CheckCrtiteria(string Word)
        {
            // Проверка длины слова
            if (Word.Length != Length)
                return false;
            // Проверка соответствия букв в позициях подсказок
            for (int i = 0; i < TargetPos.Count; i++)
                if (Word[TargetPos[i]] != TargetLetter[i])
                    return false;
            // Проверка наличия слова в текущем наборе
            if (!CurrWords.Contains(Word))
                return false;
            return true;
        }

        /// <summary>
        /// Генерация нового условия
        /// </summary>
        public void Next()
        {
            // Переключение длины слова (чередуем увеличение и сохранение длины)
            if (switchLength)
            {
                Length++;
                CurrWords = AllWords.Where(word => word.Length == Length).ToList();
            }

            // Расчет количества букв-условий
            CurrHints = Length / 3;

            // Добавление новых позиций подсказок при необходимости
            if (CurrHints > TargetPos.Count)
            {
                TargetPos.Add(0);
                TargetLetter.Add('а');
            }

            bool PosRepeat = false;
            // Выбор случайного слова из текущего набора
            string TargetWord = CurrWords[rnd.Next(CurrWords.Count)];

            // Генерация подсказок
            for (int i = 0; i < CurrHints; i++)
            {
                do
                {
                    do
                    {
                        // Выбор случайной позиции, которая еще не использовалась
                        TargetPos[i] = rnd.Next(0, Length);
                        for (int j = 0; j < i; j++)
                            if (TargetPos[i] == TargetPos[j])
                                PosRepeat = true;
                            else
                                PosRepeat = false;
                    } while (PosRepeat); // Пока позиция повторяется
                } while (!Letters.Contains(TargetLetter[i])); // Пока буква недопустима

                // Установка буквы подсказки из выбранного слова
                TargetLetter[i] = TargetWord[TargetPos[i]];
            }

            // Переключение флага для следующего раза
            switchLength = !switchLength;
        }
    }

    /// <summary>
    /// Класс для работы со словарем слов
    /// </summary>
    public class DictionaryGame
    {
        public List<string> FullDictionary = new List<string>(); // Полный словарь
        public criterion Criterion; // Критерий проверки слов

        public string DictionaryPath { get; } = "..\\..\\..\\..\\Dictionary.txt"; // Путь к файлу словаря

        /// <summary>
        /// Конструктор игры
        /// </summary>
        public DictionaryGame()
        {
            // Загрузка словаря из файла
            using (StreamReader sr = new StreamReader(DictionaryPath))
            {
                while (!sr.EndOfStream)
                {
                    FullDictionary.Add(sr.ReadLine());
                }
            }
            // Оставляем только слова длиной от 3 букв
            FullDictionary = FullDictionary.Where(word => word.Length >= 3).ToList();
            // Создаем критерий проверки
            Criterion = new criterion(FullDictionary);
        }

        /// <summary>
        /// Сохранение словаря в файл
        /// </summary>
        public void Save()
        {
            using (StreamWriter sw = new StreamWriter(DictionaryPath, false))
            {
                string Dictionary = "";
                for (int i = 0; i < FullDictionary.Count; i++)
                {
                    sw.WriteLine(FullDictionary[i]);
                }
            }
        }
    }
}