namespace distancier
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panelHaut = new System.Windows.Forms.Panel();
            this.panelGauche = new System.Windows.Forms.Panel();
            this.panelCentral = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            //
            // panelHaut
            //
            this.panelHaut.Location = new System.Drawing.Point(112, 12);
            this.panelHaut.Name = "panelHaut";
            this.panelHaut.Size = new System.Drawing.Size(900, 40);
            this.panelHaut.TabIndex = 0;
            //
            // panelGauche
            //
            this.panelGauche.Location = new System.Drawing.Point(12, 62);
            this.panelGauche.Name = "panelGauche";
            this.panelGauche.Size = new System.Drawing.Size(90, 400);
            this.panelGauche.TabIndex = 1;
            //
            // panelCentral
            //
            this.panelCentral.Location = new System.Drawing.Point(112, 62);
            this.panelCentral.Name = "panelCentral";
            this.panelCentral.Size = new System.Drawing.Size(900, 400);
            this.panelCentral.TabIndex = 2;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 474);
            this.Controls.Add(this.panelCentral);
            this.Controls.Add(this.panelGauche);
            this.Controls.Add(this.panelHaut);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Distancier des villes françaises (en km)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHaut;
        private System.Windows.Forms.Panel panelGauche;
        private System.Windows.Forms.Panel panelCentral;
    }
}
