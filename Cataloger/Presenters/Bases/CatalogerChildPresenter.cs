using BaseWinform.Controls;
using BaseWinform.Interfaces;
using BaseWinform.Presenters;
using Cataloger.Composants.InterfacesViews;

namespace Cataloger.Presenters.Bases
{
    public class CatalogerChildPresenter<I> : ChildPresenter<I>, ICatalogerChildPresenter, IChildPresenter where I : ICatalogerChildView
    {
        // --- Propriétés publiques 
        public new dynamic Parent
        {
            get => (base._parent != null) ? base._parent : throw new NotImplementedException();
        }

        public bool ResolutionErreurEstAffiche { get => Parent.Composante!.ResolutionErreurEstAffiche; }


        // --- Déclaration variable membre protected
        protected const string btnPrecedentId = "PrecedentId";
        protected const string btnEnregistrerId = "EnregistrerId";
        protected const string btnSupprimerId = "SupprimerId";
        protected const string btnAnnulerId = "AnnulerId";

        /// <summary>
        /// Constructeur de la classe
        /// </summary>
        public CatalogerChildPresenter() { }

        public void ConfigBtnAction(PositionBouton position, OptionBouton optionBouton) =>
                        Parent.ConfigBtnAction(position, optionBouton);

        public void BtnActionDisponible(bool disponible, string[] identifiants) =>
                        Parent.BtnActionDisponible(disponible, identifiants);

        public void BtnActionVisible(bool visible, bool disponible, string[] identifiants) =>
                        Parent.BtnActionVisible(visible, disponible, identifiants);

        public void PerformClick(string identifiant) => Parent.PerformClick(identifiant);

        public void AfficheResolutionErreur(IEnumerable<ResolutionErreurInfo> erreurs) => Parent.Composante!.AfficheResolutionErreur(erreurs);

        public void CacherResolutionErreur() => Parent.Composante!.CacherResolutionErreur();

        public void FermerAideResolutionErreur() => Parent.Composante!.FermerAideResolutionErreur();
    }
}
