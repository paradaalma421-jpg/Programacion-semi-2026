namespace CalculadoraEstadistica
{
    partial class FrmEstadistica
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
            this.lblInstruccion = new System.Windows.Forms.Label();
            this.txtDatos = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lstSalida = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            this.lblInstruccion.AutoSize = true;
            this.lblInstruccion.Location = new System.Drawing.Point(20, 18);
            this.lblInstruccion.Text = "Serie de números (separados por coma):";

            this.txtDatos.Location = new System.Drawing.Point(20, 42);
            this.txtDatos.Size = new System.Drawing.Size(260, 20);

            this.btnCalcular.Location = new System.Drawing.Point(290, 40);
            this.btnCalcular.Size = new System.Drawing.Size(90, 25);
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            this.lstSalida.Location = new System.Drawing.Point(20, 78);
            this.lstSalida.Size = new System.Drawing.Size(360, 190);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 290);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblInstruccion, this.txtDatos, this.btnCalcular, this.lstSalida
            });
            this.Name = "FrmEstadistica";
            this.Text = "Calculadora Estadística";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblInstruccion;
        private System.Windows.Forms.TextBox txtDatos;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.ListBox lstSalida;
    }
}
