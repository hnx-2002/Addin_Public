using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutClient
{
    internal class FunRichTextBox
    {
        public static void AppendLog(string message, Color color)
        {
            if (ConstParas.LogBox.InvokeRequired)
            {
                ConstParas.LogBox.Invoke(new Action<string, Color>(AppendLog), message, color);
                return;
            }

            ConstParas.LogBox.SelectionStart = ConstParas.LogBox.TextLength;
            ConstParas.LogBox.SelectionLength = 0;
            ConstParas.LogBox.SelectionColor = color;
            ConstParas.LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            ConstParas.LogBox.SelectionColor = ConstParas.LogBox.ForeColor;

            // 自动滚动到底部
            ConstParas.LogBox.ScrollToCaret();
        }
    }
}
