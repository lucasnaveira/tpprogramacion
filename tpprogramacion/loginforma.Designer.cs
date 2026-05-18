namespace tpprogramacion
{
    partial class loginforma
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginforma));
            this.txtuser = new System.Windows.Forms.TextBox();
            this.Usuariolbl = new System.Windows.Forms.Label();
            this.contrasenalabel = new System.Windows.Forms.Label();
            this.ingresobtn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtcontraseña = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtuser
            // 
            this.txtuser.Location = new System.Drawing.Point(277, 260);
            this.txtuser.Name = "txtuser";
            this.txtuser.Size = new System.Drawing.Size(232, 20);
            this.txtuser.TabIndex = 0;
            // 
            // Usuariolbl
            // 
            this.Usuariolbl.AutoSize = true;
            this.Usuariolbl.Location = new System.Drawing.Point(213, 267);
            this.Usuariolbl.Name = "Usuariolbl";
            this.Usuariolbl.Size = new System.Drawing.Size(43, 13);
            this.Usuariolbl.TabIndex = 2;
            this.Usuariolbl.Text = "Usuario";
            this.Usuariolbl.Click += new System.EventHandler(this.Usuariolbl_Click);
            // 
            // contrasenalabel
            // 
            this.contrasenalabel.AutoSize = true;
            this.contrasenalabel.Location = new System.Drawing.Point(201, 334);
            this.contrasenalabel.Name = "contrasenalabel";
            this.contrasenalabel.Size = new System.Drawing.Size(61, 13);
            this.contrasenalabel.TabIndex = 3;
            this.contrasenalabel.Text = "Contraseña";
            // 
            // ingresobtn
            // 
            this.ingresobtn.Location = new System.Drawing.Point(544, 239);
            this.ingresobtn.Name = "ingresobtn";
            this.ingresobtn.Size = new System.Drawing.Size(116, 69);
            this.ingresobtn.TabIndex = 4;
            this.ingresobtn.Text = "Ingresar";
            this.ingresobtn.UseVisualStyleBackColor = true;
            this.ingresobtn.Click += new System.EventHandler(this.ingresobtn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(327, 68);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(137, 136);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // txtcontraseña
            // 
            this.txtcontraseña.Location = new System.Drawing.Point(277, 327);
            this.txtcontraseña.Name = "txtcontraseña";
            this.txtcontraseña.Size = new System.Drawing.Size(232, 20);
            this.txtcontraseña.TabIndex = 6;
            // 
            // loginforma
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtcontraseña);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.ingresobtn);
            this.Controls.Add(this.contrasenalabel);
            this.Controls.Add(this.Usuariolbl);
            this.Controls.Add(this.txtuser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "loginforma";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtuser;
        private System.Windows.Forms.Label Usuariolbl;
        private System.Windows.Forms.Label contrasenalabel;
        private System.Windows.Forms.Button ingresobtn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtcontraseña;
    }
}

