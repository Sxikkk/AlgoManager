using Microsoft.Win32;
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace practiciAlgo.Windows
{
    public partial class TextProcessor : Form
    {
        public TextProcessor()
        {
            InitializeComponent();
        }

        private void TextProcessor_Load(object sender, EventArgs e)
        {
            textBox1.Clear();

            // Путь к тестовому файлу (относительно bin\Debug)
            openFileDialog1.FileName = @"data\Text2.txt";
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            saveFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var reader = new StreamReader(
                        openFileDialog1.FileName, Encoding.GetEncoding(1251)))
                    {
                        textBox1.Text = reader.ReadToEnd();
                    }
                }
                catch (FileNotFoundException ex)
                {
                    MessageBox.Show(ex.Message + "\nНет такого файла",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Подсказываем имя файла из последнего открытого
            if (!string.IsNullOrEmpty(openFileDialog1.FileName))
            {
                saveFileDialog1.FileName = Path.GetFileName(openFileDialog1.FileName);
            }

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var writer = new StreamWriter(
                        saveFileDialog1.FileName, false, Encoding.GetEncoding(1251)))
                    {
                        writer.Write(textBox1.Text);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}