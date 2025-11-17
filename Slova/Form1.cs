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
        private List<string> words = new List<string> { "cat", "dog", "bird", "tree", "sky" }; 
        private string currentWord; 
        private int correct = 0; 
        private int incorrect = 0; 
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
            wordLabel.Text = currentWord;  
            inputTextBox.Clear(); 
            
        }


        private void inputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
            {
                if (inputTextBox.Text == currentWord) 
                {
                    correct++; 
                }
                else
                {
                    incorrect++;  
                }
                correctLabel.Text = "Правильно: " + correct;
                incorrectLabel.Text = "Неправильно: " + incorrect; 
                NewWord();  
                e.Handled = true;
            }
        }

    }
}
