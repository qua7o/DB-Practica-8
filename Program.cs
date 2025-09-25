using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Практика_8.ModelEF;

namespace Практика_8
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
        // статическое открытое поле для хранения подключенного пользователя
        public static Users USER = null;

        // статическое открытое поле для объекта модели 
        // для использования нужно ссылаться: Program.db
        public static Model1 db = new Model1();
    }
}
