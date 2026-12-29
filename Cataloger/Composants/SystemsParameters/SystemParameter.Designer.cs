namespace Cataloger.Composants
{
    partial class SystemParameter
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
            lbl_SkinStyle = new DevExpress.XtraEditors.LabelControl();
            cbboxSkinStyle = new DevExpress.XtraEditors.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)cbboxSkinStyle.Properties).BeginInit();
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
            // lbl_SkinStyle
            // 
            lbl_SkinStyle.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_SkinStyle.Appearance.Options.UseFont = true;
            lbl_SkinStyle.Location = new Point(21, 24);
            lbl_SkinStyle.Name = "lbl_SkinStyle";
            lbl_SkinStyle.Size = new Size(196, 23);
            lbl_SkinStyle.TabIndex = 64;
            lbl_SkinStyle.Text = "Thême de l'application:";
            // 
            // cbboxSkinStyle
            // 
            cbboxSkinStyle.Location = new Point(232, 21);
            cbboxSkinStyle.Name = "cbboxSkinStyle";
            cbboxSkinStyle.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            cbboxSkinStyle.Properties.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbboxSkinStyle.Properties.Appearance.Options.UseFont = true;
            cbboxSkinStyle.Properties.AppearanceDropDown.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbboxSkinStyle.Properties.AppearanceDropDown.Options.UseFont = true;
            cbboxSkinStyle.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cbboxSkinStyle.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cbboxSkinStyle.Size = new Size(356, 30);
            cbboxSkinStyle.TabIndex = 65;
            cbboxSkinStyle.SelectedIndexChanged += cbboxSkinStyle_SelectedIndexChanged;
            // 
            // SystemParameter
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cbboxSkinStyle);
            Controls.Add(lbl_SkinStyle);
            Margin = new Padding(7);
            Name = "SystemParameter";
            Size = new Size(687, 530);
            Controls.SetChildIndex(btnPrecedent, 0);
            Controls.SetChildIndex(lbl_SkinStyle, 0);
            Controls.SetChildIndex(cbboxSkinStyle, 0);
            ((System.ComponentModel.ISupportInitialize)cbboxSkinStyle.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lbl_SkinStyle;
        private DevExpress.XtraEditors.ComboBoxEdit cbboxSkinStyle;
    }
}
