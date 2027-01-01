using System.IO;
using BaseWinform.Attributes;
using BaseWinform.Controls;
using Cataloger.Composants.InterfacesViews;
using Cataloger.Core.Entities.DBManagers.Dto;
using Cataloger.Modals;
using Cataloger.Presenters.Bases;
using Cataloger.Services;
using Zzz.App.Service.Core;

namespace Cataloger.Presenters.LibrariesMngr
{
    [PresenterURL("libraries-manager")]
    public class LibraryMngrPresenter : CatalogerPresenter<ILibraryMngrView>
    {
        private readonly DataSharedService dataSharedService;
        private readonly DBManagerService dBManagerService;

        public LibraryMngrPresenter(
            ILibraryMngrView view,
            DataSharedService dataSharedService,
            DBManagerService dBManagerService
        ) : base(view)
        {
            this.dataSharedService = dataSharedService;
            this.dBManagerService = dBManagerService;
        }

        public override void InitPresenter(object? sender, EventArgs? e)
        {
            base.InitPresenter(sender, e);

            // Configuration des boutons
            ConfigBtnAction(PositionBouton.Position1, new OptionBouton()
            {
                Identifiant = btnEnregistrerId,
                TypeBouton = TypeBouton.Simple,
                TypeBtnKind = TypeBtnKind.btn_primary,
                Text = "Enregistrer",

                SimpleBase_Click = BtnSave_Click
            });

            ConfigBtnAction(PositionBouton.Position2, new OptionBouton()
            {
                Identifiant = btnAnnulerId,
                TypeBouton = TypeBouton.Simple,
                TypeBtnKind = TypeBtnKind.btn_warning,
                Text = "Annuler",

                SimpleBase_Click = BtnAnnuler_Click
            });

            BtnActionVisible(true, false, [btnEnregistrerId, btnAnnulerId]);

            Composante!.OnNewDataBase += HandleNewDatabase;
            Composante.OnSelectDataBase += HandleSelecDatabase;
            Composante.OnLocateDataBase += HandleLocateDataBase;
        }

        public override void ReleasePresenter()
        {
            Composante!.OnNewDataBase -= HandleNewDatabase;
            Composante.OnSelectDataBase -= HandleSelecDatabase;
            Composante.OnLocateDataBase -= HandleLocateDataBase;

            base.ReleasePresenter();
        }

        public override void MajEtatControl()
        {
            base.MajEtatControl();

            BtnActionDisponible(IsDirty, [btnEnregistrerId, btnAnnulerId]);

            bool enable = dataSharedService.DBManagers!.Count() > 1;

            Composante!.ChoixDatabaseEnable = enable;
        }

        private void HandleNewDatabase(object? sender, EventArgs e)
        {
            string? dataSource = GetNewFilename((Control)sender!);

            if (dataSource is not null)
            {
                dBManagerService.NewDataBase(dataSource, false);
            }
        }

        private void HandleSelecDatabase(object? sender, EventArgs e)
        {
            if (dataSharedService.DBManagers is null) return;

            ChoixDBDlg dlg = new();

            dlg.RemplirListe(dataSharedService.DBManagers);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                DBManagerDto? reponse = dlg.ObtenirReponse();

                if (reponse != null)
                {
                    
                }
            }
        }

        private void HandleLocateDataBase(object? sender, EventArgs e)
        {

        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
        }

        private void BtnAnnuler_Click(object? sender, EventArgs e)
        {
        }

        /// <summary>
        /// Affiche la boîte de dialogue Windows pour choisir le nom d'un fichier à créer.
        /// </summary>
        /// <returns>Le chemin complet du fichier, ou null si l'utilisateur annule.</returns>
        private string? GetNewFilename(
            IWin32Window owner,
            string titre = "Nouveau base de donnee",
            string filtre = "Fichiers SQLite (*.sqlite)|*.sqlite|Tous les fichiers (*.*)|*.*",
            string extensionDefaut = "sqlite",
            string nomDefaut = "NouvelleDB",
            string? dossierInitial = null)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = titre;
                dlg.Filter = filtre;
                dlg.DefaultExt = extensionDefaut;
                dlg.AddExtension = true;
                dlg.FileName = nomDefaut;
                dlg.InitialDirectory = dossierInitial
                    ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                dlg.OverwritePrompt = true;   // Confirmation si le fichier existe déjà
                dlg.CheckPathExists = true;   // Le dossier doit exister
                dlg.RestoreDirectory = true;  // Ne modifie pas le dossier courant de l'application

                return dlg.ShowDialog(owner) == DialogResult.OK ? dlg.FileName : null;
            }
        }
    }
}
