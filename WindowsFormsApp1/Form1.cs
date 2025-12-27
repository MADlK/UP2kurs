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

            if (shifrtxt.Text == "" || bilettxt.Text == "")
            {
                MessageBox.Show("шифр книги или номер билета не заполнен");
                return;
            }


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
                    string q = "Delete From Выдача where Шифр_книги = @Шифркниги  AND Номер_билета = @НомерБилета";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@Шифркниги", selectedSH);
                        cmd.Parameters.AddWithValue("@НомерБилета", selectedB);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                Load();
                MessageBox.Show("Запись удалена");
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.");
            }
        }

        private void autorbtn_Click(object sender, EventArgs e)
        {
            if (autortxt.Text == "")
            {
                MessageBox.Show("поле пустое");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connection))
            {
                string q = @"
                SELECT 
                к.Автор,
                к.Название,
                v.Дата_выдачи,
                v.Дата_сдачи,
                v.Дата_сдачи_факт,
                v.Шифр_книги,
                v.Номер_билета
                 FROM выдача v
                 JOIN книги к ON v.Шифр_книги = к.Шифр_книги
                  WHERE к.Автор LIKE @Автор";

                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@Автор", "%" + autortxt.Text + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);
                    table.DataSource = dt;
                }
            }
        }

        private void fiobtn_Click(object sender, EventArgs e)
        {
            if (fiotxt.Text == "")
            {
                MessageBox.Show("поле пустое");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connection))
            {
                string query = @"
            SELECT 
                ч.Фио,
                к.Автор,
                к.Название,
                v.Дата_выдачи,
                v.Дата_сдачи,
                v.Дата_сдачи_факт,
                v.Шифр_книги,
                v.Номер_билета
            FROM выдача v
            JOIN читатели ч ON v.Номер_билета = ч.Номер_билета
            JOIN книги к ON v.Шифр_книги = к.Шифр_книги
            WHERE ч.Фио LIKE @Фио";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Фио", "%" + fiotxt.Text + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);
                    table.DataSource = dt;
                }
            }
        }


        private void LoadTable(string q)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(q, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                table.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadTable("Selec * FROM Читатели");
            vidachapanel.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadTable("Selec * FROM Выдача");
            vidachapanel.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadTable("Selec * FROM Книги");
            vidachapanel.Visible = false;
        }

        private void addbookbtn_Click(object sender, EventArgs e)
        {

            if (SHtxt.Text == "" || Authortxt.Text == "" || BNametxt.Text == "" || (int)cost.Value == null || (int)countnum.Value == null || descrtxt.Text == "" || (int)vidano.Value == null)
            {
                MessageBox.Show("одно из полей не заполнено");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connection))
            {
                string q = @"
                INSERT INTO книги
                (Шифр_книги, Автор, Название, Год_издания, Цена, Количество, Аннотация, Выдано)
                VALUES
                (@Шифр, @Автор, @Название, @Год, @Цена, @Количество, @Аннотация, @Выдано)";

                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@Шифр", SHtxt.Text);
                    cmd.Parameters.AddWithValue("@Автор", Authortxt.Text);
                    cmd.Parameters.AddWithValue("@Название", BNametxt.Text);
                    cmd.Parameters.AddWithValue("@Год", godizdaniya.Value);
                    cmd.Parameters.AddWithValue("@Цена", (int)cost.Value);
                    cmd.Parameters.AddWithValue("@Количество", (int)countnum.Value);
                    cmd.Parameters.AddWithValue("@Аннотация", descrtxt.Text);
                    cmd.Parameters.AddWithValue("@Выдано", (int)vidano.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Книга успешно добавлена!");
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (NBilettxt.Text == "" || fiotext.Text == "" || adress.Text == "" || (int)telnum.Value == null)
            {
                MessageBox.Show("одно из полей не заполнено");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connection))
            {
                string q = @"
            INSERT INTO читатели
            (Номер_билета, Фио, Адрес, Телефон)
            VALUES
            (@Билет, @Фио, @Адрес, @Телефон)";

                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@Билет", NBilettxt.Text);
                    cmd.Parameters.AddWithValue("@Фио", fiotext.Text);
                    cmd.Parameters.AddWithValue("@Адрес", adress.Text);
                    cmd.Parameters.AddWithValue("@Телефон", (int)telnum.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Читатель успешно добавлен!");
                }
            }
        }
    }
}
