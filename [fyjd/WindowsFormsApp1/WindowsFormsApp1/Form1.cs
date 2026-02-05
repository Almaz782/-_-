using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private TextBox txtStart;
        private TextBox txtEnd;
        private TextBox txtStep;
        public Form1()
        {
            InitializeComponent();


            //  private void button1_Click(object sender, EventArgs e)
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            // Создание столбцов таблицы
            dataGridView1.Columns.Add("Цельсий", "Цельсий");
            dataGridView1.Columns.Add("Фаренгейт", "Фаренгейт");

            // Заполнение таблицы данными
            for (int celsius = 0; celsius <= 100; celsius += 5)
            {
                double fahrenheit = (celsius * 9.0 / 5.0) + 32;
                dataGridView1.Rows.Add(celsius, fahrenheit);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    }
