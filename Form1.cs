using System;
using System.Windows.Forms;

namespace _6
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int Column) && int.TryParse(textBox2.Text, out int Row) && Column > 0 && Row > 0)
            {
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();
                dataGridView1.RowHeadersVisible = false;
                dataGridView1.ColumnCount = Column;
                dataGridView1.ColumnCount = Row;

                for (int i = 0; i < Row; i++)
                {
                    object[] rowData = new object[Column];
                    for (int j = 0; j < Column; j++)
                        rowData[j] = rnd.Next(-100, 101);

                    dataGridView1.Rows.Add(rowData);
                }

                checkBox3.Enabled = (Column == 6 && Row == 6);
            }
            else
            {
                MessageBox.Show("Введите корректные положительные числа для строк и столбцов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0 || dataGridView1.Columns.Count == 0)
            {
                MessageBox.Show("Сначала создайте матрицу!");
                return;
            }

            int Column = dataGridView1.ColumnCount;
            int Row = dataGridView1.RowCount - 1;

            if (checkBox1.Checked)
            {
                int colvo = 0;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow) continue;
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        int val = Convert.ToInt32(dataGridView1.Rows[i].Cells[j].Value);
                        if (val % 5 == 0) colvo++;
                    }
                }
                textBox3.Text = colvo.ToString();
            }

            if (checkBox2.Checked)
            {
                if (Row != Column || Row == 0)
                {
                    MessageBox.Show("Матрица должна быть квадратной!", "Ошибка");
                    return;
                }

                int colvopol = 0;
                int sumchet = 0;

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        int val = Convert.ToInt32(dataGridView1.Rows[i].Cells[j].Value);
                        if (val % 2 == 0) sumchet += val;
                    }
                }

                for (int i = 0; i < Row; i++)
                {
                    int j = Row - 1 - i;
                        object valObj = dataGridView1.Rows[i].Cells[j].Value;
                        if (valObj != null && int.TryParse(valObj.ToString(), out int val))
                        {
                            if (val > 0) colvopol++;
                        }
                }

                int result = sumchet * colvopol;
                textBox4.Text = result.ToString();
            }

            if (checkBox3.Checked)
            {
                if (Column == 6 && Row == 6)
                {
                    int colvopol3 = 0;
                    int colvonechet = 0;

                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        int val = Convert.ToInt32(dataGridView1.Rows[0].Cells[j].Value);
                        if (val > 0 && val % 3 == 0) colvopol3++;
                    }

                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        if (dataGridView1.Rows[i].IsNewRow) continue;
                        int val = Convert.ToInt32(dataGridView1.Rows[i].Cells[1].Value);
                        if (val % 2 != 0) colvonechet++;
                    }

                    textBox5.Text = $"{colvopol3}; {colvonechet}";
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox1.Checked) textBox3.Clear();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox2.Checked) textBox4.Clear();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox3.Checked) textBox5.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}