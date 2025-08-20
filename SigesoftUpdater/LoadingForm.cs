using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoadingClass
{
    public partial class LoadingForm : Form
    {
        private string _message;
        public LoadingForm(string message)
        {
            InitializeComponent();
            lblMessage.Text = message;
            _message = message;
        }

        private void LoadingForm_Load(object sender, EventArgs e)
        {

        }
    }
}
