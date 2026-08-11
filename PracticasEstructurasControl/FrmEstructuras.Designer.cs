namespace PracticasEstructurasControl
{
    partial class FrmEstructuras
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
            this.lblAnios = new System.Windows.Forms.Label();
            this.txtAnios = new System.Windows.Forms.TextBox();
            this.btnEvaluarEdad = new System.Windows.Forms.Button();
            this.lblEtapa = new System.Windows.Forms.Label();
            this.lblBase = new System.Windows.Forms.Label();
            this.txtBase = new System.Windows.Forms.TextBox();
            this.rdbCicloWhile = new System.Windows.Forms.RadioButton();
            this.rdbCicloDoWhile = new System.Windows.Forms.RadioButton();
            this.rdbCicloFor = new System.Windows.Forms.RadioButton();
            this.btnGenerarSerie = new System.Windows.Forms.Button();
            this.lstResultados = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            this.lblAnios.AutoSize = true;
            this.lblAnios.Location = new System.Drawing.Point(20, 20);
            this.lblAnios.Text = "Años de edad:";

            this.txtAnios.Location = new System.Drawing.Point(115, 17);
            this.txtAnios.Size = new System.Drawing.Size(80, 20);

            this.btnEvaluarEdad.Location = new System.Drawing.Point(210, 15);
            this.btnEvaluarEdad.Size = new System.Drawing.Size(145, 26);
            this.btnEvaluarEdad.Text = "Evaluar (if / ternario)";
            this.btnEvaluarEdad.Click += new System.EventHandler(this.btnEvaluarEdad_Click);

            this.lblEtapa.AutoSize = true;
            this.lblEtapa.Location = new System.Drawing.Point(20, 52);
            this.lblEtapa.Text = "Etapa: pendiente";

            this.lblBase.AutoSize = true;
            this.lblBase.Location = new System.Drawing.Point(20, 92);
            this.lblBase.Text = "Número tabla:";

            this.txtBase.Location = new System.Drawing.Point(115, 89);
            this.txtBase.Size = new System.Drawing.Size(80, 20);

            this.rdbCicloWhile.AutoSize = true;
            this.rdbCicloWhile.Location = new System.Drawing.Point(20, 122);
            this.rdbCicloWhile.Text = "while";

            this.rdbCicloDoWhile.AutoSize = true;
            this.rdbCicloDoWhile.Location = new System.Drawing.Point(95, 122);
            this.rdbCicloDoWhile.Text = "do-while";

            this.rdbCicloFor.AutoSize = true;
            this.rdbCicloFor.Checked = true;
            this.rdbCicloFor.Location = new System.Drawing.Point(185, 122);
            this.rdbCicloFor.Text = "for";

            this.btnGenerarSerie.Location = new System.Drawing.Point(245, 118);
            this.btnGenerarSerie.Size = new System.Drawing.Size(110, 26);
            this.btnGenerarSerie.Text = "Generar tabla";
            this.btnGenerarSerie.Click += new System.EventHandler(this.btnGenerarSerie_Click);

            this.lstResultados.Location = new System.Drawing.Point(20, 156);
            this.lstResultados.Size = new System.Drawing.Size(335, 190);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 368);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblAnios, this.txtAnios, this.btnEvaluarEdad, this.lblEtapa,
                this.lblBase, this.txtBase, this.rdbCicloWhile, this.rdbCicloDoWhile,
                this.rdbCicloFor, this.btnGenerarSerie, this.lstResultados
            });
            this.Name = "FrmEstructuras";
            this.Text = "Prácticas de Estructuras de Control";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblAnios;
        private System.Windows.Forms.TextBox txtAnios;
        private System.Windows.Forms.Button btnEvaluarEdad;
        private System.Windows.Forms.Label lblEtapa;
        private System.Windows.Forms.Label lblBase;
        private System.Windows.Forms.TextBox txtBase;
        private System.Windows.Forms.RadioButton rdbCicloWhile;
        private System.Windows.Forms.RadioButton rdbCicloDoWhile;
        private System.Windows.Forms.RadioButton rdbCicloFor;
        private System.Windows.Forms.Button btnGenerarSerie;
        private System.Windows.Forms.ListBox lstResultados;
    }
}
