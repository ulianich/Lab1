using Library;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class РаботаСоСловарём : Form
    {
        DictionaryGame game; // Экземпляр класса для работы со словарем

        // Конструктор формы
        public РаботаСоСловарём()
        {
            game = new DictionaryGame(); // Инициализация словаря
            InitializeComponent(); // Инициализация компонентов формы
        }

        // Обработчик завершения работы со словарем (кнопка "Готово")
        private void Complete(object sender, EventArgs e)
        {
            game.Save(); // Сохраняем изменения в словаре
            this.Close(); // Закрываем форму
        }

        // Обработчик поиска слов (кнопка "Поиск")
        private void Search(object sender, EventArgs e)
        {
            // Создаем список для результатов поиска
            List<string> list = new List<string>();

            // Ищем слова, содержащие введенный текст (без учета регистра и пробелов)
            list = game.FullDictionary.Where(str => str.Contains(textBox1.Text.ToLower().Trim())).ToList();

            // Очищаем поле вывода
            richTextBox1.Text = "";

            // Выводим найденные слова через перенос строки
            foreach (string str in list)
            {
                richTextBox1.Text += str + "\n";
            }
        }

        // Обработчик добавления слова (кнопка "Добавить")
        private void AddWord(object sender, EventArgs e)
        {
            // Приводим слово к нижнему регистру и убираем пробелы
            string word = textBox1.Text.ToLower().Trim();

            if (!game.FullDictionary.Contains(word))
            {
                // Добавляем слово в словарь
                game.FullDictionary.Add(word);
                richTextBox1.Text = $"Слово {word} добавлено в словарь";
            }
            else
            {
                richTextBox1.Text = $"Слово {word} уже есть в словаре";
            }
        }

        // Обработчик удаления слова (кнопка "Удалить")
        private void DeleteWord(object sender, EventArgs e)
        {
            string word = textBox1.Text.Trim(); // Удаляем пробелы, но сохраняем регистр

            if (game.FullDictionary.Contains(word))
            {
                // Удаляем слово из словаря
                game.FullDictionary.Remove(word);
                richTextBox1.Text = $"Слово {word} удалено из словаря";
            }
            else
            {
                richTextBox1.Text = $"Слово {word} не найдено в словаре";
            }
        }

        //фильтрация вводимых символов
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || char.IsDigit(e.KeyChar)) //запрет на пробелы и цифры
            {
                e.Handled = true;
            }
        }
    }
}