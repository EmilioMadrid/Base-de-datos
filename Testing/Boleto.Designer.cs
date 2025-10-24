namespace Testing
{
    partial class Boleto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.eventidtextbox = new System.Windows.Forms.TextBox();
            this.correotickettextbox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // eventidtextbox
            // 
            this.eventidtextbox.Location = new System.Drawing.Point(271, 76);
            this.eventidtextbox.Name = "eventidtextbox";
            this.eventidtextbox.Size = new System.Drawing.Size(330, 26);
            this.eventidtextbox.TabIndex = 0;
            // 
            // correotickettextbox
            // 
            this.correotickettextbox.Location = new System.Drawing.Point(271, 137);
            this.correotickettextbox.Name = "correotickettextbox";
            this.correotickettextbox.Size = new System.Drawing.Size(330, 26);
            this.correotickettextbox.TabIndex = 1;
            // 
            // Boleto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.correotickettextbox);
            this.Controls.Add(this.eventidtextbox);
            this.Name = "Boleto";
            this.Text = "Boleto";
                        this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox correotickettextbox;
        public System.Windows.Forms.TextBox eventidtextbox;
    }
}