using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Wordsearch
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void passwordlabel_Click(object sender, EventArgs e)
        {

        }

        private void toregpage_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Close();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            //int w = Screen.PrimaryScreen.Bounds.Width;
            //int h = Screen.PrimaryScreen.Bounds.Height;
            //this.Location = new Point(0, 0);
            //this.Size = new Size(w, h);
        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            // if user is in table and user password matches password of that user then login
            // if user is in table and password does not match that user display incorrect passsword error
            // if user is not in table say please create an account
        }
    }
}
