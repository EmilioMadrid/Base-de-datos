using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Testing
{
    public partial class FrmComprarBoleto : Form

    {
        SqlConnection connection = new SqlConnection(@"Data Source = localhost; Initial Catalog = Events_Management; Integrated Security = true;");


        public FrmComprarBoleto()
        {
            InitializeComponent();
        }

        public void FrmComprarBoleto_Load(object sender, EventArgs e)
        {

        }

        private void compraboletobtn_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into [PagosTbl] (IDEvento,Correo, ModoPago, No_Tarjeta, Titular, Cvv, Caducidad) values ('" + IDeventotextbox.Text + "','" + correotextbox.Text + "', '" + modopagotxtbox.Text + "', '" + notarjetatextbox.Text + "', '" + titulartextbox.Text + "', '" + cvvtextbox.Text + "', '" + caducidadtextbox.Text + "')";
            cmd.ExecuteNonQuery();
            connection.Close();
            IDeventotextbox.Text = "";
            correotextbox.Text = "";
            modopagotxtbox.Text = "";
            notarjetatextbox.Text = "";
            titulartextbox.Text = "";
            cvvtextbox.Text = "";
            caducidadtextbox.Text = "";


            MessageBox.Show("Comprasete tu boleto, gracias");


            MainForm boletoForm = new MainForm();
            boletoForm.Show();



        }







    }


}

