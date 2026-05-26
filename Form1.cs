using System;
using System.Linq;
using System.Windows.Forms;

namespace Palindrome
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                lblResult.Text = "Оберіть рядок зі списку!";
                return;
            }

            string original = listBox1.SelectedItem.ToString();

            // Крок 1: залишаємо тільки букви, переводимо в нижній регістр
            string cleaned = new string(original
                .Where(ch => char.IsLetter(ch))
                .Select(ch => char.ToLower(ch))
                .ToArray());

            // Крок 2: перевертаємо
            string reversed = new string(cleaned.Reverse().ToArray());

            // Крок 3: порівнюємо і виводимо результат
            string verdict = (cleaned == reversed)
                ? ">>> ЦЕ ПАЛІНДРОМ <<<"
                : ">>> НЕ є паліндромом <<<";

            lblResult.Text = $"Рядок: \"{original}\"\r\n" +
                             $"Очищений: {cleaned}\r\n" +
                             $"Перевернутий: {reversed}\r\n" +
                             verdict;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";
            listBox1.SelectedIndex = -1;
        }
    }
}
