using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Практика_8
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }
        // статическое открытое поле для предыдущей формы
        static public Form prevFORM = null;

        // обработчик события Load - загрузка формы AdminForm
        private void AdminForm_Load(object sender, EventArgs e)
        {
            HelloLbl.Text = "Добрый день, " + Program.USER.FIO + " !";
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            // текущую форму закрываем
            this.Close();
            // показываем скрытую аформу MainForm
            if (prevFORM != null) prevFORM.Show();
        }
    }
}
