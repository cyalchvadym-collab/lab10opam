using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace lab10opam
{
    public partial class Form1 : Form
    {
        private int elementCounter = 0;
        private int buttonCount = 0;
        private int textBoxCount = 0;

        public Form1()
        {
            InitializeComponent();
            this.BackColor = Color.LightSteelBlue;
        }

        // КНОПКА 1: Додати елемент (черга: кнопка → поле → кнопка → поле...)
        private void button1_Click(object sender, EventArgs e)
        {
            elementCounter++;
            // Розрахунок позиції: 3 в ряд, відступ 10px
            int itemsPerRow = 3;
            int itemWidth = 130;
            int itemHeight = 45;
            int startY = 90;

            int row = (elementCounter - 1) / itemsPerRow;
            int col = (elementCounter - 1) % itemsPerRow;

            int x = 15 + col * (itemWidth + 10);
            int y = startY + row * (itemHeight + 15);

            if (elementCounter % 2 == 1) // НЕПАРНИЙ — КНОПКА
            {
                Button btn = new Button();
                btn.Name = "DynamicButton" + elementCounter;
                btn.Text = "Кнопка " + elementCounter;
                btn.Location = new Point(x, y);
                btn.Size = new Size(itemWidth, itemHeight);

                // Деталізація кнопки
                btn.BackColor = Color.LightGreen;
                btn.ForeColor = Color.DarkGreen;
                btn.Font = new Font("Arial", 10, FontStyle.Bold);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.Green;
                btn.FlatAppearance.BorderSize = 2;
                btn.Cursor = Cursors.Hand;

                this.Controls.Add(btn);
                buttonCount++;
            }
            else // ПАРНИЙ — ПОЛЕ ВВЕДЕННЯ
            {
                TextBox tb = new TextBox();
                tb.Name = "DynamicTextBox" + elementCounter;
                tb.Text = "Поле " + elementCounter;
                tb.Location = new Point(x, y);
                tb.Size = new Size(itemWidth, itemHeight); // Початкова висота 45

                // !!! ВАЖЛИВО: Multiline = true для можливості зміни висоти
                tb.Multiline = true;

                // Деталізація поля
                tb.BackColor = Color.LightYellow;
                tb.ForeColor = Color.DarkBlue;
                tb.Font = new Font("Consolas", 10, FontStyle.Regular);
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.TextAlign = HorizontalAlignment.Center;
                tb.Cursor = Cursors.IBeam;

                this.Controls.Add(tb);
                textBoxCount++;
            }

            UpdateTitle();
        }

        // КНОПКА 2: Збільшити ВСІ поля введення по вертикалі в 2 рази
        private void button2_Click(object sender, EventArgs e)
        {
            // Знаходимо ВСІ TextBox на формі (крім статичних, якщо такі є)
            var allTextBoxes = this.Controls.OfType<TextBox>()
                .Where(tb => tb.Name.StartsWith("Dynamic")) // Тільки динамічно створені
                .ToList();

            int count = allTextBoxes.Count;

            if (count == 0)
            {
                MessageBox.Show(
                    "Полів введення не знайдено!\n\n" +
                    "Натисніть кнопку 1 парну кількість разів, щоб створити поля введення.",
                    "Немає полів для збільшення",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Збільшуємо КОЖНЕ поле введення
            foreach (TextBox tb in allTextBoxes)
            {
                int oldHeight = tb.Height;
                int newHeight = oldHeight * 2;

                tb.Size = new Size(tb.Width, newHeight);

                // Візуальна індикація зміни
                tb.BackColor = Color.LightCoral;
                tb.ForeColor = Color.DarkRed;
                tb.Font = new Font(tb.Font, FontStyle.Bold);
            }

            MessageBox.Show(
                $"Збільшено полів введення: {count}\n" +
                $"Кожне поле збільшено з {allTextBoxes[0].Height / 2}px до {allTextBoxes[0].Height}px\n\n" +
                "ВСІ поля введення (TextBox) успішно збільшено по вертикалі в 2 рази!",
                "Операція виконана",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            UpdateTitle();
        }

        private void UpdateTitle()
        {
            this.Text = $"Варіант 13 | Кнопок: {buttonCount} | Полів: {textBoxCount} | Всього: {elementCounter}";
        }
    }
}