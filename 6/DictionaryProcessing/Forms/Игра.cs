using Library;
using System.Text;

namespace Forms
{
    public partial class Игра : Form
    {
        // Таймер обратного отсчета (начальное значение - 60 секунд)
        int TimerCount = 60;
        // Количество набранных очков
        int points = 0;
        // Уровень сложности (0 - легко, 1 - средне, 2 - сложно)
        int hardness;
        // Экземпляр игры (логика словаря)
        DictionaryGame game;
        // Путь к файлу с лучшими результатами
        string BestPath = "..\\..\\..\\BestResults.txt";
        // Массив для хранения лучших результатов (по одному для каждого уровня сложности)
        int[] Best = new int[3];

        // Конструктор формы, принимает уровень сложности
        public Игра(int Hardness)
        {
            game = new DictionaryGame();
            hardness = Hardness;
            // Уменьшаем время в зависимости от сложности (на 15 сек за каждый уровень)
            TimerCount -= Hardness * 15;
            InitializeComponent();
            label2.Text = $"Оставшееся время: {TimerCount}";

            // Загрузка лучших результатов из файла или создание нового файла
            if (File.Exists(BestPath))
                using (StreamReader sr = new StreamReader(BestPath))
                {
                    for (int i = 0; i < Best.Length; i++)
                        Best[i] = int.Parse(sr.ReadLine());
                }
            else
                using (StreamWriter sw = new StreamWriter(BestPath))
                {
                    for (int i = 0; i < Best.Length; i++)
                    {
                        sw.WriteLine(0);
                        Best[i] = 0;
                    }
                }

            // Установка текста сложности в зависимости от выбранного уровня
            switch (Hardness)
            {
                case 0:
                    label4.Text = $"Сложность: Легко";
                    break;
                case 1:
                    label4.Text = $"Сложность: Средне";
                    break;
                case 2:
                    label4.Text = $"Сложность: Высокая";
                    break;
            }
            // Отображение лучшего результата для текущего уровня сложности
            label5.Text = $"Лучший результат: {Best[hardness]}";
        }

        // Обработка нажатия Enter для ускорения ответа
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && button2.Enabled == true)
            {
                button2_Click(button2, EventArgs.Empty);
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Обработчик тика таймера (вызывается каждую секунду)
        private void SecondPassed(object sender, EventArgs e)
        {
            if (TimerCount == 0) // Время вышло
            {
                button1.Enabled = false;
                button2.Enabled = false;
                textBox1.Text = "Игра завершена!";

                // Проверяем, побил ли игрок рекорд
                if (points > Best[hardness])
                {
                    Best[hardness] = points;
                    // Сохраняем новые рекорды в файл
                    using (StreamWriter sw = new StreamWriter(BestPath))
                    {
                        for (int i = 0; i < Best.Length; i++)
                        {
                            sw.WriteLine(Best[i]);
                        }
                    }
                }
                timer1.Enabled = false;
            }
            else // Время еще есть
            {
                TimerCount--;
                label2.Text = $"Оставшееся время: {TimerCount}";
            }
        }

        // Обработчик нажатия кнопки "Следующее условие"
        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            button2.Enabled = true;
            game.Criterion.Next();

            // Формирование условия
            StringBuilder Hint = new StringBuilder("_");
            for (int i = 1; i < game.Criterion.Length; i++)
                Hint.Append(" _");
            for (int i = 0; i < game.Criterion.CurrHints; i++)
            {
                Hint[(game.Criterion.TargetPos[i] * 2)] = game.Criterion.TargetLetter[i];
            }

            label3.Text = Hint.ToString();
            label1.Text = $"Количество букв: {game.Criterion.Length}";
        }

        // Обработчик нажатия кнопки "Подтвердить"
        private void button2_Click(object sender, EventArgs e)
        {
            // Проверка введенного слова (приводим к нижнему регистру и обрезаем пробелы)
            if (game.Criterion.CheckCrtiteria(textBox1.Text.Trim().ToLower()))
            {
                points++;
                label7.Text = "Верно!";
                textBox1.Text = string.Empty;
            }
            else
            {
                label7.Text = "Неверно";
            }
            label6.Text = $"Баллы: {points}";
        }

        // Обработчик нажатия кнопки "Вернуться в меню"
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //Фильтрация вводимых символов
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || char.IsDigit(e.KeyChar)) //запрет на пробелы и цифры
            {
                e.Handled = true;
            }
        }
    }
}