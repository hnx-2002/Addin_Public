using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TDRevitHand
{
    public partial class TestForm : Form
    {
        private readonly ExternalCommandData _commandData;

        public TestForm(ExternalCommandData commandData)
        {
            _commandData = commandData;
            InitializeComponent();
        }

        private void TestForm_Load(object sender, EventArgs e)
        {

        }
    }
}
