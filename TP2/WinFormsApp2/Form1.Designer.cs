namespace WinFormsApp2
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
            groupBox1 = new GroupBox();
            groupBox5 = new GroupBox();
            _total_a_pagar = new TextBox();
            label7 = new Label();
            _iva = new TextBox();
            label6 = new Label();
            _sutotal = new TextBox();
            label5 = new Label();
            button2 = new Button();
            button1 = new Button();
            groupBox4 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            trio = new CheckBox();
            familiar = new CheckBox();
            duo = new CheckBox();
            infantil = new CheckBox();
            groupBox2 = new GroupBox();
            cantidadElTrio = new TextBox();
            cantidadPaqueteFamiliar = new TextBox();
            cantidadPaqueteDuo = new TextBox();
            cantidadPaqueteInfantil = new TextBox();
            groupBox1.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox5);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(groupBox4);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(371, 332);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seleccionar los combos";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(_total_a_pagar);
            groupBox5.Controls.Add(label7);
            groupBox5.Controls.Add(_iva);
            groupBox5.Controls.Add(label6);
            groupBox5.Controls.Add(_sutotal);
            groupBox5.Controls.Add(label5);
            groupBox5.Location = new Point(152, 199);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(200, 117);
            groupBox5.TabIndex = 6;
            groupBox5.TabStop = false;
            // 
            // _total_a_pagar
            // 
            _total_a_pagar.Enabled = false;
            _total_a_pagar.Location = new Point(96, 75);
            _total_a_pagar.Name = "_total_a_pagar";
            _total_a_pagar.Size = new Size(70, 23);
            _total_a_pagar.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 78);
            label7.Name = "label7";
            label7.Size = new Size(74, 15);
            label7.TabIndex = 11;
            label7.Text = "Total a pagar";
            // 
            // _iva
            // 
            _iva.Enabled = false;
            _iva.Location = new Point(96, 46);
            _iva.Name = "_iva";
            _iva.Size = new Size(70, 23);
            _iva.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(59, 54);
            label6.Name = "label6";
            label6.Size = new Size(24, 15);
            label6.TabIndex = 9;
            label6.Text = "IVA";
            label6.Click += label6_Click;
            // 
            // _sutotal
            // 
            _sutotal.Enabled = false;
            _sutotal.Location = new Point(96, 17);
            _sutotal.Name = "_sutotal";
            _sutotal.Size = new Size(70, 23);
            _sutotal.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 24);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 5;
            label5.Text = "Subtotal";
            // 
            // button2
            // 
            button2.Location = new Point(17, 233);
            button2.Name = "button2";
            button2.Size = new Size(130, 23);
            button2.TabIndex = 5;
            button2.Text = "Nueva Compra";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(17, 205);
            button1.Name = "button1";
            button1.Size = new Size(130, 23);
            button1.TabIndex = 4;
            button1.Text = "Aceptar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(label2);
            groupBox4.Controls.Add(label1);
            groupBox4.Location = new Point(287, 38);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(62, 160);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Precio";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 126);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 4;
            label4.Text = "$95.50";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 96);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 3;
            label3.Text = "$105";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 65);
            label2.Name = "label2";
            label2.Size = new Size(25, 15);
            label2.TabIndex = 2;
            label2.Text = "$90";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 39);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 1;
            label1.Text = "$85.50";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(trio);
            groupBox3.Controls.Add(familiar);
            groupBox3.Controls.Add(duo);
            groupBox3.Controls.Add(infantil);
            groupBox3.Location = new Point(121, 38);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(160, 160);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Enter += groupBox3_Enter;
            // 
            // trio
            // 
            trio.AutoSize = true;
            trio.Location = new Point(12, 121);
            trio.Name = "trio";
            trio.Size = new Size(102, 19);
            trio.TabIndex = 3;
            trio.Text = "Paquete El trio";
            trio.UseVisualStyleBackColor = true;
            trio.CheckedChanged += trio_CheckedChanged;
            // 
            // familiar
            // 
            familiar.AutoSize = true;
            familiar.Location = new Point(12, 92);
            familiar.Name = "familiar";
            familiar.Size = new Size(114, 19);
            familiar.TabIndex = 2;
            familiar.Text = "Paquete Familiar";
            familiar.UseVisualStyleBackColor = true;
            familiar.CheckedChanged += familiar_CheckedChanged;
            // 
            // duo
            // 
            duo.AutoSize = true;
            duo.Location = new Point(12, 64);
            duo.Name = "duo";
            duo.Size = new Size(94, 19);
            duo.TabIndex = 1;
            duo.Text = "Paquete Duo";
            duo.UseVisualStyleBackColor = true;
            duo.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // infantil
            // 
            infantil.AutoSize = true;
            infantil.Location = new Point(12, 38);
            infantil.Name = "infantil";
            infantil.Size = new Size(109, 19);
            infantil.TabIndex = 0;
            infantil.Text = "Paquete infantil";
            infantil.UseVisualStyleBackColor = true;
            infantil.CheckedChanged += infantil_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cantidadElTrio);
            groupBox2.Controls.Add(cantidadPaqueteFamiliar);
            groupBox2.Controls.Add(cantidadPaqueteDuo);
            groupBox2.Controls.Add(cantidadPaqueteInfantil);
            groupBox2.Location = new Point(17, 38);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(98, 160);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Cantidad";
            // 
            // cantidadElTrio
            // 
            cantidadElTrio.Enabled = false;
            cantidadElTrio.Location = new Point(14, 119);
            cantidadElTrio.Name = "cantidadElTrio";
            cantidadElTrio.Size = new Size(70, 23);
            cantidadElTrio.TabIndex = 3;
            // 
            // cantidadPaqueteFamiliar
            // 
            cantidadPaqueteFamiliar.Enabled = false;
            cantidadPaqueteFamiliar.Location = new Point(14, 90);
            cantidadPaqueteFamiliar.Name = "cantidadPaqueteFamiliar";
            cantidadPaqueteFamiliar.Size = new Size(70, 23);
            cantidadPaqueteFamiliar.TabIndex = 2;
            // 
            // cantidadPaqueteDuo
            // 
            cantidadPaqueteDuo.Enabled = false;
            cantidadPaqueteDuo.Location = new Point(14, 61);
            cantidadPaqueteDuo.Name = "cantidadPaqueteDuo";
            cantidadPaqueteDuo.Size = new Size(70, 23);
            cantidadPaqueteDuo.TabIndex = 1;
            // 
            // cantidadPaqueteInfantil
            // 
            cantidadPaqueteInfantil.Enabled = false;
            cantidadPaqueteInfantil.Location = new Point(14, 32);
            cantidadPaqueteInfantil.Name = "cantidadPaqueteInfantil";
            cantidadPaqueteInfantil.Size = new Size(70, 23);
            cantidadPaqueteInfantil.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(394, 353);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox4;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private CheckBox trio;
        private CheckBox familiar;
        private CheckBox duo;
        private CheckBox infantil;
        private TextBox cantidadElTrio;
        private TextBox cantidadPaqueteFamiliar;
        private TextBox cantidadPaqueteDuo;
        private TextBox cantidadPaqueteInfantil;
        private GroupBox groupBox5;
        private TextBox _sutotal;
        private Label label5;
        private Button button2;
        private Button button1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox _total_a_pagar;
        private Label label7;
        private TextBox _iva;
        private Label label6;
    }
}
