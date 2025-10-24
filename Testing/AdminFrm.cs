using System;
using System.Windows.Forms;

namespace Testing
{
    public partial class AdminFrm : Form
    {
        public AdminFrm()
        {
            InitializeComponent();
        }

        private void admineventbtn_Click(object sender, EventArgs e)
        {
            if (string.Equals(admintxtbx.Text, "Mel"))
            {
                Administrar_Eventos1 m = new Administrar_Eventos1();
                m.Show();
                this.Visible = false;
            }
            else
            {
                MessageBox.Show("No tienes acesso para administrar eventos.");
            }
        }
    }
}
