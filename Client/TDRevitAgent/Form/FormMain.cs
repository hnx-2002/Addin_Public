using Autodesk.Revit.UI;
using System;
using System.Windows.Forms;

namespace TDRevitAgent
{
    public partial class FormMain : Form
    {
        public ExeEvent_MethodExecutor Exe_MethodExecutor = null;
        public ExternalEvent ExecuteEvent_MethodExecutor = null;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            Exe_MethodExecutor = new ExeEvent_MethodExecutor();
            ExecuteEvent_MethodExecutor = ExternalEvent.Create(Exe_MethodExecutor);

            Text = "TCDRI设计助手 ( v." + Config.Rev + " " + Config.Maintainer + ")";

            //下载所有的依赖
            FunPlugin.DownloadAllPlugins();

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string userInput = txtInput.Text?.Trim();

            if (string.IsNullOrEmpty(userInput))
            {
                MessageBox.Show("请输入内容！");
                return;
            }

            btnOK.Enabled = false;
            btnOK.Text = "处理中...";
            txtResult.Text = "正在获取AI结果...";

            try
            {
                var (sendStatus, sendMsg, sendResponse) = FunHttp.SendRequest(userInput);
                if (!sendStatus)
                {
                    MessageBox.Show(sendMsg);
                    return;
                }

                MessageBox.Show(sendResponse.Message);

                // TODO 解析sendMsg

                //try
                //{
                //    object result = _methodExecutor.ExecuteMethod(
                //        res.LibraryName,
                //        res.MethodName,
                //        res.Parameters as Newtonsoft.Json.Linq.JArray);

                //    txtResult.Text =
                //            $"✅ 方法执行成功！\r\n\r\n" +
                //            $"📦 类库：{res.LibraryName}\r\n" +
                //            $"📌 方法：{res.MethodName}\r\n\r\n" +
                //            $"📋 结果：\r\n{result ?? "执行完成（无返回值）"}";
                //}
                //catch (Exception ex)
                //{
                //    txtResult.Text = $"❌ 执行失败：{ex.Message}";
                //}

                ExecuteEvent_MethodExecutor.Raise();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnOK.Enabled = true;
                btnOK.Text = "发送";
            }

        }


    }
}
