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
 
        private void button1_Click(object sender, EventArgs e)
        {
            elementCounter++;
           
            int itemsPerRow = 3;
            int itemWidth = 130;
            int itemHeight = 45;
            int startY = 90;

            int row = (elementCounter - 1) / itemsPerRow;
            int col = (elementCounter - 1) % itemsPerRow;

            int x = 15 + col * (itemWidth + 10);
            int y = startY + row * (itemHeight + 15);

            if (elementCounter % 2 == 1)
            {
                Button btn = new Button();
                btn.Name = "DynamicButton" + elementCounter;
                btn.Text = "Кнопка " + elementCounter;
                btn.Location = new Point(x, y);
                btn.Size = new Size(itemWidth, itemHeight);

               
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
            else 
            {
                TextBox tb = new TextBox();
                tb.Name = "DynamicTextBox" + elementCounter;
                tb.Text = "Поле " + elementCounter;
                tb.Location = new Point(x, y);
                tb.Size = new Size(itemWidth, itemHeight); // Початкова висота 45

                
                tb.Multiline = true;

                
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

        
        private void button2_Click(object sender, EventArgs e)
        {
            
            var allTextBoxes = this.Controls.OfType<TextBox>()
                .Where(tb => tb.Name.StartsWith("Dynamic")) 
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

            
            foreach (TextBox tb in allTextBoxes)
            {
                int oldHeight = tb.Height;
                int newHeight = oldHeight * 2;

                tb.Size = new Size(tb.Width, newHeight);

                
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
