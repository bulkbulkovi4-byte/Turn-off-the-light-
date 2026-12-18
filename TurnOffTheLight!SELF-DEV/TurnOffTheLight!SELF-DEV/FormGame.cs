using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TurnOffTheLight_SELF_DEV
{
    public partial class FormGame : Form
    {
        int level;

        public FormGame(int number)
        {
            InitializeComponent();
            level = number;
        }

        private void FormGame_Load(object sender, EventArgs e)
        {
            int size = level + 2;

            labelLevel.Text = "Уровень " + level;
            labelMoves.Text = "Ходов: 0";
            labelMin.Text = "Минимум: —";

            int cellSize = (dataGridView1.Width - 1) / size;

            dataGridView1.Width = cellSize * size + 1;
            dataGridView1.Height = dataGridView1.Width;

            dataGridView1.ColumnCount = size;
            dataGridView1.RowTemplate.Height = cellSize;
            dataGridView1.RowCount = size;
        }

        private void labelLevel_Click(object sender, EventArgs e)
        {

        }
    }
}
