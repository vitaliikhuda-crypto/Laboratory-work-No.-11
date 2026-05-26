namespace Palindrome
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Text = "Завдання 16 — Паліндром";

            // lblListTitle
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Location = new System.Drawing.Point(12, 45);
            this.lblListTitle.Text = "Оберіть рядок зі списку:";

            // listBox1
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Items.AddRange(new object[] {
                "А роза упала на лапу Азора",
                "Мадам",
                "Я несу гусеня",
                "Привіт світ",
                "Аргентина манить негра",
                "Звичайний текст"
            });
            this.listBox1.Location = new System.Drawing.Point(15, 65);
            this.listBox1.Size = new System.Drawing.Size(360, 134);
            this.listBox1.Name = "listBox1";
            this.listBox1.TabIndex = 0;

            // btnCheck
            this.btnCheck.Location = new System.Drawing.Point(15, 210);
            this.btnCheck.Size = new System.Drawing.Size(170, 35);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Text = "Перевірити";
            this.btnCheck.TabIndex = 1;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(200, 210);
            this.btnClear.Size = new System.Drawing.Size(170, 35);
            this.btnClear.Name = "btnClear";
            this.btnClear.Text = "Очистити";
            this.btnClear.TabIndex = 2;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // lblResult
            this.lblResult.AutoSize = false;
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Location = new System.Drawing.Point(15, 260);
            this.lblResult.Size = new System.Drawing.Size(360, 100);
            this.lblResult.Name = "lblResult";
            this.lblResult.Text = "";

            // Form1
            this.ClientSize = new System.Drawing.Size(394, 380);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblListTitle);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblResult);
            this.Name = "Form1";
            this.Text = "Варіант 16 — Паліндром";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblListTitle;
    }
}
