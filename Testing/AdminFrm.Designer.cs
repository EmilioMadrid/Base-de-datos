namespace Testing
{
    partial class AdminFrm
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
            this.usrnamelbl = new System.Windows.Forms.Label();
            this.admintxtbx = new System.Windows.Forms.TextBox();
            this.contraseniatxtbox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.admineventbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // usrnamelbl
            // 
            this.usrnamelbl.AutoSize = true;
            this.usrnamelbl.Location = new System.Drawing.Point(241, 148);
            this.usrnamelbl.Name = "usrnamelbl";
            this.usrnamelbl.Size = new System.Drawing.Size(107, 20);
            this.usrnamelbl.TabIndex = 0;
            this.usrnamelbl.Text = "Administrador";
            // 
            // admintxtbx
            // 
            this.admintxtbx.Location = new System.Drawing.Point(368, 142);
            this.admintxtbx.Name = "admintxtbx";
            this.admintxtbx.Size = new System.Drawing.Size(171, 26);
            this.admintxtbx.TabIndex = 1;
            // 
            // contraseniatxtbox
            // 
            this.contraseniatxtbox.Location = new System.Drawing.Point(368, 198);
            this.contraseniatxtbox.Name = "contraseniatxtbox";
            this.contraseniatxtbox.PasswordChar = '*';
            this.contraseniatxtbox.Size = new System.Drawing.Size(171, 26);
            this.contraseniatxtbox.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(256, 198);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Contraseña";
            // 
            // admineventbtn
            // 
            this.admineventbtn.Location = new System.Drawing.Point(368, 269);
            this.admineventbtn.Name = "admineventbtn";
            this.admineventbtn.Size = new System.Drawing.Size(171, 44);
            this.admineventbtn.TabIndex = 4;
            this.admineventbtn.Text = "Administrar Eventos";
            this.admineventbtn.UseVisualStyleBackColor = true;
            this.admineventbtn.Click += new System.EventHandler(this.admineventbtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(241, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(321, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "¡Solo un Administrador puede ingresar!";
            // 
            // AdminFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.admineventbtn);
            this.Controls.Add(this.contraseniatxtbox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.admintxtbx);
            this.Controls.Add(this.usrnamelbl);
            this.Name = "AdminFrm";
            this.Text = "AdminFrm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label usrnamelbl;
        private System.Windows.Forms.TextBox admintxtbx;
        private System.Windows.Forms.TextBox contraseniatxtbox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button admineventbtn;
        private System.Windows.Forms.Label label1;
    }
}