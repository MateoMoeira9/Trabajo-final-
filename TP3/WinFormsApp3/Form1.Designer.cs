namespace WinFormsApp3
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
            phpB = new CheckBox();
            mysqlB = new CheckBox();
            oracleB = new CheckBox();
            sqlserverB = new CheckBox();
            vsnB = new CheckBox();
            tranctB = new CheckBox();
            plsqlB = new CheckBox();
            AccesB = new CheckBox();
            groupBox2 = new GroupBox();
            rbSabado = new RadioButton();
            radioButton1 = new RadioButton();
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            _total = new TextBox();
            button3 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(phpB);
            groupBox1.Controls.Add(mysqlB);
            groupBox1.Controls.Add(oracleB);
            groupBox1.Controls.Add(sqlserverB);
            groupBox1.Controls.Add(vsnB);
            groupBox1.Controls.Add(tranctB);
            groupBox1.Controls.Add(plsqlB);
            groupBox1.Controls.Add(AccesB);
            groupBox1.Location = new Point(12, 17);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(345, 164);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Selecciona los cursos que decea asistir";
            // 
            // phpB
            // 
            phpB.AutoSize = true;
            phpB.Location = new Point(186, 106);
            phpB.Name = "phpB";
            phpB.Size = new Size(47, 19);
            phpB.TabIndex = 7;
            phpB.Text = "php";
            phpB.UseVisualStyleBackColor = true;
            // 
            // mysqlB
            // 
            mysqlB.AutoSize = true;
            mysqlB.Location = new Point(185, 81);
            mysqlB.Name = "mysqlB";
            mysqlB.Size = new Size(59, 19);
            mysqlB.TabIndex = 6;
            mysqlB.Text = "MySql";
            mysqlB.UseVisualStyleBackColor = true;
            // 
            // oracleB
            // 
            oracleB.AutoSize = true;
            oracleB.Location = new Point(185, 56);
            oracleB.Name = "oracleB";
            oracleB.Size = new Size(60, 19);
            oracleB.TabIndex = 5;
            oracleB.Text = "Oracle";
            oracleB.UseVisualStyleBackColor = true;
            // 
            // sqlserverB
            // 
            sqlserverB.AutoSize = true;
            sqlserverB.Location = new Point(185, 31);
            sqlserverB.Name = "sqlserverB";
            sqlserverB.Size = new Size(75, 19);
            sqlserverB.TabIndex = 4;
            sqlserverB.Text = "sql server";
            sqlserverB.UseVisualStyleBackColor = true;
            sqlserverB.CheckedChanged += checkBox5_CheckedChanged;
            // 
            // vsnB
            // 
            vsnB.AutoSize = true;
            vsnB.Location = new Point(17, 106);
            vsnB.Name = "vsnB";
            vsnB.Size = new Size(119, 19);
            vsnB.TabIndex = 3;
            vsnB.Text = "Visual Studio .Net";
            vsnB.UseVisualStyleBackColor = true;
            // 
            // tranctB
            // 
            tranctB.AutoSize = true;
            tranctB.Location = new Point(17, 81);
            tranctB.Name = "tranctB";
            tranctB.Size = new Size(87, 19);
            tranctB.TabIndex = 2;
            tranctB.Text = "Transact sql";
            tranctB.UseVisualStyleBackColor = true;
            // 
            // plsqlB
            // 
            plsqlB.AutoSize = true;
            plsqlB.Location = new Point(17, 56);
            plsqlB.Name = "plsqlB";
            plsqlB.Size = new Size(65, 19);
            plsqlB.TabIndex = 1;
            plsqlB.Text = "PL/SQL";
            plsqlB.UseVisualStyleBackColor = true;
            // 
            // AccesB
            // 
            AccesB.AutoSize = true;
            AccesB.Location = new Point(17, 31);
            AccesB.Name = "AccesB";
            AccesB.Size = new Size(62, 19);
            AccesB.TabIndex = 0;
            AccesB.Text = "Access";
            AccesB.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbSabado);
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Location = new Point(12, 187);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(345, 79);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Frecuencia";
            // 
            // rbSabado
            // 
            rbSabado.AutoSize = true;
            rbSabado.Location = new Point(175, 38);
            rbSabado.Name = "rbSabado";
            rbSabado.Size = new Size(64, 19);
            rbSabado.TabIndex = 1;
            rbSabado.TabStop = true;
            rbSabado.Text = "Sabado";
            rbSabado.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(72, 38);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(97, 19);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "Entre Semana";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(14, 274);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(15, 303);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Borrar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(148, 277);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 4;
            label1.Text = "Total";
            // 
            // _total
            // 
            _total.Enabled = false;
            _total.Location = new Point(186, 274);
            _total.Name = "_total";
            _total.Size = new Size(171, 23);
            _total.TabIndex = 5;
            // 
            // button3
            // 
            button3.Location = new Point(282, 303);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 6;
            button3.Text = "Salir";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 333);
            Controls.Add(button3);
            Controls.Add(_total);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "a";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private CheckBox vsnB;
        private CheckBox tranctB;
        private CheckBox plsqlB;
        private CheckBox AccesB;
        private CheckBox sqlserverB;
        private CheckBox phpB;
        private CheckBox mysqlB;
        private CheckBox oracleB;
        private GroupBox groupBox2;
        private RadioButton rbSabado;
        private RadioButton radioButton1;
        private Button button1;
        private Button button2;
        private Label label1;
        private TextBox _total;
        private Button button3;
    }
}
