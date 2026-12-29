namespace Cataloger.Composants
{
    partial class Test
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private new void InitializeComponent()
        {
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            SuspendLayout();
            // 
            // btnPrecedent
            // 
            btnPrecedent.Appearance.BackColor = Color.FromArgb(108, 117, 125);
            btnPrecedent.Appearance.BorderColor = Color.FromArgb(108, 117, 125);
            btnPrecedent.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrecedent.Appearance.ForeColor = Color.White;
            btnPrecedent.Appearance.Options.UseBackColor = true;
            btnPrecedent.Appearance.Options.UseBorderColor = true;
            btnPrecedent.Appearance.Options.UseFont = true;
            btnPrecedent.Appearance.Options.UseForeColor = true;
            btnPrecedent.AppearanceDisabled.BackColor = Color.FromArgb(182, 186, 190);
            btnPrecedent.AppearanceDisabled.BorderColor = Color.FromArgb(182, 186, 190);
            btnPrecedent.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnPrecedent.AppearanceDisabled.Options.UseBackColor = true;
            btnPrecedent.AppearanceDisabled.Options.UseBorderColor = true;
            btnPrecedent.AppearanceDisabled.Options.UseForeColor = true;
            btnPrecedent.AppearanceHovered.BackColor = Color.FromArgb(99, 108, 115);
            btnPrecedent.AppearanceHovered.BorderColor = Color.FromArgb(99, 108, 115);
            btnPrecedent.AppearanceHovered.ForeColor = Color.White;
            btnPrecedent.AppearanceHovered.Options.UseBackColor = true;
            btnPrecedent.AppearanceHovered.Options.UseBorderColor = true;
            btnPrecedent.AppearanceHovered.Options.UseForeColor = true;
            btnPrecedent.AppearancePressed.BackColor = Color.FromArgb(92, 99, 106);
            btnPrecedent.AppearancePressed.BorderColor = Color.FromArgb(92, 99, 106);
            btnPrecedent.AppearancePressed.ForeColor = Color.White;
            btnPrecedent.AppearancePressed.Options.UseBackColor = true;
            btnPrecedent.AppearancePressed.Options.UseBorderColor = true;
            btnPrecedent.AppearancePressed.Options.UseForeColor = true;
            btnPrecedent.Location = new Point(14, 548);
            btnPrecedent.LookAndFeel.UseDefaultLookAndFeel = false;
            btnPrecedent.Margin = new Padding(3, 4, 3, 4);
            btnPrecedent.Size = new Size(145, 38);
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Location = new Point(239, 215);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(166, 23);
            labelControl1.TabIndex = 64;
            labelControl1.Text = "Composante de test";
            // 
            // Test
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelControl1);
            Margin = new Padding(7, 7, 7, 7);
            Name = "Test";
            Size = new Size(666, 528);
            Controls.SetChildIndex(btnPrecedent, 0);
            Controls.SetChildIndex(labelControl1, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
    }
}
