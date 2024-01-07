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
using System.Threading;

namespace Wordsearch
{
    public partial class Register : Form
    {
        int count = 0;
        public Register()
        {
            InitializeComponent();
        }

        private void tologinpage_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void Register_Load(object sender, EventArgs e)
        {
            //int w = Screen.PrimaryScreen.Bounds.Width;
            //int h = Screen.PrimaryScreen.Bounds.Height;
            //this.Location = new Point(0, 0);
            //this.Size = new Size(w, h);
        }

        private void registerbutton_Click(object sender, EventArgs e)
        {
            // check the user isnt already registered
            Console.WriteLine("-----------------");

            // TODO: Generate a short UUID value
            string shortUuid = Program.GenerateShortUuid();
            Console.WriteLine("shortUuid: " + shortUuid);

            // Get the password from the user interface
            string password = passwordtextbox.Text;
            Console.WriteLine("password: " + password);

            // Generate a random salt string
            string salt = Program.GenerateSaltAsString();
            Console.WriteLine("salt: " + salt);

            // TODO: Hash the password using the salt
            string hashedPassword = Program.HashPassword(password, salt);
            Console.WriteLine("hashedPassword: " + hashedPassword);

            clsDBConnector dbConnector = new clsDBConnector();
            string cmdStr = $"INSERT INTO [user] (short_uuid, first_name, last_name, email, salt, hashed_password) " + 
                $"VALUES ('{shortUuid}', '{firstnametextbox.Text}' , '{lastnametextbox.Text}', '{emailtextbox.Text}', '{salt}', '{hashedPassword}')";

            try
            {
                dbConnector.Connect();
                dbConnector.DoDML(cmdStr);
                Console.WriteLine("Row inserted successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inserting row:" + ex.Message);
            }
            finally
            {
                dbConnector.Close();
            }

           
        }
    }
}
