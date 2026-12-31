namespace Cataloger.Composants.LibrariesMngr
{
    partial class LibraryMngr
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
        private void InitializeComponent()
        {
            lblDBFilePath = new DevExpress.XtraEditors.LabelControl();
            tboxDBFilename = new DevExpress.XtraEditors.TextEdit();
            btnDatabaseBrowser = new BaseWinform.Controls.BtnSimpleBase();
            btnDatabaseLocate = new BaseWinform.Controls.BtnSimpleBase();
            lblDescription = new DevExpress.XtraEditors.LabelControl();
            memoDescription = new DevExpress.XtraEditors.MemoEdit();
            lblInformation = new DevExpress.XtraEditors.LabelControl();
            lblCreationDate = new DevExpress.XtraEditors.LabelControl();
            separatorControl1 = new DevExpress.XtraEditors.SeparatorControl();
            lblModifiedData = new DevExpress.XtraEditors.LabelControl();
            lblValCreationDate = new DevExpress.XtraEditors.LabelControl();
            lvlValModifiedDate = new DevExpress.XtraEditors.LabelControl();
            lblValNbVideo = new DevExpress.XtraEditors.LabelControl();
            lblNbVideo = new DevExpress.XtraEditors.LabelControl();
            lblValNbPhoto = new DevExpress.XtraEditors.LabelControl();
            lblNbPhoto = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            lblNbCategory = new DevExpress.XtraEditors.LabelControl();
            btnNewDB = new BaseWinform.Controls.BtnSimpleBase();
            ((System.ComponentModel.ISupportInitialize)tboxDBFilename.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoDescription.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)separatorControl1).BeginInit();
            SuspendLayout();
            // 
            // aideResolutionErreur
            // 
            aideResolutionErreur.Appearance.BackColor = Color.Salmon;
            aideResolutionErreur.Appearance.Options.UseBackColor = true;
            // 
            // btnPrecedent
            // 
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
            btnPrecedent.LookAndFeel.UseDefaultLookAndFeel = false;
            // 
            // lblDBFilePath
            // 
            lblDBFilePath.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDBFilePath.Appearance.Options.UseFont = true;
            lblDBFilePath.Location = new Point(16, 21);
            lblDBFilePath.Name = "lblDBFilePath";
            lblDBFilePath.Size = new Size(150, 23);
            lblDBFilePath.TabIndex = 64;
            lblDBFilePath.Text = "Base de données:";
            // 
            // tboxDBFilename
            // 
            tboxDBFilename.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tboxDBFilename.Location = new Point(172, 18);
            tboxDBFilename.Name = "tboxDBFilename";
            tboxDBFilename.Properties.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tboxDBFilename.Properties.Appearance.Options.UseFont = true;
            tboxDBFilename.Properties.ReadOnly = true;
            tboxDBFilename.Size = new Size(1250, 30);
            tboxDBFilename.TabIndex = 65;
            // 
            // btnDatabaseBrowser
            // 
            btnDatabaseBrowser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDatabaseBrowser.Appearance.BackColor = Color.FromArgb(108, 117, 125);
            btnDatabaseBrowser.Appearance.BorderColor = Color.FromArgb(108, 117, 125);
            btnDatabaseBrowser.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDatabaseBrowser.Appearance.ForeColor = Color.White;
            btnDatabaseBrowser.Appearance.Options.UseBackColor = true;
            btnDatabaseBrowser.Appearance.Options.UseBorderColor = true;
            btnDatabaseBrowser.Appearance.Options.UseFont = true;
            btnDatabaseBrowser.Appearance.Options.UseForeColor = true;
            btnDatabaseBrowser.AppearanceDisabled.BackColor = Color.FromArgb(182, 186, 190);
            btnDatabaseBrowser.AppearanceDisabled.BorderColor = Color.FromArgb(182, 186, 190);
            btnDatabaseBrowser.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnDatabaseBrowser.AppearanceDisabled.Options.UseBackColor = true;
            btnDatabaseBrowser.AppearanceDisabled.Options.UseBorderColor = true;
            btnDatabaseBrowser.AppearanceDisabled.Options.UseForeColor = true;
            btnDatabaseBrowser.AppearanceHovered.BackColor = Color.FromArgb(99, 108, 115);
            btnDatabaseBrowser.AppearanceHovered.BorderColor = Color.FromArgb(99, 108, 115);
            btnDatabaseBrowser.AppearanceHovered.ForeColor = Color.White;
            btnDatabaseBrowser.AppearanceHovered.Options.UseBackColor = true;
            btnDatabaseBrowser.AppearanceHovered.Options.UseBorderColor = true;
            btnDatabaseBrowser.AppearanceHovered.Options.UseForeColor = true;
            btnDatabaseBrowser.AppearancePressed.BackColor = Color.FromArgb(92, 99, 106);
            btnDatabaseBrowser.AppearancePressed.BorderColor = Color.FromArgb(92, 99, 106);
            btnDatabaseBrowser.AppearancePressed.ForeColor = Color.White;
            btnDatabaseBrowser.AppearancePressed.Options.UseBackColor = true;
            btnDatabaseBrowser.AppearancePressed.Options.UseBorderColor = true;
            btnDatabaseBrowser.AppearancePressed.Options.UseForeColor = true;
            btnDatabaseBrowser.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnDatabaseBrowser.Location = new Point(1148, 57);
            btnDatabaseBrowser.LookAndFeel.UseDefaultLookAndFeel = false;
            btnDatabaseBrowser.Name = "btnDatabaseBrowser";
            btnDatabaseBrowser.Size = new Size(134, 44);
            btnDatabaseBrowser.TabIndex = 66;
            btnDatabaseBrowser.Text = "Sélectionner...";
            btnDatabaseBrowser.TypeBtn = BaseWinform.Controls.TypeBtnKind.btn_secondary;
            btnDatabaseBrowser.Click += btnDatabaseBrowser_Click;
            // 
            // btnDatabaseLocate
            // 
            btnDatabaseLocate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDatabaseLocate.Appearance.BackColor = Color.FromArgb(25, 135, 84);
            btnDatabaseLocate.Appearance.BorderColor = Color.FromArgb(25, 135, 84);
            btnDatabaseLocate.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDatabaseLocate.Appearance.ForeColor = Color.White;
            btnDatabaseLocate.Appearance.Options.UseBackColor = true;
            btnDatabaseLocate.Appearance.Options.UseBorderColor = true;
            btnDatabaseLocate.Appearance.Options.UseFont = true;
            btnDatabaseLocate.Appearance.Options.UseForeColor = true;
            btnDatabaseLocate.AppearanceDisabled.BackColor = Color.FromArgb(140, 195, 170);
            btnDatabaseLocate.AppearanceDisabled.BorderColor = Color.FromArgb(140, 195, 170);
            btnDatabaseLocate.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnDatabaseLocate.AppearanceDisabled.Options.UseBackColor = true;
            btnDatabaseLocate.AppearanceDisabled.Options.UseBorderColor = true;
            btnDatabaseLocate.AppearanceDisabled.Options.UseForeColor = true;
            btnDatabaseLocate.AppearanceHovered.BackColor = Color.FromArgb(23, 124, 77);
            btnDatabaseLocate.AppearanceHovered.BorderColor = Color.FromArgb(23, 124, 77);
            btnDatabaseLocate.AppearanceHovered.ForeColor = Color.White;
            btnDatabaseLocate.AppearanceHovered.Options.UseBackColor = true;
            btnDatabaseLocate.AppearanceHovered.Options.UseBorderColor = true;
            btnDatabaseLocate.AppearanceHovered.Options.UseForeColor = true;
            btnDatabaseLocate.AppearancePressed.BackColor = Color.FromArgb(21, 115, 71);
            btnDatabaseLocate.AppearancePressed.BorderColor = Color.FromArgb(21, 115, 71);
            btnDatabaseLocate.AppearancePressed.ForeColor = Color.White;
            btnDatabaseLocate.AppearancePressed.Options.UseBackColor = true;
            btnDatabaseLocate.AppearancePressed.Options.UseBorderColor = true;
            btnDatabaseLocate.AppearancePressed.Options.UseForeColor = true;
            btnDatabaseLocate.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnDatabaseLocate.Location = new Point(1288, 57);
            btnDatabaseLocate.LookAndFeel.UseDefaultLookAndFeel = false;
            btnDatabaseLocate.Name = "btnDatabaseLocate";
            btnDatabaseLocate.Size = new Size(134, 44);
            btnDatabaseLocate.TabIndex = 67;
            btnDatabaseLocate.Text = "Localiser...";
            btnDatabaseLocate.TypeBtn = BaseWinform.Controls.TypeBtnKind.btn_success;
            btnDatabaseLocate.Click += btnDatabaseLocate_Click;
            // 
            // lblDescription
            // 
            lblDescription.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.Appearance.Options.UseFont = true;
            lblDescription.Location = new Point(16, 134);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(93, 23);
            lblDescription.TabIndex = 68;
            lblDescription.Text = "Description";
            // 
            // memoDescription
            // 
            memoDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            memoDescription.Location = new Point(16, 163);
            memoDescription.Name = "memoDescription";
            memoDescription.Properties.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            memoDescription.Properties.Appearance.Options.UseFont = true;
            memoDescription.Size = new Size(1406, 111);
            memoDescription.TabIndex = 69;
            // 
            // lblInformation
            // 
            lblInformation.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInformation.Appearance.Options.UseFont = true;
            lblInformation.Location = new Point(16, 306);
            lblInformation.Name = "lblInformation";
            lblInformation.Size = new Size(98, 23);
            lblInformation.TabIndex = 70;
            lblInformation.Text = "Information";
            // 
            // lblCreationDate
            // 
            lblCreationDate.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCreationDate.Appearance.Options.UseFont = true;
            lblCreationDate.Location = new Point(16, 348);
            lblCreationDate.Name = "lblCreationDate";
            lblCreationDate.Size = new Size(146, 23);
            lblCreationDate.TabIndex = 71;
            lblCreationDate.Text = "Date de création:";
            // 
            // separatorControl1
            // 
            separatorControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            separatorControl1.Location = new Point(16, 329);
            separatorControl1.Margin = new Padding(0, 0, 0, 8);
            separatorControl1.Name = "separatorControl1";
            separatorControl1.Padding = new Padding(0);
            separatorControl1.Size = new Size(1406, 8);
            separatorControl1.TabIndex = 72;
            // 
            // lblModifiedData
            // 
            lblModifiedData.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblModifiedData.Appearance.Options.UseFont = true;
            lblModifiedData.Location = new Point(16, 377);
            lblModifiedData.Name = "lblModifiedData";
            lblModifiedData.Size = new Size(180, 23);
            lblModifiedData.TabIndex = 73;
            lblModifiedData.Text = "Date de modification:";
            // 
            // lblValCreationDate
            // 
            lblValCreationDate.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblValCreationDate.Appearance.Options.UseFont = true;
            lblValCreationDate.Location = new Point(168, 348);
            lblValCreationDate.Name = "lblValCreationDate";
            lblValCreationDate.Size = new Size(14, 23);
            lblValCreationDate.TabIndex = 74;
            lblValCreationDate.Text = "#";
            // 
            // lvlValModifiedDate
            // 
            lvlValModifiedDate.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lvlValModifiedDate.Appearance.Options.UseFont = true;
            lvlValModifiedDate.Location = new Point(202, 377);
            lvlValModifiedDate.Name = "lvlValModifiedDate";
            lvlValModifiedDate.Size = new Size(14, 23);
            lvlValModifiedDate.TabIndex = 75;
            lvlValModifiedDate.Text = "#";
            // 
            // lblValNbVideo
            // 
            lblValNbVideo.Anchor = AnchorStyles.Top;
            lblValNbVideo.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblValNbVideo.Appearance.Options.UseFont = true;
            lblValNbVideo.Location = new Point(747, 348);
            lblValNbVideo.Name = "lblValNbVideo";
            lblValNbVideo.Size = new Size(10, 23);
            lblValNbVideo.TabIndex = 77;
            lblValNbVideo.Text = "0";
            // 
            // lblNbVideo
            // 
            lblNbVideo.Anchor = AnchorStyles.Top;
            lblNbVideo.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNbVideo.Appearance.Options.UseFont = true;
            lblNbVideo.Location = new Point(679, 348);
            lblNbVideo.Name = "lblNbVideo";
            lblNbVideo.Size = new Size(61, 23);
            lblNbVideo.TabIndex = 76;
            lblNbVideo.Text = "Vidéos:";
            // 
            // lblValNbPhoto
            // 
            lblValNbPhoto.Anchor = AnchorStyles.Top;
            lblValNbPhoto.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblValNbPhoto.Appearance.Options.UseFont = true;
            lblValNbPhoto.Location = new Point(747, 377);
            lblValNbPhoto.Name = "lblValNbPhoto";
            lblValNbPhoto.Size = new Size(10, 23);
            lblValNbPhoto.TabIndex = 79;
            lblValNbPhoto.Text = "0";
            // 
            // lblNbPhoto
            // 
            lblNbPhoto.Anchor = AnchorStyles.Top;
            lblNbPhoto.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNbPhoto.Appearance.Options.UseFont = true;
            lblNbPhoto.Location = new Point(679, 377);
            lblNbPhoto.Name = "lblNbPhoto";
            lblNbPhoto.Size = new Size(62, 23);
            lblNbPhoto.TabIndex = 78;
            lblNbPhoto.Text = "Photos:";
            // 
            // labelControl1
            // 
            labelControl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelControl1.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Location = new Point(1392, 348);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(10, 23);
            labelControl1.TabIndex = 81;
            labelControl1.Text = "0";
            // 
            // lblNbCategory
            // 
            lblNbCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNbCategory.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNbCategory.Appearance.Options.UseFont = true;
            lblNbCategory.Location = new Point(1288, 348);
            lblNbCategory.Name = "lblNbCategory";
            lblNbCategory.Size = new Size(94, 23);
            lblNbCategory.TabIndex = 80;
            lblNbCategory.Text = "Catégories:";
            // 
            // btnNewDB
            // 
            btnNewDB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewDB.Appearance.BackColor = Color.FromArgb(108, 117, 125);
            btnNewDB.Appearance.BorderColor = Color.FromArgb(108, 117, 125);
            btnNewDB.Appearance.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNewDB.Appearance.ForeColor = Color.White;
            btnNewDB.Appearance.Options.UseBackColor = true;
            btnNewDB.Appearance.Options.UseBorderColor = true;
            btnNewDB.Appearance.Options.UseFont = true;
            btnNewDB.Appearance.Options.UseForeColor = true;
            btnNewDB.AppearanceDisabled.BackColor = Color.FromArgb(182, 186, 190);
            btnNewDB.AppearanceDisabled.BorderColor = Color.FromArgb(182, 186, 190);
            btnNewDB.AppearanceDisabled.ForeColor = Color.FromArgb(128, 128, 128);
            btnNewDB.AppearanceDisabled.Options.UseBackColor = true;
            btnNewDB.AppearanceDisabled.Options.UseBorderColor = true;
            btnNewDB.AppearanceDisabled.Options.UseForeColor = true;
            btnNewDB.AppearanceHovered.BackColor = Color.FromArgb(99, 108, 115);
            btnNewDB.AppearanceHovered.BorderColor = Color.FromArgb(99, 108, 115);
            btnNewDB.AppearanceHovered.ForeColor = Color.White;
            btnNewDB.AppearanceHovered.Options.UseBackColor = true;
            btnNewDB.AppearanceHovered.Options.UseBorderColor = true;
            btnNewDB.AppearanceHovered.Options.UseForeColor = true;
            btnNewDB.AppearancePressed.BackColor = Color.FromArgb(92, 99, 106);
            btnNewDB.AppearancePressed.BorderColor = Color.FromArgb(92, 99, 106);
            btnNewDB.AppearancePressed.ForeColor = Color.White;
            btnNewDB.AppearancePressed.Options.UseBackColor = true;
            btnNewDB.AppearancePressed.Options.UseBorderColor = true;
            btnNewDB.AppearancePressed.Options.UseForeColor = true;
            btnNewDB.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            btnNewDB.Location = new Point(1008, 57);
            btnNewDB.LookAndFeel.UseDefaultLookAndFeel = false;
            btnNewDB.Name = "btnNewDB";
            btnNewDB.Size = new Size(134, 44);
            btnNewDB.TabIndex = 82;
            btnNewDB.Text = "Nouveau...";
            btnNewDB.TypeBtn = BaseWinform.Controls.TypeBtnKind.btn_secondary;
            btnNewDB.Click += btnNewDB_Click;
            // 
            // LibraryMngr
            // 
            Appearance.BackColor = SystemColors.Control;
            Appearance.Options.UseBackColor = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnNewDB);
            Controls.Add(labelControl1);
            Controls.Add(lblNbCategory);
            Controls.Add(lblValNbPhoto);
            Controls.Add(lblNbPhoto);
            Controls.Add(lblValNbVideo);
            Controls.Add(lblNbVideo);
            Controls.Add(lvlValModifiedDate);
            Controls.Add(lblValCreationDate);
            Controls.Add(lblModifiedData);
            Controls.Add(separatorControl1);
            Controls.Add(lblCreationDate);
            Controls.Add(lblInformation);
            Controls.Add(memoDescription);
            Controls.Add(lblDescription);
            Controls.Add(btnDatabaseLocate);
            Controls.Add(btnDatabaseBrowser);
            Controls.Add(tboxDBFilename);
            Controls.Add(lblDBFilePath);
            Name = "LibraryMngr";
            Controls.SetChildIndex(btnPrecedent, 0);
            Controls.SetChildIndex(lblDBFilePath, 0);
            Controls.SetChildIndex(tboxDBFilename, 0);
            Controls.SetChildIndex(btnDatabaseBrowser, 0);
            Controls.SetChildIndex(btnDatabaseLocate, 0);
            Controls.SetChildIndex(lblDescription, 0);
            Controls.SetChildIndex(memoDescription, 0);
            Controls.SetChildIndex(lblInformation, 0);
            Controls.SetChildIndex(lblCreationDate, 0);
            Controls.SetChildIndex(separatorControl1, 0);
            Controls.SetChildIndex(lblModifiedData, 0);
            Controls.SetChildIndex(lblValCreationDate, 0);
            Controls.SetChildIndex(lvlValModifiedDate, 0);
            Controls.SetChildIndex(lblNbVideo, 0);
            Controls.SetChildIndex(lblValNbVideo, 0);
            Controls.SetChildIndex(lblNbPhoto, 0);
            Controls.SetChildIndex(lblValNbPhoto, 0);
            Controls.SetChildIndex(lblNbCategory, 0);
            Controls.SetChildIndex(labelControl1, 0);
            Controls.SetChildIndex(btnNewDB, 0);
            ((System.ComponentModel.ISupportInitialize)tboxDBFilename.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoDescription.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)separatorControl1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblDBFilePath;
        private DevExpress.XtraEditors.TextEdit tboxDBFilename;
        private BaseWinform.Controls.BtnSimpleBase btnDatabaseBrowser;
        private BaseWinform.Controls.BtnSimpleBase btnDatabaseLocate;
        private DevExpress.XtraEditors.LabelControl lblDescription;
        private DevExpress.XtraEditors.MemoEdit memoDescription;
        private DevExpress.XtraEditors.LabelControl lblInformation;
        private DevExpress.XtraEditors.LabelControl lblCreationDate;
        private DevExpress.XtraEditors.SeparatorControl separatorControl1;
        private DevExpress.XtraEditors.LabelControl lblModifiedData;
        private DevExpress.XtraEditors.LabelControl lblValCreationDate;
        private DevExpress.XtraEditors.LabelControl lvlValModifiedDate;
        private DevExpress.XtraEditors.LabelControl lblValNbVideo;
        private DevExpress.XtraEditors.LabelControl lblNbVideo;
        private DevExpress.XtraEditors.LabelControl lblValNbPhoto;
        private DevExpress.XtraEditors.LabelControl lblNbPhoto;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl lblNbCategory;
        private BaseWinform.Controls.BtnSimpleBase btnNewDB;
    }
}
