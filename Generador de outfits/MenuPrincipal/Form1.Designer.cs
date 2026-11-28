namespace menu_principal
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            btnPrendas = new Button();
            btnCrearOutfit = new Button();
            button1 = new Button();
            btnSalir = new Button();
            groupBox1 = new GroupBox();
            lblOutfitHoy = new Label();
            btnOutfitHoy = new Button();
            lblLookDay = new Label();
            groupBox2 = new GroupBox();
            lblnuoutfit = new Label();
            ñbñnuprendas = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCyan;
            panel1.Controls.Add(label4);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(799, 51);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Brush Script MT", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 9);
            label4.Name = "label4";
            label4.Size = new Size(177, 29);
            label4.TabIndex = 11;
            label4.Text = "Generador de Outfits";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 74);
            label1.Name = "label1";
            label1.Size = new Size(223, 26);
            label1.TabIndex = 1;
            label1.Text = "Tu armario, tu mood";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 100);
            label2.Name = "label2";
            label2.Size = new Size(253, 15);
            label2.TabIndex = 2;
            label2.Text = "elige una combinacion y sal a conquistar el dia";
            // 
            // btnPrendas
            // 
            btnPrendas.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrendas.ForeColor = Color.SteelBlue;
            btnPrendas.Location = new Point(485, 72);
            btnPrendas.Name = "btnPrendas";
            btnPrendas.Size = new Size(75, 28);
            btnPrendas.TabIndex = 4;
            btnPrendas.Text = "Prendas";
            btnPrendas.UseVisualStyleBackColor = true;
            // 
            // btnCrearOutfit
            // 
            btnCrearOutfit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCrearOutfit.ForeColor = Color.SteelBlue;
            btnCrearOutfit.Location = new Point(566, 74);
            btnCrearOutfit.Name = "btnCrearOutfit";
            btnCrearOutfit.Size = new Size(102, 26);
            btnCrearOutfit.TabIndex = 5;
            btnCrearOutfit.Text = "Crear outfit";
            btnCrearOutfit.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.SteelBlue;
            button1.Location = new Point(674, 74);
            button1.Name = "button1";
            button1.Size = new Size(101, 26);
            button1.TabIndex = 6;
            button1.Text = "Mis outfits";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.SteelBlue;
            btnSalir.Location = new Point(687, 410);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(101, 28);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.WhiteSmoke;
            groupBox1.Controls.Add(lblOutfitHoy);
            groupBox1.Controls.Add(btnOutfitHoy);
            groupBox1.Controls.Add(lblLookDay);
            groupBox1.Location = new Point(12, 143);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(467, 95);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            // 
            // lblOutfitHoy
            // 
            lblOutfitHoy.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOutfitHoy.ForeColor = Color.Black;
            lblOutfitHoy.Location = new Point(14, 47);
            lblOutfitHoy.Name = "lblOutfitHoy";
            lblOutfitHoy.Size = new Size(239, 23);
            lblOutfitHoy.TabIndex = 1;
            lblOutfitHoy.Text = "Aún no tienes outfits guardados.";
            lblOutfitHoy.TextAlign = ContentAlignment.TopRight;
            // 
            // btnOutfitHoy
            // 
            btnOutfitHoy.BackColor = Color.LightYellow;
            btnOutfitHoy.Font = new Font("Franklin Gothic Heavy", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOutfitHoy.ForeColor = Color.SteelBlue;
            btnOutfitHoy.Location = new Point(303, 31);
            btnOutfitHoy.Name = "btnOutfitHoy";
            btnOutfitHoy.Size = new Size(147, 36);
            btnOutfitHoy.TabIndex = 9;
            btnOutfitHoy.Text = "VER OUYFIT DE HOY";
            btnOutfitHoy.UseVisualStyleBackColor = false;
            // 
            // lblLookDay
            // 
            lblLookDay.AutoSize = true;
            lblLookDay.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLookDay.ForeColor = Color.SteelBlue;
            lblLookDay.Location = new Point(6, 9);
            lblLookDay.Name = "lblLookDay";
            lblLookDay.Size = new Size(123, 17);
            lblLookDay.TabIndex = 8;
            lblLookDay.Text = "LOOK OF THE DAY";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.WhiteSmoke;
            groupBox2.Controls.Add(lblnuoutfit);
            groupBox2.Controls.Add(ñbñnuprendas);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(12, 253);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(467, 100);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            // 
            // lblnuoutfit
            // 
            lblnuoutfit.AutoSize = true;
            lblnuoutfit.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblnuoutfit.Location = new Point(129, 46);
            lblnuoutfit.Name = "lblnuoutfit";
            lblnuoutfit.Size = new Size(62, 20);
            lblnuoutfit.TabIndex = 2;
            lblnuoutfit.Text = "0 outfit";
            // 
            // ñbñnuprendas
            // 
            ñbñnuprendas.AutoSize = true;
            ñbñnuprendas.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ñbñnuprendas.Location = new Point(14, 46);
            ñbñnuprendas.Name = "ñbñnuprendas";
            ñbñnuprendas.Size = new Size(82, 20);
            ñbñnuprendas.TabIndex = 1;
            ñbñnuprendas.Text = "0 prendas ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(6, 9);
            label3.Name = "label3";
            label3.Size = new Size(90, 15);
            label3.TabIndex = 0;
            label3.Text = "TU COLECCION";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightYellow;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(button1);
            Controls.Add(btnCrearOutfit);
            Controls.Add(btnPrendas);
            Controls.Add(btnSalir);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Menu de outfit";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Button btnPrendas;
        private Button btnCrearOutfit;
        private Button button1;
        private Button btnSalir;
        private GroupBox groupBox1;
        private Label lblLookDay;
        private Button btnOutfitHoy;
        private GroupBox groupBox2;
        private Label label3;
        private Label lblOutfitHoy;
        private Label ñbñnuprendas;
        private Label lblnuoutfit;
        private Label label4;
    }
}
