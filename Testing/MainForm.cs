using System;
using System.Drawing;
using System.Windows.Forms;
using ZXing;

namespace Testing
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Create a QR code writer instance
            BarcodeWriter barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;

            // Generate the QR code with the content you want
            string content = "https://www.example.com"; // Replace with your desired content
            Bitmap barcodeBitmap = barcodeWriter.Write(content);

            // Display the generated QR code in the PictureBox control
            pictureBoxQRCode.Image = barcodeBitmap;
        }
    }
}
