using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoShop1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //проверка входа
        private void PerformLogin(bool asGuest)
        {
            if (asGuest)
            {
                MessageBox.Show("Вы вошли как Гость", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                Form2 form2 = new Form2("", "Гость", "", "Guest", this);
                form2.Show();
                return;
            }

            string Login = textBox1.Text.Trim();
            string Password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(Login) || string.IsNullOrEmpty(Password)) 
            {
                MessageBox.Show("Для входа заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var UsersAdapter = new DemoShop1.ObuvShop1DataSetTableAdapters.UsersTableAdapter())
                {
                    var UsersTable = UsersAdapter.GetDataByLoginAndPassword(Login, Password);

                    if(UsersTable.Count > 0)
                    {
                        var UserRow = UsersTable[0];

                        string Role = UserRow.Role ?? "";
                        string Name = UserRow.Name ?? "";
                        string Surname = UserRow.Surname ?? "";
                        string Lastname = UserRow.Lastname ?? "";

                        MessageBox.Show($"Вы вошли с ролью - {Role}", "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Hide();
                        Form2 form2 = new Form2(Surname, Name, Lastname, Role, this);
                        form2.Show();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox1.Clear();
                        textBox2.Clear();
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"ошибка при обращении к базе данных: \n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PerformLogin(asGuest: false);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PerformLogin(asGuest: true);
        }
    }
}
