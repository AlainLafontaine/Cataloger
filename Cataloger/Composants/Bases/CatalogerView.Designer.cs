namespace Cataloger.Composants.Bases
{
    partial class CatalogerView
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
            btnPrecedent = new BaseWinform.Controls.BtnPrecedent();
            SuspendLayout();
            // 
            // btnPrecedent
            // 
            btnPrecedent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrecedent.Appearance.BackColor = Color.FromArgb(13, 110, 253);
            btnPrecedent.Appearance.BorderColor = Color.FromArgb(13, 110, 253);
            btnPrecedent.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrecedent.Appearance.ForeColor = Color.White;
            btnPrecedent.Appearance.Options.UseBackColor = true;
            btnPrecedent.Appearance.Options.UseBorderColor = true;
            btnPrecedent.Appearance.Options.UseFont = true;
            btnPrecedent.Appearance.Options.UseForeColor = true;
            btnPrecedent.AppearanceDisabled.BackColor = Color.FromArgb(134, 182, 254);
            btnPrecedent.AppearanceDisabled.BorderColor = Color.FromArgb(134, 182, 254);
            btnPrecedent.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnPrecedent.AppearanceDisabled.Options.UseBackColor = true;
            btnPrecedent.AppearanceDisabled.Options.UseBorderColor = true;
            btnPrecedent.AppearanceDisabled.Options.UseForeColor = true;
            btnPrecedent.AppearanceHovered.BackColor = Color.FromArgb(12, 101, 233);
            btnPrecedent.AppearanceHovered.BorderColor = Color.FromArgb(12, 101, 233);
            btnPrecedent.AppearanceHovered.ForeColor = Color.White;
            btnPrecedent.AppearanceHovered.Options.UseBackColor = true;
            btnPrecedent.AppearanceHovered.Options.UseBorderColor = true;
            btnPrecedent.AppearanceHovered.Options.UseForeColor = true;
            btnPrecedent.AppearancePressed.BackColor = Color.FromArgb(11, 94, 215);
            btnPrecedent.AppearancePressed.BorderColor = Color.FromArgb(11, 94, 215);
            btnPrecedent.AppearancePressed.ForeColor = Color.White;
            btnPrecedent.AppearancePressed.Options.UseBackColor = true;
            btnPrecedent.AppearancePressed.Options.UseBorderColor = true;
            btnPrecedent.AppearancePressed.Options.UseForeColor = true;
            btnPrecedent.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnPrecedent.Location = new Point(16, 632);
            btnPrecedent.LookAndFeel.UseDefaultLookAndFeel = false;
            btnPrecedent.Margin = new Padding(4, 5, 4, 5);
            btnPrecedent.Name = "btnPrecedent";
            btnPrecedent.NavigationService = null;
            btnPrecedent.Size = new Size(169, 44);
            btnPrecedent.TabIndex = 63;
            btnPrecedent.Text = "<< Précédent";
            btnPrecedent.TypeBtn = BaseWinform.Controls.TypeBtnKind.btn_primary;
            btnPrecedent.Visible = false;
            // 
            // ImaComposante
            // 
            Appearance.BackColor = SystemColors.Control;
            Appearance.Options.UseBackColor = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnPrecedent);
            Margin = new Padding(8);
            Name = "ImaComposante";
            Size = new Size(1436, 690);
            Load += ImaComposante_Load;
            ResumeLayout(false);
        }

        #endregion

        protected BaseWinform.Controls.BtnPrecedent btnPrecedent;
    }
}
