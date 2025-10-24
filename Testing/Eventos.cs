using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace Testing
{
    public partial class Eventos : Form
    {

        SqlConnection connection = new SqlConnection(@"Data Source = RP001\SQLEXPRESS; Initial Catalog = Events_Management; Integrated Security = true;");

        public Eventos()
        {
            InitializeComponent();
        }

        private void Eventos_Load(object sender, EventArgs e)
        {


        }

        private void agregareventobtn_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into [EventosTbl] (Fecha, Hora, NombreEvento, Capacidad, Direccion, Municipio, Lugar, Organizador, TipoEvento) values ('" + fechatextbox.Text + "', '" + horatextbox.Text + "', '" + nombreeventotxtbox.Text + "', '" + capacidadtextbox.Text + "', '" + direcciontextbox.Text + "', '" + municipiotextbox.Text + "' , '" + lugartextbox.Text + "', '" + organizadortextbox.Text + "', '" + tipoeventotextbox.Text + "')";
            cmd.ExecuteNonQuery();
            connection.Close();
            fechatextbox.Text = "";
            horatextbox.Text = "";
            nombreeventotxtbox.Text = "";
            capacidadtextbox.Text = "";
            direcciontextbox.Text = "";
            municipiotextbox.Text = "";
            lugartextbox.Text = "";
            organizadortextbox.Text = "";
            tipoeventotextbox.Text = "";
            display_data();
            MessageBox.Show("Ingresaste un evento correctamente, gracias");
        }

        public void display_data()
        {

            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Select * from EventosTbl";
            cmd.ExecuteNonQuery();
            DataTable dta = new DataTable();
            SqlDataAdapter dataadp = new SqlDataAdapter(cmd);
            dataadp.Fill(dta);
            dataGridView1.DataSource = dta;
            connection.Close();
        }

        private void vertdoeventostextbox_Click(object sender, EventArgs e)
        {
            display_data();
        }

        private void borrareventobtn_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Delete from [EventosTbl] where CONVERT(VARCHAR,NombreEvento) = ('" + nombreeventotxtbox.Text + "')";
            cmd.ExecuteNonQuery();
            connection.Close();
            fechatextbox.Text = "";
            horatextbox.Text = "";
            nombreeventotxtbox.Text = "";
            capacidadtextbox.Text = "";
            direcciontextbox.Text = "";
            municipiotextbox.Text = "";
            lugartextbox.Text = "";
            organizadortextbox.Text = "";
            tipoeventotextbox.Text = "";
            display_data();
            MessageBox.Show("Borraste un evento correctamente, gracias");
        }

        private void modificareventobtn_Click(object sender, EventArgs e)
        {
            // Assuming you have a TextBox or other input control for the user to provide the ID
            if (!int.TryParse(ideventotextbox.Text, out int IDevento))
            {
                MessageBox.Show("Please enter a valid IDEvento.");
                return;
            }

            connection.Open();

            string query = "UPDATE EventosTbl SET Fecha = @fecha, Hora = @Hora, NombreEvento = @nombre, Capacidad = @capacidad, Direccion = @direccion, Municipio = @municipio, Lugar = @lugar, Organizador = @organizador, TipoEvento = @tipo WHERE IDEvento = @ID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", IDevento);
            cmd.Parameters.AddWithValue("@fecha", fechatextbox.Text);
            cmd.Parameters.AddWithValue("@nombre", nombreeventotxtbox.Text);
            cmd.Parameters.AddWithValue("@Hora", horatextbox.Text); // Corrected parameter name
            cmd.Parameters.AddWithValue("@capacidad", capacidadtextbox.Text);
            cmd.Parameters.AddWithValue("@direccion", direcciontextbox.Text);
            cmd.Parameters.AddWithValue("@municipio", municipiotextbox.Text);
            cmd.Parameters.AddWithValue("@lugar", lugartextbox.Text);
            cmd.Parameters.AddWithValue("@organizador", organizadortextbox.Text);
            cmd.Parameters.AddWithValue("@tipo", tipoeventotextbox.Text);

            int rowsAffected = cmd.ExecuteNonQuery();
            connection.Close();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Evento actualizado correctamente, gracias");
                // Clear the textboxes and update the display
                fechatextbox.Text = "";
                horatextbox.Text = "";
                nombreeventotxtbox.Text = "";
                capacidadtextbox.Text = "";
                direcciontextbox.Text = "";
                municipiotextbox.Text = "";
                lugartextbox.Text = "";
                organizadortextbox.Text = "";
                tipoeventotextbox.Text = "";
                display_data();
            }
            else
            {
                MessageBox.Show("No se actualizó ningún evento. Verifique el IDEvento o los datos.");
            }
        }




        private void buscareventobtn_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Select * from EventosTbl where CONVERT(VARCHAR,NombreEvento) LIKE ('%" + buscareventotextbox.Text + "%' )";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            connection.Close();
            fechatextbox.Text = "";
            horatextbox.Text = "";
            nombreeventotxtbox.Text = "";
            capacidadtextbox.Text = "";
            direcciontextbox.Text = "";
            municipiotextbox.Text = "";
            lugartextbox.Text = "";
            organizadortextbox.Text = "";
            tipoeventotextbox.Text = "";

        }



        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ideventotextbox.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                fechatextbox.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                horatextbox.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                nombreeventotxtbox.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                capacidadtextbox.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                direcciontextbox.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
                municipiotextbox.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();
                lugartextbox.Text = dataGridView1.SelectedRows[0].Cells[7].Value.ToString();
                organizadortextbox.Text = dataGridView1.SelectedRows[0].Cells[8].Value.ToString();
                tipoeventotextbox.Text = dataGridView1.SelectedRows[0].Cells[9].Value.ToString();
            }
        }

        private void dataView1Grid(object sender, EventArgs e)
        {

            FrmComprarBoleto myform = new FrmComprarBoleto();

            myform.IDeventotextbox.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            myform.Show();

        }

        private void comprarboletos(object sender, DataGridViewCellEventArgs e)
        {
            FrmComprarBoleto myform = new FrmComprarBoleto();

            myform.IDeventotextbox.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            myform.Show();


        }

        private void salirbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}