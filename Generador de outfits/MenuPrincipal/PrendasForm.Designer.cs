namespace Prendas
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
            btnreturn2 = new Button();
            label1 = new Label();
            lblnombre = new Label();
            lbltipo = new Label();
            lblcolor = new Label();
            lbltalla = new Label();
            cmbTipo = new ComboBox();
            cmbTalla = new ComboBox();
            txtnombre = new TextBox();
            txtColor = new TextBox();
            picturebofoto = new PictureBox();
            btncargarfoto = new Button();
            btnagregar = new Button();
            btneditar = new Button();
            btneliminar = new Button();
            btnbuscar = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            txtBuscar = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picturebofoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCyan;
            panel1.Controls.Add(btnreturn2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(799, 50);
            panel1.TabIndex = 0;
            // 
            // btnreturn2
            // 
            btnreturn2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnreturn2.ForeColor = Color.SteelBlue;
            btnreturn2.Location = new Point(695, 6);
            btnreturn2.Name = "btnreturn2";
            btnreturn2.Size = new Size(75, 36);
            btnreturn2.TabIndex = 2;
            btnreturn2.Text = "Return";
            btnreturn2.UseVisualStyleBackColor = true;
            btnreturn2.Click += btnreturn2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sephora & Hayden", 21.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(12, 8);
            label1.Name = "label1";
            label1.Size = new Size(191, 34);
            label1.TabIndex = 1;
            label1.Text = "Agregar Prenda";
            // 
            // lblnombre
            // 
            lblnombre.AutoSize = true;
            lblnombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblnombre.ForeColor = Color.SteelBlue;
            lblnombre.Location = new Point(12, 84);
            lblnombre.Name = "lblnombre";
            lblnombre.Size = new Size(53, 15);
            lblnombre.TabIndex = 1;
            lblnombre.Text = "Nombre";
            // 
            // lbltipo
            // 
            lbltipo.AutoSize = true;
            lbltipo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltipo.ForeColor = Color.SteelBlue;
            lbltipo.Location = new Point(12, 128);
            lbltipo.Name = "lbltipo";
            lbltipo.Size = new Size(31, 15);
            lbltipo.TabIndex = 2;
            lbltipo.Text = "Tipo";
            lbltipo.Click += lbltipo_Click;
            // 
            // lblcolor
            // 
            lblcolor.AutoSize = true;
            lblcolor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblcolor.ForeColor = Color.SteelBlue;
            lblcolor.Location = new Point(12, 179);
            lblcolor.Name = "lblcolor";
            lblcolor.Size = new Size(36, 15);
            lblcolor.TabIndex = 3;
            lblcolor.Text = "Color";
            // 
            // lbltalla
            // 
            lbltalla.AutoSize = true;
            lbltalla.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltalla.ForeColor = Color.SteelBlue;
            lbltalla.Location = new Point(12, 230);
            lbltalla.Name = "lbltalla";
            lbltalla.Size = new Size(31, 15);
            lbltalla.TabIndex = 4;
            lbltalla.Text = "Talla";
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(12, 146);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 23);
            cmbTipo.TabIndex = 5;
            cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // cmbTalla
            // 
            cmbTalla.FormattingEnabled = true;
            cmbTalla.Location = new Point(12, 248);
            cmbTalla.Name = "cmbTalla";
            cmbTalla.Size = new Size(121, 23);
            cmbTalla.TabIndex = 6;
            cmbTalla.SelectedIndexChanged += Talla_SelectedIndexChanged;
            // 
            // txtnombre
            // 
            txtnombre.ForeColor = SystemColors.ActiveCaptionText;
            txtnombre.Location = new Point(12, 102);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(100, 23);
            txtnombre.TabIndex = 7;
            txtnombre.TextChanged += txtnombre_TextChanged;
            // 
            // txtColor
            // 
            txtColor.Location = new Point(12, 197);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(100, 23);
            txtColor.TabIndex = 8;
            // 
            // picturebofoto
            // 
            picturebofoto.BorderStyle = BorderStyle.FixedSingle;
            picturebofoto.Location = new Point(221, 77);
            picturebofoto.Name = "picturebofoto";
            picturebofoto.Size = new Size(182, 168);
            picturebofoto.SizeMode = PictureBoxSizeMode.Zoom;
            picturebofoto.TabIndex = 9;
            picturebofoto.TabStop = false;
            // 
            // btncargarfoto
            // 
            btncargarfoto.BackColor = Color.LightCyan;
            btncargarfoto.Font = new Font("Script MT Bold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btncargarfoto.ForeColor = Color.SteelBlue;
            btncargarfoto.Location = new Point(221, 251);
            btncargarfoto.Name = "btncargarfoto";
            btncargarfoto.Size = new Size(192, 45);
            btncargarfoto.TabIndex = 10;
            btncargarfoto.Text = "Cargar Foto";
            btncargarfoto.UseVisualStyleBackColor = false;
            btncargarfoto.Click += btncargarfoto_Click;
            // 
            // btnagregar
            // 
            btnagregar.BackColor = Color.LightGoldenrodYellow;
            btnagregar.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnagregar.ForeColor = Color.SteelBlue;
            btnagregar.Location = new Point(519, 197);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(75, 41);
            btnagregar.TabIndex = 11;
            btnagregar.Text = "Agregar";
            btnagregar.UseVisualStyleBackColor = false;
            btnagregar.Click += btnagregar_Click;
            // 
            // btneditar
            // 
            btneditar.BackColor = Color.LightYellow;
            btneditar.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btneditar.ForeColor = Color.SteelBlue;
            btneditar.Location = new Point(600, 197);
            btneditar.Name = "btneditar";
            btneditar.Size = new Size(75, 41);
            btneditar.TabIndex = 12;
            btneditar.Text = "Editar";
            btneditar.UseVisualStyleBackColor = false;
            btneditar.Click += btneditar_Click;
            // 
            // btneliminar
            // 
            btneliminar.BackColor = Color.LightYellow;
            btneliminar.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btneliminar.ForeColor = Color.SteelBlue;
            btneliminar.Location = new Point(681, 197);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(75, 41);
            btneliminar.TabIndex = 13;
            btneliminar.Text = "Eliminar";
            btneliminar.UseVisualStyleBackColor = false;
            btneliminar.Click += btneliminar_Click;
            // 
            // btnbuscar
            // 
            btnbuscar.BackColor = Color.Transparent;
            btnbuscar.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnbuscar.ForeColor = Color.SteelBlue;
            btnbuscar.Location = new Point(600, 128);
            btnbuscar.Name = "btnbuscar";
            btnbuscar.Size = new Size(75, 41);
            btnbuscar.TabIndex = 14;
            btnbuscar.Text = "Buscar";
            btnbuscar.UseVisualStyleBackColor = false;
            btnbuscar.Click += btnbuscar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.LightYellow;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dataGridView1.GridColor = Color.LightBlue;
            dataGridView1.Location = new Point(12, 317);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(441, 150);
            dataGridView1.TabIndex = 15;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Nombre";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Tipo";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Color";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Talla";
            Column4.Name = "Column4";
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.PowderBlue;
            txtBuscar.Location = new Point(484, 84);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(298, 23);
            txtBuscar.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightYellow;
            ClientSize = new Size(798, 511);
            Controls.Add(txtBuscar);
            Controls.Add(dataGridView1);
            Controls.Add(btnbuscar);
            Controls.Add(btneliminar);
            Controls.Add(btneditar);
            Controls.Add(btnagregar);
            Controls.Add(btncargarfoto);
            Controls.Add(picturebofoto);
            Controls.Add(txtColor);
            Controls.Add(txtnombre);
            Controls.Add(cmbTalla);
            Controls.Add(cmbTipo);
            Controls.Add(lbltalla);
            Controls.Add(lblcolor);
            Controls.Add(lbltipo);
            Controls.Add(lblnombre);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picturebofoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Componentes visuales del formulario. Son private: esto aplica
        // encapsulación y evita que otras clases los modifiquen directamente.
        private Panel panel1;
        private Label label1;
        private Label lblnombre;
        private Label lbltipo;
        private Label lblcolor;
        private Label lbltalla;
        private ComboBox cmbTipo;
        private ComboBox cmbTalla;
        private TextBox txtnombre;
        private TextBox txtColor;
        private PictureBox picturebofoto;
        private Button btncargarfoto;
        private Button btnagregar;
        private Button btneditar;
        private Button btneliminar;
        private Button btnbuscar;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private TextBox txtBuscar;
        private Button btnreturn2;
    }
}
