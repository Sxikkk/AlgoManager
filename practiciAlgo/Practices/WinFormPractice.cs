using practiciAlgo.Interfaces;
using practiciAlgo.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practiciAlgo.Practices
{
    internal class WinFormPractice: IPractice
    {
        public Practice CreatePractice()
        {
            Practice p = new("Работа с WinForms");

            p.AddMethod(Текстовый_Редактор);

            return p;
        }

        void Текстовый_Редактор()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(true);

            Application.Run(new TextProcessor());
        }
    }
}
