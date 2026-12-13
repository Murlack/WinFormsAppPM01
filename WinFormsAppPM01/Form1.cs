using MembershipLibrary;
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
            int length = textBox1.Text.Length;
            int number = Convert.ToInt32(maskedTextBox1.Text);

            if (length < 5 || number <= 0 || (!radioButton2.Checked && !radioButton1.Checked))
            {
                MessageBox.Show($"Данные неполные {textBox1.Text}; {maskedTextBox1.Text}; {radioButton1.Checked}; {radioButton2.Checked};");

                return false;
            }

            return true;
        }

        private void ShowData()
        {
            dataGridView1.Rows.Clear();

            foreach (var item in listVip)
            {
                dataGridView1.Rows.Add(item.id, item.ClientName, item.BasePrice, item.StartDate, item.EndDate, true, item.HasPersonalTrainer,item.FinalPrice);
            }
            foreach (var item in listStandart)
            {
                dataGridView1.Rows.Add(item.id, item.ClientName, item.BasePrice, item.StartDate,item.EndDate, false, false, item.FinalPrice);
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
                        BasePrice: Convert.ToInt32(maskedTextBox1.Text),
                        EndDate: dateTimePicker2.Value
                        ));
                }
                else if (radioButton1.Checked)
                {
                    listVip.Add(new VipMembership(
                        ClientName: textBox1.Text,
                        StartDate: dateTimePicker1.Value,
                        BasePrice: Convert.ToInt32(maskedTextBox1.Text),
                        hasPersonalTrainer: checkBox1.Checked,
                        UserVip: radioButton1.Checked,
                        EndDate: dateTimePicker2.Value
                        ));
                }

                ShowData();
            }
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
