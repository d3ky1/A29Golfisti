namespace A29Golfisti
{
    partial class Oaplikaciji
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(42, 42);
            label1.Name = "label1";
            label1.Size = new Size(114, 30);
            label1.TabIndex = 0;
            label1.Text = "O aplikaciji";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(42, 132);
            label2.Name = "label2";
            label2.Size = new Size(677, 17);
            label2.TabIndex = 1;
            label2.Text = "Klikom na bilo kojeg igrača iz tabelice na desnoj strani se prikažu njegovi podaci sa leve strane u unosnim poljima.";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(42, 179);
            label3.Name = "label3";
            label3.Size = new Size(661, 37);
            label3.TabIndex = 2;
            label3.Text = "Klikom na dugme Priprema za unos brišu se podaci iz datih polja i postaju dostupni za unos novog igrača. Pojavljuje se i dugme Unesi i dugme Odustani.";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(45, 244);
            label4.Name = "label4";
            label4.Size = new Size(658, 55);
            label4.TabIndex = 3;
            label4.Text = "Klikom na dugme Unesi, u databazu se unosi novi igrač u databazu sa podacima iz unosnih polja. Klikom na dugme Odustani uneti podaci se brišu iz unosnih polja i upisivanje se poništava.";
            // 
            // label5
            // 
            label5.Location = new Point(45, 312);
            label5.Name = "label5";
            label5.Size = new Size(658, 43);
            label5.TabIndex = 4;
            label5.Text = "Klikom na dugme Analiza i dugme Prikaži, prikažu se grafički podaci o broju održanih partija u zadatom vremenskom intervalu za svaki teren.";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(45, 386);
            label6.Name = "label6";
            label6.Size = new Size(247, 17);
            label6.TabIndex = 5;
            label6.Text = "Klikom na dugme izlaz, aplikacija se gasi.";
            // 
            // button1
            // 
            button1.Location = new Point(609, 382);
            button1.Name = "button1";
            button1.Size = new Size(110, 46);
            button1.TabIndex = 6;
            button1.Text = "Nazad";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Oaplikaciji
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Oaplikaciji";
            Text = "Oaplikaciji";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button1;
    }
}