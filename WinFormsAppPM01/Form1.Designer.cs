namespace WinFormsAppPM01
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
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            dateTimePicker1 = new DateTimePicker();
            radioButton1 = new RadioButton();
            panel1 = new Panel();
            label4 = new Label();
            label3 = new Label();
            dateTimePicker2 = new DateTimePicker();
            maskedTextBox1 = new MaskedTextBox();
            radioButton2 = new RadioButton();
            checkBox1 = new CheckBox();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            UName = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            dt = new DataGridViewTextBoxColumn();
            EndTren = new DataGridViewTextBoxColumn();
            VipClient = new DataGridViewTextBoxColumn();
            Hastrener = new DataGridViewTextBoxColumn();
            finalprice = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 12);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 0;
            label1.Text = "ФИО";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(76, 12);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Иванов Иван ИВншвилли";
            textBox1.Size = new Size(250, 27);
            textBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 64);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 3;
            label2.Text = "Цена за месяц";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(133, 107);
            dateTimePicker1.MinDate = new DateTime(1989, 1, 1, 0, 0, 0, 0);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 4;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(16, 221);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(102, 24);
            radioButton1.TabIndex = 5;
            radioButton1.TabStop = true;
            radioButton1.Text = "VIP клиент";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(maskedTextBox1);
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(12, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(386, 388);
            panel1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 156);
            label4.Name = "label4";
            label4.Size = new Size(113, 20);
            label4.TabIndex = 13;
            label4.Text = "Конец занятий";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 112);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 12;
            label3.Text = "Старт занятий";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(132, 156);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 11;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(133, 61);
            maskedTextBox1.Mask = "0000000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(125, 27);
            maskedTextBox1.TabIndex = 10;
            maskedTextBox1.ValidatingType = typeof(int);
            maskedTextBox1.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(16, 251);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(93, 24);
            radioButton2.TabIndex = 9;
            radioButton2.TabStop = true;
            radioButton2.Text = "Стандарт";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(15, 281);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(190, 24);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "Персональный тренер";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(15, 346);
            button1.Name = "button1";
            button1.Size = new Size(210, 29);
            button1.TabIndex = 7;
            button1.Text = "Добавить клиента";
            button1.UseVisualStyleBackColor = true;
            button1.Click += ButtonAddUser_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, UName, Price, dt, EndTren, VipClient, Hastrener, finalprice });
            dataGridView1.Location = new Point(404, 27);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(874, 388);
            dataGridView1.TabIndex = 8;
            // 
            // ID
            // 
            ID.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ID.HeaderText = "ID пользователя";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // UName
            // 
            UName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            UName.HeaderText = "ФИО";
            UName.MinimumWidth = 6;
            UName.Name = "UName";
            // 
            // Price
            // 
            Price.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Price.HeaderText = "Цена";
            Price.MinimumWidth = 6;
            Price.Name = "Price";
            // 
            // dt
            // 
            dt.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dt.HeaderText = "Дата начала Занятий";
            dt.MinimumWidth = 6;
            dt.Name = "dt";
            // 
            // EndTren
            // 
            EndTren.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            EndTren.HeaderText = "Конец занятий";
            EndTren.MinimumWidth = 6;
            EndTren.Name = "EndTren";
            // 
            // VipClient
            // 
            VipClient.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            VipClient.HeaderText = "Vip";
            VipClient.MinimumWidth = 6;
            VipClient.Name = "VipClient";
            // 
            // Hastrener
            // 
            Hastrener.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Hastrener.HeaderText = "Есть тренер";
            Hastrener.MinimumWidth = 6;
            Hastrener.Name = "Hastrener";
            // 
            // finalprice
            // 
            finalprice.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            finalprice.HeaderText = "Итоговая цена";
            finalprice.MinimumWidth = 6;
            finalprice.Name = "finalprice";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1305, 450);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "+СвятаяКачалка+";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private RadioButton radioButton1;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Button button1;
        private CheckBox checkBox1;
        private RadioButton radioButton2;
        private MaskedTextBox maskedTextBox1;
        private Label label4;
        private Label label3;
        private DateTimePicker dateTimePicker2;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn UName;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn dt;
        private DataGridViewTextBoxColumn EndTren;
        private DataGridViewTextBoxColumn VipClient;
        private DataGridViewTextBoxColumn Hastrener;
        private DataGridViewTextBoxColumn finalprice;
    }
}
