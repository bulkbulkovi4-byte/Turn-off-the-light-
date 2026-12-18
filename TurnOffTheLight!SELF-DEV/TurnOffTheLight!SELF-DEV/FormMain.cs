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
    public partial class FormMain : Form

    {
        int level = 1;

        private void SelectLevel(int number)
        {
            level = number;

            toolStripMenuItemLevel1.Checked = (level == 1);
            toolStripMenuItemLevel2.Checked = (level == 2);
            toolStripMenuItemLevel3.Checked = (level == 3);

            labelLevel.Text = "Уровень " + level;
        }

        public FormMain()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void RulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Цель игры - выключить все лампочки за минимальное количество ходов. При нажатии на лампочку она" +
                " и соседние лампочки переключаются.", "Правила игры");


        }

        private void toolStripMenuItemLevel1_Click(object sender, EventArgs e)
        {
            SelectLevel(1);
        }

        private void toolStripMenuItemLevel3_Click(object sender, EventArgs e)
        {
            SelectLevel(3);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
           SelectLevel(level);
        }

        private void toolStripMenuItemLevel2_Click(object sender, EventArgs e)
        {
            SelectLevel(2);
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            FormGame game = new FormGame(level);
            game.ShowDialog();
        }
    }
}
