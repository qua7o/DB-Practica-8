using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Практика_8.ModelEF;

namespace Практика_8
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            // закрываем начальную форму и заканчиваем работу программы
            this.Close();
        }
        static public Form prevFORM = null;

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            string login = LoginTx.Text.Trim();
            string password = PswTx.Text.Trim();
            // Проверка на введенные данные
            if (string.IsNullOrEmpty(LoginTx.Text) || string.IsNullOrEmpty(PswTx.Text))
            {
                MessageBox.Show("Нужно задать логин и пароль!");
                return;
            }

            // Ищем пользователя в базе данных
            Users usr = Program.db.Users.Find(LoginTx.Text);
            if ((usr != null) && (usr.password == PswTx.Text))
            {
                Program.USER = usr;
                if (usr.roleID == 1)
                {
                    DirectorForm formDir = new DirectorForm();
                    DirectorForm.prevFORM = this;
                    formDir.Show();
                    this.Hide();
                }
                else if (usr.roleID == 2)
                {
                    ManagerForm formMan = new ManagerForm();
                    ManagerForm.prevFORM = this;
                    formMan.Show();
                    this.Hide();
                }
                else if (usr.roleID == 3)
                {
                    AdminForm formAdm = new AdminForm();
                    AdminForm.prevFORM = this;
                    formAdm.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Пользователя с таким логином и паролем нет!");
                return;
            }
        }
    }
}
