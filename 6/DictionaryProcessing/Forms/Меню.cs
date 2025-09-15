using Library; 

namespace Forms
{
    public partial class Меню : Form  // Главное меню
    {
        DictionaryGame game;  // Экземпляр класса для работы со словарем

        public Меню()  // Конструктор формы
        {
            InitializeComponent(); 
        }

        // Обработчик нажатия кнопки "Выход"
        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();  // Закрытие приложения
        }

        // Обработчик нажатия кнопки "Работа со словарем"
        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();  // Скрываем текущую форму (меню)

            // Создаем и показываем форму для работы со словарем
            РаботаСоСловарём работаСоСловарём = new РаботаСоСловарём();
            работаСоСловарём.ShowDialog();  // Показываем как модальное окно

            this.Show();  // После закрытия окна работы со словарем снова показываем меню
        }

        // Обработчик нажатия кнопки "Начать игру"
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();  

           
            Игра игра = new Игра(comboBox1.SelectedIndex);
            игра.ShowDialog(); 

            this.Show();  
        }

        // Обработчик изменения выбранного элемента в выпадающем списке сложности
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Активируем кнопку "Начать игру" только после выбора сложности
            button1.Enabled = true;
        }
    }
}