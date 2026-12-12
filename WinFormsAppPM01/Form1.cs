using Microsoft.VisualBasic.ApplicationServices;
using System;
using WinFormsAppPM01.Classes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace WinFormsAppPM01
{
    public partial class Form1 : Form
    {
        private static List<StandardMembership> listStandart;
        private static List<VipMembership> listVip;
        public Form1()
        {
            listStandart = new List<StandardMembership>();
            listVip = new List<VipMembership>();
            InitializeComponent();
        }
        private bool FieldCheck()
        {
            if (textBox1.Text.Length < 5 || Convert.ToInt32(maskedTextBox1.Text) <= 0 || dateTimePicker1.Value.Day != DateTime.Today.Day)
            {
                MessageBox.Show($"Данные не полные {textBox1.Text.Length} {Convert.ToInt32(maskedTextBox1.Text)} {dateTimePicker1.Value}");

                return false;
            }

            return true;
        }

        private void ShowData()
        {
            dataGridView1.Rows.Clear();

            foreach (var item in listVip)
            {
                dataGridView1.Rows.Add(item.id, item.ClientName, item.BasePrice, item.StartDate,true, item.HasPersonalTrainer);
            }
            foreach (var item in listStandart)
            {
                dataGridView1.Rows.Add(item.id, item.ClientName, item.BasePrice, item.StartDate, false, false);
            }
        }

        private void ButtonAddUser_Click(object sender, EventArgs e)
        {
            if (FieldCheck())
            {
                if (radioButton2.Checked)
                {
                    listStandart.Add(new StandardMembership(
                        ClientName: textBox1.Text,
                        StartDate: dateTimePicker1.Value,
                        BasePrice: Convert.ToInt32(maskedTextBox1.Text)
                        ));
                }
                else if (radioButton1.Checked)
                {
                    listVip.Add(new VipMembership(
                        ClientName: textBox1.Text,
                        StartDate: dateTimePicker1.Value,
                        BasePrice: Convert.ToInt32(maskedTextBox1.Text),
                        hasPersonalTrainer: checkBox1.Checked,
                        UserVip: radioButton1.Checked
                        ));
                }

                ShowData();
            }
        }
    }
}
