namespace EstadisticaPOO
{
    partial class FrmEstadisticaPOO
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtSerieDatos = new System.Windows.Forms.TextBox();
            this.btnAnalizar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.lstResultados = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(20, 18);
            this.lblTitulo.Text = "Ingrese la serie de datos (ej: 10, 20, 30):";

            this.txtSerieDatos.Location = new System.Drawing.Point(20, 42);
            this.txtSerieDatos.Size = new System.Drawing.Size(340, 20);

            this.btnAnalizar.Location = new System.Drawing.Point(20, 72);
            this.btnAnalizar.Size = new System.Drawing.Size(160, 28);
            this.btnAnalizar.Text = "Calcular medidas";
            this.btnAnalizar.Click += new System.EventHandler(this.btnAnalizar_Click);

            this.btnBorrar.Location = new System.Drawing.Point(200, 72);
            this.btnBorrar.Size = new System.Drawing.Size(160, 28);
            this.btnBorrar.Text = "Limpiar";
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);

            this.lstResultados.Location = new System.Drawing.Point(20, 114);
            this.lstResultados.Size = new System.Drawing.Size(340, 155);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 290);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitulo, this.txtSerieDatos, this.btnAnalizar, this.btnBorrar, this.lstResultados
            });
            this.Name = "FrmEstadisticaPOO";
            this.Text = "Estadística Aplicando POO";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtSerieDatos;
        private System.Windows.Forms.Button btnAnalizar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.ListBox lstResultados;
    }
}
