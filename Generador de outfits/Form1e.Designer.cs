namespace Generador_de_outfits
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
            lbltitulo = new Label();
            label1 = new Label();
            pictureBox1masculino = new PictureBox();
            pictureBox2Femenino = new PictureBox();
            panel1 = new Panel();
            panel2 = new Panel();
            lblmasculino = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1masculino).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2Femenino).BeginInit();
            SuspendLayout();
            // 
            // lbltitulo
            // 
            lbltitulo.AutoSize = true;
            lbltitulo.BackColor = Color.LightCyan;
            lbltitulo.Font = new Font("Vladimir Script", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitulo.ForeColor = Color.Black;
            lbltitulo.Location = new Point(187, 25);
            lbltitulo.Name = "lbltitulo";
            lbltitulo.Size = new Size(472, 45);
            lbltitulo.TabIndex = 0;
            lbltitulo.Text = "¿Que tienes pensado ponerte Hoy?";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 46);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 1;
            label1.UseMnemonic = false;
            label1.Click += label1_Click;
            // 
            // pictureBox1masculino
            // 
            pictureBox1masculino.Image = Properties.Resources._63a020deeebb3658bf59baa17d5330ae;
            pictureBox1masculino.Location = new Point(80, 84);
            pictureBox1masculino.Name = "pictureBox1masculino";
            pictureBox1masculino.Size = new Size(146, 338);
            pictureBox1masculino.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1masculino.TabIndex = 2;
            pictureBox1masculino.TabStop = false;
            pictureBox1masculino.Click += pictureBox1masculino_Click;
            // 
            // pictureBox2Femenino
            // 
            pictureBox2Femenino.Image = Properties.Resources._340d14afece0998e3dceef384ea7f266;
            pictureBox2Femenino.Location = new Point(592, 84);
            pictureBox2Femenino.Name = "pictureBox2Femenino";
            pictureBox2Femenino.Size = new Size(129, 338);
            pictureBox2Femenino.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2Femenino.TabIndex = 3;
            pictureBox2Femenino.TabStop = false;
            pictureBox2Femenino.Click += pictureBox2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCyan;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(38, 450);
            panel1.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightCyan;
            panel2.Location = new Point(770, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(38, 450);
            panel2.TabIndex = 5;
            // 
            // lblmasculino
            // 
            lblmasculino.AutoSize = true;
            lblmasculino.BackColor = Color.Transparent;
            lblmasculino.Font = new Font("Vladimir Script", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblmasculino.ForeColor = Color.SteelBlue;
            lblmasculino.Location = new Point(207, 208);
            lblmasculino.Name = "lblmasculino";
            lblmasculino.Size = new Size(139, 39);
            lblmasculino.TabIndex = 6;
            lblmasculino.Text = "Masculino";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Vladimir Script", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(460, 208);
            label2.Name = "label2";
            label2.Size = new Size(126, 39);
            label2.TabIndex = 7;
            label2.Text = "Femenino";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LightCyan;
            label3.Font = new Font("Vladimir Script", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(377, 166);
            label3.Name = "label3";
            label3.Size = new Size(79, 39);
            label3.TabIndex = 8;
            label3.Text = "Elige";
            // 
            // button1
            // 
            button1.Font = new Font("Vladimir Script", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.SteelBlue;
            button1.Location = new Point(326, 296);
            button1.Name = "button1";
            button1.Size = new Size(162, 50);
            button1.TabIndex = 9;
            button1.Text = "Comenzar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightYellow;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblmasculino);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox2Femenino);
            Controls.Add(pictureBox1masculino);
            Controls.Add(label1);
            Controls.Add(lbltitulo);
            Name = "Form1";
            Text = "Generador de Outfits";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1masculino).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2Femenino).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltitulo;
        private Label label1;
        private PictureBox pictureBox1masculino;
        private PictureBox pictureBox2Femenino;
        private Panel panel1;
        private Panel panel2;
        private Label lblmasculino;
        private Label label2;
        private Label label3;
        private Button button1;
    }
}
