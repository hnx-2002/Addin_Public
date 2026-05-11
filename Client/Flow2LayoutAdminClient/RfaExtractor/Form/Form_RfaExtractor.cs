using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Flow2LayoutAdminClient
{
    public partial class Form_RfaExtractor : System.Windows.Forms.Form
    {
        public Execute_RfaExtractor Exe_RfaExtractor = null;
        public ExternalEvent ExecuteEvent_RfaExtractor = null;

        private Execute_PickFamilyInstance Exe_PickFamilyInstance = null;
        private ExternalEvent ExecuteEvent_PickFamilyInstance = null;

        public Form_RfaExtractor()
        {
            InitializeComponent();
        }

        private void Form_RfaExtractor_Load(object sender, EventArgs e)
        {
            ConstParas.RvtFilePaths = new List<string>();
            ConstParas.TextBoxLog = textBox_Log;

            var (pgStatus, pgMsg, paraGroupMap) = FunHttp_RfaExtractor.GetParaGroupDict();
            if (pgStatus)
            {
                ConstParas.ParaGroupMap = paraGroupMap;
            }
            else
            {
                MessageBox.Show("字典获取失败！请检查后重试！\r\n\r\n" + pgMsg);
                Close();
            }

            Exe_RfaExtractor = new Execute_RfaExtractor();
            ExecuteEvent_RfaExtractor = ExternalEvent.Create(Exe_RfaExtractor);

            Exe_PickFamilyInstance = new Execute_PickFamilyInstance();
            ExecuteEvent_PickFamilyInstance = ExternalEvent.Create(Exe_PickFamilyInstance);

            Text = "族提取器 ( v." + Config.Rev + " )";
        }

        private void button_AddPath_Click(object sender, EventArgs e)
        {
            if (!File.Exists(textBox_FilePathToAdd.Text))
            {
                MessageBox.Show("文件不存在！");
                return;
            }

            if (!textBox_FilePathToAdd.Text.EndsWith(".rvt"))
            {
                MessageBox.Show("仅支持.rvt文件");
                return;
            }

            if (!ConstParas.RvtFilePaths.Contains(textBox_FilePathToAdd.Text))
            {
                listBox1.Items.Add(textBox_FilePathToAdd.Text);
                ConstParas.RvtFilePaths.Add(textBox_FilePathToAdd.Text);
            }
            else
            {
                var fileName = Path.GetFileName(textBox_FilePathToAdd.Text);
                MessageBox.Show(fileName + "已在列表中");
            }
        }

        private void button_Import_Click(object sender, EventArgs e)
        {
            if (!File.Exists(textBox_FilePathToAdd.Text))
            {
                MessageBox.Show("文件不存在！");
                return;
            }

            if (!textBox_FilePathToAdd.Text.EndsWith(".txt"))
            {
                MessageBox.Show("仅支持.txt文件,该文件每行为一个rvt文件完整路径");
                return;
            }

            var paths = File.ReadAllLines(textBox_FilePathToAdd.Text);

            foreach (var path in paths)
            {
                if (!ConstParas.RvtFilePaths.Contains(path))
                {
                    listBox1.Items.Add(path);
                    ConstParas.RvtFilePaths.Add(path);
                }
                else
                {
                    var fileName = Path.GetFileName(path);
                    textBox_Log.Text += fileName + "已在列表中\r\n";
                }
            }
        }

        private void button_Extractor_Click(object sender, EventArgs e)
        {
            ExecuteEvent_RfaExtractor.Raise();
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            int index = listBox1.IndexFromPoint((e as MouseEventArgs).Location);

            if (index != ListBox.NoMatches)
            {
                string itemText = listBox1.Items[index].ToString();
                listBox1.Items.RemoveAt(index);
                ConstParas.RvtFilePaths.Remove(itemText);
            }
        }

        private void button_PickFamilyInstance_Click(object sender, EventArgs e)
        {
            ExecuteEvent_PickFamilyInstance.Raise();
        }

    }

}