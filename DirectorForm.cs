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
    public partial class DirectorForm : Form
    {
        public DirectorForm()
        {
            InitializeComponent();
        }
        // статическое открытое поле для предыдущей формы
        static public Form prevFORM = null;

        // обработчик события Load - загрузка формы Директора
        private void DirectorForm_Load(object sender, EventArgs e)
        {
            HelloLbl.Text = "Добрый день, " + Program.USER.FIO + " !";
        }
        private void ExitBtn_Click(object sender, EventArgs e)
        {
            // текущую форму закрываем
            this.Close();
            // показываем скрытую форму MainForm
            if (prevFORM != null) prevFORM.Show();
        }
    }
}
