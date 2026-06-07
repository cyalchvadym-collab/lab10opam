namespace lab10opam
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label labelInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.labelInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // labelInfo — інформаційна панель
            this.labelInfo.Location = new System.Drawing.Point(10, 55);
            this.labelInfo.Size = new System.Drawing.Size(430, 20);
            this.labelInfo.Text = "Натисніть кнопку 1 для додавання елементів (черга: кнопка → поле → кнопка → поле...)";
            this.labelInfo.BackColor = System.Drawing.Color.White;
            this.labelInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelInfo.Font = new System.Drawing.Font("Arial", 8, System.Drawing.FontStyle.Italic);
            this.labelInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // button1 — Додати елемент
            this.button1.Location = new System.Drawing.Point(10, 10);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 40);
            this.button1.Text = "1. Додати елемент";
            this.button1.BackColor = System.Drawing.Color.LightBlue;
            this.button1.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // button2 — Збільшити поля
            this.button2.Location = new System.Drawing.Point(220, 10);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(200, 40);
            this.button2.Text = "2. Збільшити поля ×2";
            this.button2.BackColor = System.Drawing.Color.LightSalmon;
            this.button2.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Click += new System.EventHandler(this.button2_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(450, 350);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Name = "Form1";
            this.Text = "Варіант 13 — Класи та об'єкти";
            this.ResumeLayout(false);
        }
    }
}