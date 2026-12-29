namespace Cataloger.Composants
{
    partial class LibraryMngr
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
            category = new Cataloger.Composants.Category();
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
            btnPrecedent.LookAndFeel.UseDefaultLookAndFeel = false;
            // 
            // category
            // 
            category.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            category.Location = new Point(729, 3);
            category.Name = "category";
            category.NavigationService = null;
            category.Size = new Size(215, 561);
            category.TabIndex = 64;
            // 
            // LibraryMngr
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(category);
            Name = "LibraryMngr";
            Size = new Size(947, 567);
            Controls.SetChildIndex(btnPrecedent, 0);
            Controls.SetChildIndex(category, 0);
            ResumeLayout(false);
        }

        private Category category;
    }
}
