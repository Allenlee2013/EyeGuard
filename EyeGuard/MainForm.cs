using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EyeGuard
{
    public partial class MainForm : Form
    {
        private bool disable_flag;

        public MainForm()
        {
            InitializeComponent();

            disable_flag = false;
            set_disable_btn_text();
        }

        private void set_disable_btn_text()
        {
            string[] textes = { "暂停", "恢复" };
            var idx = Convert.ToInt16(disable_flag);
            disable_button.Text = textes[idx];
        }

        private void enable()
        {
        }

        private void disable()
        {
        }

        private void toggle_disable_btn()
        {
            disable_flag = !disable_flag;
            set_disable_btn_text();

            if (disable_flag)
            {
                disable();
            } else
            {
                enable();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //MessageBox.Show("time's up!!!");
        }

        private void setting_btn_Click(object sender, EventArgs e)
        {
            var f2 = new Form();
            f2.ShowDialog(this);
        }

        private void about_button_Click(object sender, EventArgs e)
        {
            const string brief = "定时提醒休息，保护视力势在必行！";
            const string version = "v0.1";
            const string author = "somebody";
            string message = $"简介：{brief}\n版本：{version}\n作者：{author}";

            MessageBox.Show(this, message);
        }

        private void disable_button_Click(object sender, EventArgs e)
        {
            this.toggle_disable_btn();
        }
    }
}
