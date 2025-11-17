using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Slova
{
    public partial class Form1 : Form
    {
        private List<string> words = new List<string> { "cat", "dog", "bird", "tree", "sky" }; // Слова для игры
        private string currentWord; // Текущее слово
        private int correct = 0; // Правильные ответы
        private int incorrect = 0; // Неправильные ответы
        public Form1()
        {
            InitializeComponent();
            NewWord();
        }

        private void NewWord()
        {
            Random rand = new Random();
            int i = rand.Next(words.Count);
            currentWord = words[i];
            wordLabel.Text = currentWord;  // Слово на экране
            inputTextBox.Clear(); // Очистка поля ввода
            inputTextBox.Focus(); // Фокус на поле ввода
        }


        private void inputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // Если Enter
            {
                if (inputTextBox.Text == currentWord) // Проверка правильности
                {
                    correct++; // Увеличение счетчика
                }
                else
                {
                    incorrect++;  // Увеличение счетчика
                }
                correctLabel.Text = "Правильно: " + correct; // Обновление label
                incorrectLabel.Text = "Неправильно: " + incorrect; // Обновление label
                NewWord();  // Новое слово
                e.Handled = true;
            }
        }

    }
}
