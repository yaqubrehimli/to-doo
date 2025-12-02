namespace ToDo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string title = textBox1.Text.Trim();
            string desc = textBox2.Text.Trim();

            if (title == "" || desc == "")
            {
                MessageBox.Show("Zəhmət olmasa, bütün sahələri doldurun.");
                return;
            }
            string date = dateTimePicker1.Value.ToString("dd MM yyyy");
            dataGridView1.Rows.Add(title, date, desc);
            textBox1.Clear();
            textBox2.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["done"].Index)
            {
                    MessageBox.Show("Tapşırıq tamamlandı!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.Rows.RemoveAt(e.RowIndex);                
            }
        }
    }
}
