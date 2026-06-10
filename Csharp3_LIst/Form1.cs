using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Csharp3_LIst
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Допоміжний клас для Завдання 3
        public class MatchResult
        {
            public string PlayerCallsign { get; set; }
            public int Points { get; set; }

            public MatchResult(string callsign, int points)
            {
                PlayerCallsign = callsign;
                Points = points;
            }
        }

        // Сюди програма заходить, коли ти натискаєш кнопку
        private void button1_Click(object sender, EventArgs e)
        {
            // Очищаємо екран перед виведенням
            richTextBox1.Clear();

            Print("ЗАВДАННЯ 1");

            List<string> filaments = new List<string> { "ABS", "PETG", "Nylon" };
            filaments.Remove("ABS"); // Видаляємо ABS

            Print("Залишилися наступні види пластику:");
            foreach (string f in filaments)
            {
                Print($"- {f}");
            }
            Print();

            Print(" ЗАВДАННЯ 2");

            List<int> pingStats = new List<int> { 45, 120, 30, 80, 55 };

            Print("Статистика пінгу до сервера:");
            Print($"Мінімальний: {pingStats.Min()} мс");
            Print($"Максимальний: {pingStats.Max()} мс");
            Print($"Середній: {pingStats.Average()} мс");
            Print();

            Print("ЗАВДАННЯ 3");

            List<MatchResult> matchResults = new List<MatchResult>
            {
                new MatchResult("Ghost", 12),
                new MatchResult("Viper", 5),
                new MatchResult("Nomad", 20),
                new MatchResult("Shadow", 15)
            };

            // Знаходимо найгіршого гравця
            MatchResult worstPlayer = matchResults.OrderBy(p => p.Points).First();

            // Видаляємо його
            matchResults.Remove(worstPlayer);
            Print($"Гравця {worstPlayer.PlayerCallsign} ({worstPlayer.Points} очок) вилучено з рейтингу.");

            // Сортуємо тих, хто залишився, за спаданням очок
            var topPlayers = matchResults.OrderByDescending(p => p.Points).ToList();

            Print("Фінальний ТОП-3 гравців:");
            for (int i = 0; i < topPlayers.Count; i++)
            {
                Print($"{i + 1}. {topPlayers[i].PlayerCallsign} — {topPlayers[i].Points} очок");
            }
        }

        // Зручна функція, щоб легко додавати текст у RichTextBox
        private void Print(string text = "")
        {
            richTextBox1.AppendText(text + Environment.NewLine);
        }
    }
}
