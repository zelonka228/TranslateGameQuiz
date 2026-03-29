using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System;

namespace TranslateGameQuiz
{
    public partial class MainWindow : Window
    {
        Random rnd = new Random();

        string[] wordsEn;
        string[] wordsUa;

        int currentIndex;
        bool isEnglishWord;

        public MainWindow()
        {
            InitializeComponent();

            wordsEn = File.ReadAllLines("EnglishWords.txt");
            wordsUa = File.ReadAllLines("UkrainianWords.txt");

            NextWord();
        }

        void NextWord()
        {
            currentIndex = rnd.Next(wordsEn.Length);
            isEnglishWord = rnd.Next(2) == 0;

            if (isEnglishWord)
                WordLabel.Text = wordsEn[currentIndex];
            else
                WordLabel.Text = wordsUa[currentIndex];

            ResultLabel.Text = "";
            AnswerBox.Text = "";
        }

        void CheckAnswer()
        {
            string user = AnswerBox.Text.ToLower();

            string correct;

            if (isEnglishWord)
                correct = wordsUa[currentIndex];
            else
                correct = wordsEn[currentIndex];

            if (user == correct.ToLower())
            {
                ResultLabel.Text = "Верно";
            }
            else
            {
                ResultLabel.Text = $"Неправильно, правильное слово было: {correct}";
            }
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            CheckAnswer();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            NextWord();
        }
    }
}