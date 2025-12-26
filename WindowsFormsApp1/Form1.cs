using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {

       
        string connection = @"Data Source=PC325L-11\SQLEXPRESS;Initial Catalog=Shaipov;Integrated Security=True;";
        public Form1()
        {
            InitializeComponent();
            Load();
        }

        public void Load()
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                string q = "Select * From Выдача";
                SqlDataAdapter adapter = new SqlDataAdapter(q, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                table.DataSource = dt;
            }
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                string q = @"INSERT INTO выдача (Дата_выдачи, Дата_сдачи, Дата_сдачи_факт, Шифр_книги, Номер_билета) VALUES (@Датавыдачи, @Датасдачи, @Датасдачи_факт, @Шифркниги, @Номербилета)";
                using (SqlCommand cmd = new SqlCommand(q,conn))
                {
                    cmd.Parameters.AddWithValue("@Датавыдачи",vidacha.Value);
                    cmd.Parameters.AddWithValue("@Датасдачи", sdacha.Value);
                    cmd.Parameters.AddWithValue("@Датасдачи_факт", sdacha_fact.Value);
                    cmd.Parameters.AddWithValue("@Шифркниги", shifrtxt.Text);
                    cmd.Parameters.AddWithValue("@Номербилета", Convert.ToInt32(bilettxt.Text));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

            }

            Load();
            MessageBox.Show("Запись добавлена");
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (table.SelectedRows.Count > 0)
            {
                string selectedSH = table.SelectedRows[0].Cells["Шифр_книги"].Value.ToString();
                string selectedB = table.SelectedRows[0].Cells["Номер_билета"].Value.ToString();

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    string q = "Delete From Выдача where [Шифр книги] = @Шифркниги";
                }
            }
        }
    }
}
