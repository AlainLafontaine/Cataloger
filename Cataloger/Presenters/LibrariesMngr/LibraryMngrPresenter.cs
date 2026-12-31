using BaseWinform.Attributes;
using BaseWinform.Controls;
using Cataloger.Composants.InterfacesViews;
using Cataloger.Presenters.Bases;

namespace Cataloger.Presenters.LibrariesMngr
{
    [PresenterURL("libraries-manager")]
    public class LibraryMngrPresenter : CatalogerPresenter<ILibraryMngrView>
    {
        public LibraryMngrPresenter(
            ILibraryMngrView view
        ) : base(view)
        {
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

        }

        private void HandleNewDatabase(object? sender, EventArgs e)
        {

        }

        private void HandleSelecDatabase(object? sender, EventArgs e)
        {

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
    }
}
