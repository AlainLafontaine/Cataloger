namespace Cataloger.Modals
{
    partial class ChoixDBDlg
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitre = new DevExpress.XtraEditors.LabelControl();
            btnOk = new BaseWinform.Controls.BtnSimpleBase();
            btnAnnuler = new BaseWinform.Controls.BtnSimpleBase();
            lboxDB = new DevExpress.XtraEditors.ListBoxControl();
            ((System.ComponentModel.ISupportInitialize)lboxDB).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitre.Appearance.Options.UseFont = true;
            lblTitre.Location = new Point(21, 10);
            lblTitre.Margin = new Padding(2);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(347, 23);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Vous devez sélectionner une bibliotheque";
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOk.Appearance.BackColor = Color.FromArgb(13, 110, 253);
            btnOk.Appearance.BorderColor = Color.FromArgb(13, 110, 253);
            btnOk.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOk.Appearance.ForeColor = Color.White;
            btnOk.Appearance.Options.UseBackColor = true;
            btnOk.Appearance.Options.UseBorderColor = true;
            btnOk.Appearance.Options.UseFont = true;
            btnOk.Appearance.Options.UseForeColor = true;
            btnOk.AppearanceDisabled.BackColor = Color.FromArgb(134, 182, 254);
            btnOk.AppearanceDisabled.BorderColor = Color.FromArgb(134, 182, 254);
            btnOk.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnOk.AppearanceDisabled.Options.UseBackColor = true;
            btnOk.AppearanceDisabled.Options.UseBorderColor = true;
            btnOk.AppearanceDisabled.Options.UseForeColor = true;
            btnOk.AppearanceHovered.BackColor = Color.FromArgb(12, 101, 233);
            btnOk.AppearanceHovered.BorderColor = Color.FromArgb(12, 101, 233);
            btnOk.AppearanceHovered.ForeColor = Color.White;
            btnOk.AppearanceHovered.Options.UseBackColor = true;
            btnOk.AppearanceHovered.Options.UseBorderColor = true;
            btnOk.AppearanceHovered.Options.UseForeColor = true;
            btnOk.AppearancePressed.BackColor = Color.FromArgb(11, 94, 215);
            btnOk.AppearancePressed.BorderColor = Color.FromArgb(11, 94, 215);
            btnOk.AppearancePressed.ForeColor = Color.White;
            btnOk.AppearancePressed.Options.UseBackColor = true;
            btnOk.AppearancePressed.Options.UseBorderColor = true;
            btnOk.AppearancePressed.Options.UseForeColor = true;
            btnOk.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnOk.Location = new Point(625, 404);
            btnOk.LookAndFeel.UseDefaultLookAndFeel = false;
            btnOk.Margin = new Padding(2);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(106, 40);
            btnOk.TabIndex = 1;
            btnOk.Text = "Ok";
            btnOk.TypeBtn = BaseWinform.Controls.TypeBtnKind.btn_primary;
            btnOk.Click += btnOk_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAnnuler.Appearance.BackColor = Color.FromArgb(255, 193, 7);
            btnAnnuler.Appearance.BorderColor = Color.FromArgb(255, 193, 7);
            btnAnnuler.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAnnuler.Appearance.ForeColor = Color.Black;
            btnAnnuler.Appearance.Options.UseBackColor = true;
            btnAnnuler.Appearance.Options.UseBorderColor = true;
            btnAnnuler.Appearance.Options.UseFont = true;
            btnAnnuler.Appearance.Options.UseForeColor = true;
            btnAnnuler.AppearanceDisabled.BackColor = Color.FromArgb(255, 224, 131);
            btnAnnuler.AppearanceDisabled.BorderColor = Color.FromArgb(255, 224, 131);
            btnAnnuler.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnAnnuler.AppearanceDisabled.Options.UseBackColor = true;
            btnAnnuler.AppearanceDisabled.Options.UseBorderColor = true;
            btnAnnuler.AppearanceDisabled.Options.UseForeColor = true;
            btnAnnuler.AppearanceHovered.BackColor = Color.FromArgb(235, 178, 6);
            btnAnnuler.AppearanceHovered.BorderColor = Color.FromArgb(235, 178, 6);
            btnAnnuler.AppearanceHovered.ForeColor = Color.Black;
            btnAnnuler.AppearanceHovered.Options.UseBackColor = true;
            btnAnnuler.AppearanceHovered.Options.UseBorderColor = true;
            btnAnnuler.AppearanceHovered.Options.UseForeColor = true;
            btnAnnuler.AppearancePressed.BackColor = Color.FromArgb(217, 164, 6);
            btnAnnuler.AppearancePressed.BorderColor = Color.FromArgb(217, 164, 6);
            btnAnnuler.AppearancePressed.ForeColor = Color.Black;
            btnAnnuler.AppearancePressed.Options.UseBackColor = true;
            btnAnnuler.AppearancePressed.Options.UseBorderColor = true;
            btnAnnuler.AppearancePressed.Options.UseForeColor = true;
            btnAnnuler.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnAnnuler.Location = new Point(505, 404);
            btnAnnuler.LookAndFeel.UseDefaultLookAndFeel = false;
            btnAnnuler.Margin = new Padding(2);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(106, 40);
            btnAnnuler.TabIndex = 2;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.TypeBtn = BaseWinform.Controls.TypeBtnKind.btn_warning;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // lboxDB
            // 
            lboxDB.Location = new Point(21, 47);
            lboxDB.Name = "lboxDB";
            lboxDB.Size = new Size(699, 318);
            lboxDB.TabIndex = 3;
            // 
            // ChoixDBDlg
            // 
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 455);
            Controls.Add(lboxDB);
            Controls.Add(btnAnnuler);
            Controls.Add(btnOk);
            Controls.Add(lblTitre);
            Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(2);
            Name = "ChoixDBDlg";
            Text = "Choix de la bibliotheque";
            ((System.ComponentModel.ISupportInitialize)lboxDB).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTitre;
        private BaseWinform.Controls.BtnSimpleBase btnOk;
        private BaseWinform.Controls.BtnSimpleBase btnAnnuler;
        private DevExpress.XtraEditors.ListBoxControl lboxDB;
    }
}
