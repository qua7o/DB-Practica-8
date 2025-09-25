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
    public partial class ManagerForm : Form
    {
        public ManagerForm()
        {
            InitializeComponent();
        }

        private void HelloLbl_Click(object sender, EventArgs e)
        {

        }

        static public Form prevFORM = null;
        
        // обработчик события Load - загрузка формы Менеджера
        private void ManagerForm_Load(object sender, EventArgs e)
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
