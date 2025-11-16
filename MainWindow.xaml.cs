using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System;
using System.Text;
using System.Windows;
using static System.Net.Mime.MediaTypeNames;

namespace Rfihs
{
    public partial class MainWindow : Window
    {
        private SimpleEnigma enigma;

        public MainWindow()
        {
            InitializeComponent();
            enigma = new SimpleEnigma();
        }

        //кнопка кодировки
        private void code_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //сброс позиций ротеров перед шифрованием
                enigma.Reset();
                
                string inputText = TextForCoding.Text;

                //использование энигмы
                string result = enigma.Process(inputText);

                //переворот текста (доп.шифрование)
                char[] chars = new char[result.Length];
                for (int i = 0; i < result.Length; i++)
                {
                    chars[i] = result[result.Length - 1 - i];
                }
                result =  string.Join("", chars);
                CodeText.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        //кнопка раскодировка
        private void encode_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //сброс позиций ротеров перед шифрованием
                enigma.Reset();

                //обратный переворот текста
                string inputText = TextForEncode.Text;
                char[] chars = new char[inputText.Length];
                for (int i = 0; i < inputText.Length; i++)
                {
                    chars[i] = inputText[inputText.Length - 1 - i];
                }
                inputText = string.Join("", chars);

                //использование энигмы для вывода текста
                string result = enigma.Process(inputText);
                EncodeText.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void TextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            //для изменения текста
        }
    }

    public class SimpleEnigma
    {
        private string rotor1 = "EKMFLGDQVZNTOWYHXUSPAIBRCJ";
        private string rotor2 = "AJDKSIRUXBLHWTMCQGZNPYFVOE";
        private string rotor3 = "BDFHJLCPRTXVZNYEIWGAKMUSQO";
        private string reflector = "YRUHQSLDPXNGOKMIEBFZCWVJAT";

        private int pos1, pos2, pos3;

        public SimpleEnigma()
        {
            Reset();
        }

        public void Reset()
        {
            pos1 = 0;
            pos2 = 0;
            pos3 = 0;
        }

        public string Process(string text)
        {
            StringBuilder result = new StringBuilder();

            foreach (char c in text.ToUpper())
            {
                if (char.IsLetter(c))
                {
                    Rotate(); //  вращаем перед обработкой
                    char processed = ProcessChar(c);
                    result.Append(processed);
                }
                else
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        private char ProcessChar(char c)
        {
            int index = c - 'A'; //символ в индекс

            //прямой путь
            // учет позиции, получение символа замены из ротора, преобр в индекс
            index = rotor1[(index + pos1) % 26] - 'A'; 
            index = rotor2[(index + pos2) % 26] - 'A';
            index = rotor3[(index + pos3) % 26] - 'A';

            //рефлектор .отр символ в другой
            index = reflector[index] - 'A';

            //обратный путь
            //индекс обр в символ, позиция его в роторе, минус смещение
            //прибав 26 чтобы не было отр чисел
            //диапазон алф
            index = (rotor3.IndexOf((char)('A' + index)) - pos3 + 26) % 26;
            index = (rotor2.IndexOf((char)('A' + index)) - pos2 + 26) % 26;
            index = (rotor1.IndexOf((char)('A' + index)) - pos1 + 26) % 26;

            return (char)('A' + index);
        }

        private void Rotate()
        {
            pos1 = (pos1 + 1) % 26; // перв ротор вращ кажд раз
            if (pos1 == 0) //при его полн обороте
            {
                pos2 = (pos2 + 1) % 26; // враш второй
                if (pos2 == 0)
                {
                    pos3 = (pos3 + 1) % 26;
                }
            }
        }
    }
}
