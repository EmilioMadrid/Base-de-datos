using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Testing
{
    public partial class FrmRegistrate : Form
    {

        SqlConnection connection = new SqlConnection(@"Data Source = RP001\SQLEXPRESS; Initial Catalog = Events_Management; Integrated Security = true;");
        public FrmRegistrate()
        {
            InitializeComponent();
        }

        private void vereventosbtn_Click(object sender, EventArgs e)
        {
            Eventos myform = new Eventos();
            myform.Show();
        }

        public int GetSelectedRadioButtonValue(RadioButton[] radioButtons)
        {
            // possible additional checks: check multiple selected, check if at least one is selected and generate more descriptive exception.

            // works for above cases, but throws a generic InvalidOperationException if it fails
            return Convert.ToInt32(radioButtons.Single(r => r.Checked).Tag);
        }
        private void registratebtn_Click(object sender, EventArgs e)
        {



            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into Usuario (Nombre, Correo, Contrasenia, Telefono, IDrol) values ('" + nombretextbox.Text + "', '" + correotextbox.Text + "', '" + contraseniatextbox.Text + "', '" + telefonotextbox.Text + "', '" + this.GetSelectedRadioButtonValue(new[] { estudianteradbtn, facultadradbtn, individualradbtn }) + "')";
            cmd.ExecuteNonQuery();
            connection.Close();
            nombretextbox.Text = "";
            correotextbox.Text = "";
            contraseniatextbox.Text = "";
            telefonotextbox.Text = "";
            estudianteradbtn.Checked = false;
            facultadradbtn.Checked = false;
            individualradbtn.Checked = false;

            MessageBox.Show("Te registraste correctamente, gracias");

            Eventos boletoForm = new Eventos();
            boletoForm.Show();
            this.Hide();
        }

        private void admineventosbtn_Click(object sender, EventArgs e)
        {
            AdminFrm boletoForm = new AdminFrm();
            boletoForm.Show();
            this.Hide();
        }
    }
}