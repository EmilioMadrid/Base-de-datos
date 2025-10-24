using System;
using System.Windows.Forms;

namespace Testing
{
    public partial class ComprarBoletos : Form
    {
        public ComprarBoletos()
        {
            InitializeComponent();
        }

        private void ComprarBoletos_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'events_ManagementDataSet.EventosTbl' table. You can move, or remove it, as needed.
            this.eventosTblTableAdapter.Fill(this.events_ManagementDataSet.EventosTbl);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void dataView1Grid(object sender, EventArgs e)
        {

            FrmComprarBoleto myform = new FrmComprarBoleto();

            myform.IDeventotextbox.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            myform.Show();

        }
    }
}
