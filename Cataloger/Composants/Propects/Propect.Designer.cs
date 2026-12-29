namespace Cataloger.Composants
{
    partial class Propect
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

        private new void InitializeComponent()
        {
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            SuspendLayout();
            // 
            // aideResolutionErreur
            // 
            aideResolutionErreur.Appearance.BackColor = Color.Salmon;
            aideResolutionErreur.Appearance.Options.UseBackColor = true;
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
            btnPrecedent.LookAndFeel.UseDefaultLookAndFeel = false;
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Location = new Point(488, 191);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(63, 23);
            labelControl1.TabIndex = 64;
            labelControl1.Text = "Propect";
            // 
            // Propect
            // 
            Appearance.BackColor = SystemColors.Control;
            Appearance.Options.UseBackColor = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelControl1);
            Name = "Propect";
            Size = new Size(1007, 536);
            Controls.SetChildIndex(btnPrecedent, 0);
            Controls.SetChildIndex(labelControl1, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        private DevExpress.XtraEditors.LabelControl labelControl1;
    }
}
