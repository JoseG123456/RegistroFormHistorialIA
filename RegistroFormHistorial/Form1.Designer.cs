namespace RegistroFormHistorial
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblEstatura = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.tbApellidos = new System.Windows.Forms.TextBox();
            this.tbTelefono = new System.Windows.Forms.TextBox();
            this.tbEstatura = new System.Windows.Forms.TextBox();
            this.tbEdad = new System.Windows.Forms.TextBox();
            this.groupGenero = new System.Windows.Forms.GroupBox();
            this.rbFemenino = new System.Windows.Forms.RadioButton();
            this.rbMasculino = new System.Windows.Forms.RadioButton();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.gridHist = new System.Windows.Forms.DataGridView();
            this.labelHist = new System.Windows.Forms.Label();
            this.groupGenero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHist)).BeginInit();
            this.SuspendLayout();
            // Titulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(140, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Formulario";

            int xLabel = 20;
            int xText = 140;
            int y = 60;
            int dy = 35;

            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(xLabel, y);
            this.lblNombre.Text = "Nombre";
            this.tbNombre.Location = new System.Drawing.Point(xText, y-3);
            this.tbNombre.Width = 220;
            y += dy;

            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Location = new System.Drawing.Point(xLabel, y);
            this.lblApellidos.Text = "Apellidos";
            this.tbApellidos.Location = new System.Drawing.Point(xText, y-3);
            this.tbApellidos.Width = 220;
            y += dy;

            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(xLabel, y);
            this.lblTelefono.Text = "Telefono";
            this.tbTelefono.Location = new System.Drawing.Point(xText, y-3);
            this.tbTelefono.Width = 220;
            y += dy;

            this.lblEstatura.AutoSize = true;
            this.lblEstatura.Location = new System.Drawing.Point(xLabel, y);
            this.lblEstatura.Text = "Estatura";
            this.tbEstatura.Location = new System.Drawing.Point(xText, y-3);
            this.tbEstatura.Width = 220;
            y += dy;

            this.lblEdad.AutoSize = true;
            this.lblEdad.Location = new System.Drawing.Point(xLabel, y);
            this.lblEdad.Text = "Edad";
            this.tbEdad.Location = new System.Drawing.Point(xText, y-3);
            this.tbEdad.Width = 220;
            y += dy;

            this.groupGenero.Controls.Add(this.rbFemenino);
            this.groupGenero.Controls.Add(this.rbMasculino);
            this.groupGenero.Location = new System.Drawing.Point(20, y);
            this.groupGenero.Name = "groupGenero";
            this.groupGenero.Size = new System.Drawing.Size(340, 60);
            this.groupGenero.TabStop = false;
            this.groupGenero.Text = "Genero";

            this.rbMasculino.AutoSize = true;
            this.rbMasculino.Location = new System.Drawing.Point(15, 25);
            this.rbMasculino.Text = "Masculino";
            this.rbMasculino.UseVisualStyleBackColor = true;

            this.rbFemenino.AutoSize = true;
            this.rbFemenino.Location = new System.Drawing.Point(120, 25);
            this.rbFemenino.Text = "Femenino";
            this.rbFemenino.UseVisualStyleBackColor = true;

            this.btnGuardar.Location = new System.Drawing.Point(20, y + 70);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 35);
            this.btnGuardar.TabIndex = 7;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnBorrar.Location = new System.Drawing.Point(160, y + 70);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(120, 35);
            this.btnBorrar.TabIndex = 8;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);

            this.labelHist.AutoSize = true;
            this.labelHist.Location = new System.Drawing.Point(20, y + 120);
            this.labelHist.Text = "Historial";

            this.gridHist.Location = new System.Drawing.Point(20, y + 140);
            this.gridHist.Name = "gridHist";
            this.gridHist.Size = new System.Drawing.Size(620, 220);
            this.gridHist.ReadOnly = true;
            this.gridHist.AllowUserToAddRows = false;
            this.gridHist.AllowUserToDeleteRows = false;
            this.gridHist.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, y + 380);
            this.Controls.Add(this.labelHist);
            this.Controls.Add(this.gridHist);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.groupGenero);
            this.Controls.Add(this.tbEdad);
            this.Controls.Add(this.tbEstatura);
            this.Controls.Add(this.tbTelefono);
            this.Controls.Add(this.tbApellidos);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.lblEstatura);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.lblApellidos);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Form1";
            this.Text = "Formulario con Historial";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupGenero.ResumeLayout(false);
            this.groupGenero.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblEstatura;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.TextBox tbApellidos;
        private System.Windows.Forms.TextBox tbTelefono;
        private System.Windows.Forms.TextBox tbEstatura;
        private System.Windows.Forms.TextBox tbEdad;
        private System.Windows.Forms.GroupBox groupGenero;
        private System.Windows.Forms.RadioButton rbFemenino;
        private System.Windows.Forms.RadioButton rbMasculino;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.DataGridView gridHist;
        private System.Windows.Forms.Label labelHist;
    }
}
