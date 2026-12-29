namespace BaseWinform.Controls
{
    partial class IterateurDataCtrl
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
            btnPremier = new BtnSimpleBase();
            btnPrecedent = new BtnSimpleBase();
            btnDernier = new BtnSimpleBase();
            btnSuivant = new BtnSimpleBase();
            lblItemCourant = new DevExpress.XtraEditors.LabelControl();
            accesDirectDataCtrl = new BaseCtrl();
            SuspendLayout();
            // 
            // btnPremier
            // 
            btnPremier.Appearance.BackColor = Color.FromArgb(108, 117, 125);
            btnPremier.Appearance.BorderColor = Color.FromArgb(108, 117, 125);
            btnPremier.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPremier.Appearance.ForeColor = Color.White;
            btnPremier.Appearance.Options.UseBackColor = true;
            btnPremier.Appearance.Options.UseBorderColor = true;
            btnPremier.Appearance.Options.UseFont = true;
            btnPremier.Appearance.Options.UseForeColor = true;
            btnPremier.AppearanceDisabled.BackColor = Color.FromArgb(182, 186, 190);
            btnPremier.AppearanceDisabled.BorderColor = Color.FromArgb(182, 186, 190);
            btnPremier.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnPremier.AppearanceDisabled.Options.UseBackColor = true;
            btnPremier.AppearanceDisabled.Options.UseBorderColor = true;
            btnPremier.AppearanceDisabled.Options.UseForeColor = true;
            btnPremier.AppearanceHovered.BackColor = Color.FromArgb(99, 108, 115);
            btnPremier.AppearanceHovered.BorderColor = Color.FromArgb(99, 108, 115);
            btnPremier.AppearanceHovered.ForeColor = Color.White;
            btnPremier.AppearanceHovered.Options.UseBackColor = true;
            btnPremier.AppearanceHovered.Options.UseBorderColor = true;
            btnPremier.AppearanceHovered.Options.UseForeColor = true;
            btnPremier.AppearancePressed.BackColor = Color.FromArgb(92, 99, 106);
            btnPremier.AppearancePressed.BorderColor = Color.FromArgb(92, 99, 106);
            btnPremier.AppearancePressed.ForeColor = Color.White;
            btnPremier.AppearancePressed.Options.UseBackColor = true;
            btnPremier.AppearancePressed.Options.UseBorderColor = true;
            btnPremier.AppearancePressed.Options.UseForeColor = true;
            btnPremier.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnPremier.Location = new Point(11, 11);
            btnPremier.LookAndFeel.UseDefaultLookAndFeel = false;
            btnPremier.Name = "btnPremier";
            btnPremier.Size = new Size(51, 29);
            btnPremier.TabIndex = 0;
            btnPremier.Text = "<<";
            btnPremier.TypeBtn = TypeBtnKind.btn_secondary;
            btnPremier.Click += BtnPremier_Click;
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
            btnPrecedent.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnPrecedent.Location = new Point(69, 11);
            btnPrecedent.LookAndFeel.UseDefaultLookAndFeel = false;
            btnPrecedent.Name = "btnPrecedent";
            btnPrecedent.Size = new Size(51, 29);
            btnPrecedent.TabIndex = 1;
            btnPrecedent.Text = "<";
            btnPrecedent.TypeBtn = TypeBtnKind.btn_secondary;
            btnPrecedent.Click += BtnPrecedent_Click;
            // 
            // btnDernier
            // 
            btnDernier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDernier.Appearance.BackColor = Color.FromArgb(108, 117, 125);
            btnDernier.Appearance.BorderColor = Color.FromArgb(108, 117, 125);
            btnDernier.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDernier.Appearance.ForeColor = Color.White;
            btnDernier.Appearance.Options.UseBackColor = true;
            btnDernier.Appearance.Options.UseBorderColor = true;
            btnDernier.Appearance.Options.UseFont = true;
            btnDernier.Appearance.Options.UseForeColor = true;
            btnDernier.AppearanceDisabled.BackColor = Color.FromArgb(182, 186, 190);
            btnDernier.AppearanceDisabled.BorderColor = Color.FromArgb(182, 186, 190);
            btnDernier.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnDernier.AppearanceDisabled.Options.UseBackColor = true;
            btnDernier.AppearanceDisabled.Options.UseBorderColor = true;
            btnDernier.AppearanceDisabled.Options.UseForeColor = true;
            btnDernier.AppearanceHovered.BackColor = Color.FromArgb(99, 108, 115);
            btnDernier.AppearanceHovered.BorderColor = Color.FromArgb(99, 108, 115);
            btnDernier.AppearanceHovered.ForeColor = Color.White;
            btnDernier.AppearanceHovered.Options.UseBackColor = true;
            btnDernier.AppearanceHovered.Options.UseBorderColor = true;
            btnDernier.AppearanceHovered.Options.UseForeColor = true;
            btnDernier.AppearancePressed.BackColor = Color.FromArgb(92, 99, 106);
            btnDernier.AppearancePressed.BorderColor = Color.FromArgb(92, 99, 106);
            btnDernier.AppearancePressed.ForeColor = Color.White;
            btnDernier.AppearancePressed.Options.UseBackColor = true;
            btnDernier.AppearancePressed.Options.UseBorderColor = true;
            btnDernier.AppearancePressed.Options.UseForeColor = true;
            btnDernier.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnDernier.Location = new Point(447, 11);
            btnDernier.LookAndFeel.UseDefaultLookAndFeel = false;
            btnDernier.Name = "btnDernier";
            btnDernier.Size = new Size(51, 29);
            btnDernier.TabIndex = 3;
            btnDernier.Text = ">>";
            btnDernier.TypeBtn = TypeBtnKind.btn_secondary;
            btnDernier.Click += BtnDernier_Click;
            // 
            // btnSuivant
            // 
            btnSuivant.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSuivant.Appearance.BackColor = Color.FromArgb(108, 117, 125);
            btnSuivant.Appearance.BorderColor = Color.FromArgb(108, 117, 125);
            btnSuivant.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSuivant.Appearance.ForeColor = Color.White;
            btnSuivant.Appearance.Options.UseBackColor = true;
            btnSuivant.Appearance.Options.UseBorderColor = true;
            btnSuivant.Appearance.Options.UseFont = true;
            btnSuivant.Appearance.Options.UseForeColor = true;
            btnSuivant.AppearanceDisabled.BackColor = Color.FromArgb(182, 186, 190);
            btnSuivant.AppearanceDisabled.BorderColor = Color.FromArgb(182, 186, 190);
            btnSuivant.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnSuivant.AppearanceDisabled.Options.UseBackColor = true;
            btnSuivant.AppearanceDisabled.Options.UseBorderColor = true;
            btnSuivant.AppearanceDisabled.Options.UseForeColor = true;
            btnSuivant.AppearanceHovered.BackColor = Color.FromArgb(99, 108, 115);
            btnSuivant.AppearanceHovered.BorderColor = Color.FromArgb(99, 108, 115);
            btnSuivant.AppearanceHovered.ForeColor = Color.White;
            btnSuivant.AppearanceHovered.Options.UseBackColor = true;
            btnSuivant.AppearanceHovered.Options.UseBorderColor = true;
            btnSuivant.AppearanceHovered.Options.UseForeColor = true;
            btnSuivant.AppearancePressed.BackColor = Color.FromArgb(92, 99, 106);
            btnSuivant.AppearancePressed.BorderColor = Color.FromArgb(92, 99, 106);
            btnSuivant.AppearancePressed.ForeColor = Color.White;
            btnSuivant.AppearancePressed.Options.UseBackColor = true;
            btnSuivant.AppearancePressed.Options.UseBorderColor = true;
            btnSuivant.AppearancePressed.Options.UseForeColor = true;
            btnSuivant.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnSuivant.Location = new Point(389, 11);
            btnSuivant.LookAndFeel.UseDefaultLookAndFeel = false;
            btnSuivant.Name = "btnSuivant";
            btnSuivant.Size = new Size(51, 29);
            btnSuivant.TabIndex = 2;
            btnSuivant.Text = ">";
            btnSuivant.TypeBtn = TypeBtnKind.btn_secondary;
            btnSuivant.Click += BtnSuivant_Click;
            // 
            // lblItemCourant
            // 
            lblItemCourant.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblItemCourant.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemCourant.Appearance.Options.UseFont = true;
            lblItemCourant.Location = new Point(515, 12);
            lblItemCourant.Name = "lblItemCourant";
            lblItemCourant.Size = new Size(126, 23);
            lblItemCourant.TabIndex = 4;
            lblItemCourant.Text = "Aucun élément";
            // 
            // accesDirectDataCtrl
            // 
            accesDirectDataCtrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            accesDirectDataCtrl.Location = new Point(137, 3);
            accesDirectDataCtrl.Name = "accesDirectDataCtrl";
            accesDirectDataCtrl.Size = new Size(237, 42);
            accesDirectDataCtrl.TabIndex = 5;
            // 
            // IterateurDataCtrl
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(accesDirectDataCtrl);
            Controls.Add(lblItemCourant);
            Controls.Add(btnDernier);
            Controls.Add(btnSuivant);
            Controls.Add(btnPrecedent);
            Controls.Add(btnPremier);
            Name = "IterateurDataCtrl";
            Size = new Size(655, 47);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private BtnSimpleBase btnPremier;
        private BtnSimpleBase btnPrecedent;
        private BtnSimpleBase btnDernier;
        private BtnSimpleBase btnSuivant;
        private DevExpress.XtraEditors.LabelControl lblItemCourant;
        private BaseCtrl accesDirectDataCtrl;
    }
}
