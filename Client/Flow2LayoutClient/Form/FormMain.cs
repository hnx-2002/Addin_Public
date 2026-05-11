using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutClient
{
    public partial class FormMain : Form
    {
        public Execute_Build Exe_Build = null;
        public ExternalEvent ExecuteEvent_Build = null;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            Exe_Build = new Execute_Build();
            ExecuteEvent_Build = ExternalEvent.Create(Exe_Build);

            Text = "工艺建模智能体 ( v." + Config.Rev + " " + Config.Maintainer + ")";

            ConstParas.LogBox = richTextBox1;
            ConstParas.TotalStatus = 10;

            ConstParas.ButtonStart = button_Start;
            ConstParas.ButtonStop = button_Stop;

            button_Stop.Enabled = false;
        }

        private void button_Start_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(textBox_WorkSpace.Text))
            {
                MessageBox.Show("未找到工作目录");
                return;
            }

            ConstParas.WorkSpace = textBox_WorkSpace.Text;

            ConstParas.TotalStatus = 11;
            button_Start.Enabled = false;
            button_Stop.Enabled = true;

            ExecuteEvent_Build.Raise();
        }

        private void button_Stop_Click(object sender, EventArgs e)
        {
            ConstParas.TotalStatus = 10;
            button_Start.Enabled = true;
            button_Stop.Enabled = false;
        }
    }
}
