namespace miPrimeraApp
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.btnMostrarSaludo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMostrarSaludo
            // 
            this.btnMostrarSaludo.Location = new System.Drawing.Point(290, 180);
            this.btnMostrarSaludo.Name = "btnMostrarSaludo";
            this.btnMostrarSaludo.Size = new System.Drawing.Size(180, 42);
            this.btnMostrarSaludo.TabIndex = 0;
            this.btnMostrarSaludo.Text = "Mostrar Saludo";
            this.btnMostrarSaludo.UseVisualStyleBackColor = true;
            this.btnMostrarSaludo.Click += new System.EventHandler(this.btnMostrarSaludo_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 420);
            this.Controls.Add(this.btnMostrarSaludo);
            this.Name = "Form1";
            this.Text = "Saludo Inicial";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnMostrarSaludo;
    }
}
