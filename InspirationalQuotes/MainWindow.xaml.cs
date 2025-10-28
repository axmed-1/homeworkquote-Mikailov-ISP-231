using System;
using System.Collections.Generic;
using System.Windows;

namespace InspirationalQuotes
{
    public partial class MainWindow : Window
    {
        private void GenerateQuoteButton_Click(object sender, RoutedEventArgs e)
        {
            if (quotes.Count == 0)
            {
                QuoteTextBlock.Text = "Цитаты закончились. Брутальность на перезарядке.";
                return;
            }
            int randomIndex = random.Next(quotes.Count);
            string selectedQuote = quotes[randomIndex];
            QuoteTextBlock.Text = selectedQuote;
        }
        private List<string> quotes;
        private Random random;

        public MainWindow()
        {
            InitializeComponent();
            random = new Random();
            quotes = new List<string>
            {
                "Работа не волк. Никто не волк. Только волк — волк.",
                "Настоящий мужчина, как ковер тети Зины — с каждым годом лысеет.",
                "Кто рано встает — тому весь день спать хочется.",
                "Жи-ши» пиши от души.",
                "однажды мне стало лень обходить гору, так что я прошел её насквозь, теперь это называют туннелем",
                "пары - не удары, можно и пропустить.",
                "если жизнь - это вызов, то я перезвоню.",
                "Никогда не сдавайся. Или сдавайся. Это твоя проблема."
            };
        }
    }
}