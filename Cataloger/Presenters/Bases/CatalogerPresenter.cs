using System.Data;
using BaseWinform.Controls;
using BaseWinform.EventsArgs;
using BaseWinform.Presenters;
using Cataloger.Composants.Bases;
using Cataloger.Composants.InterfacesViews;

namespace Cataloger.Presenters.Bases
{
    public enum TypeBouton
    {
        Simple, Navigation, Precedent, BackToTheFutur, BackTo,
        Precedent1,
        Annuller
    }

    public enum PositionBouton
    {
        Position1, Position2, Position3, Position4, Precedent
    }

    public class OptionBouton
    {
        //------------------------------------------------------------
        // Propriétés
        //------------------------------------------------------------

        // Obligatoire
        // L'alias du bouton
        public string Identifiant { get; set; } = string.Empty;

        // Obligatoire
        // Le type de bouton (Simple, Navigation ou Precedent)
        public TypeBouton TypeBouton { get; set; }

        // Obligatoire
        // Le genre de bouton (style bootscrap)
        public TypeBtnKind TypeBtnKind { set; get; }

        // Obligatoire
        // L'étiquette sur le bouton
        public string Text { set; get; } = string.Empty;

        // Ces options sont dépendantes du type de bouton
        // Type de bouton Navigation
        public string? NavigationURL { set; get; }

        // Type de bouton Navigation
        public bool? NavigationPermetPrecedent { set; get; }

        // Type de bouton Navigation et Precedent
        public bool? IgnoreGuardSiDirty { set; get; }

        // Type de bouton BackToTheFutur et BackTo
        public Type? BackTo_TypeComposante { set; get; }

        //------------------------------------------------------------
        // Évênements
        //------------------------------------------------------------

        // Type de bouton Simple
        public EventHandler? SimpleBase_Click { get; set; }

        // Type de bouton Navigation ou Precedent
        public EventHandler<TransfertDataEventArgs>? NavOuPrec_TransfertData { get; set; }

        // Type de bouton Navigation
        public EventHandler<WinformURLEventArgs>? Navigation_ObtenirWinformURL { get; set; }

        // Type de bouton Precedent
        public EventHandler<AutoriserPrecedentEventArgs>? Precedent_AutoriserPrecedent { get; set; }

        // Type de bouton BackToTheFutur et BackTo
        public EventHandler<BackTo_EventArgs>? BackTo_ObtenirComposanteType { get; set; }
        public EventHandler<AutoriserActionEventArgs>? BackTo_AutoriserAction { get; set; }
    }


    public class CatalogerPresenter<I> : BasePresenter<I>, ICatalogerPresenter where I : ICatalogerView
    {
        protected const string btnPrecedentId = "PrecedentId";
        protected const string btnEnregistrerId = "EnregistrerId";
        protected const string btnSupprimerId = "SupprimerId";
        protected const string btnAnnulerId = "AnnulerId";

        protected Dictionary<string, (BtnSimpleBase btn, OptionBouton? option)> dicBtnAction = new Dictionary<string, (BtnSimpleBase btn, OptionBouton? option)>();

        public CatalogerPresenter(I view)
        : base(view)
        {
        }

        public override void ReleasePresenter()
        {
            foreach (var tuplet in dicBtnAction.Values)
            {
                BtnSimpleBase btnSimpleBase = tuplet.btn;

                if (tuplet.option != null)
                {
                    OptionBouton optionBouton = tuplet.option;

                    if (optionBouton.SimpleBase_Click != null) btnSimpleBase.Click -= optionBouton.SimpleBase_Click;

                    if (btnSimpleBase is BtnNavigation)
                    {
                        BtnNavigation btn = (BtnNavigation)btnSimpleBase;

                        // Évênement pour le bouton de navigation
                        if (optionBouton.NavOuPrec_TransfertData != null) btn.transfertData -= optionBouton.NavOuPrec_TransfertData;
                        if (optionBouton.Navigation_ObtenirWinformURL != null) btn.ObtenirWinformURL -= optionBouton.Navigation_ObtenirWinformURL;
                    }
                    else if (btnSimpleBase is BtnPrecedent)
                    {
                        BtnPrecedent btn = (BtnPrecedent)btnSimpleBase;

                        // Évênement pour le bouton de navigation
                        if (optionBouton.NavOuPrec_TransfertData != null) btn.TransfertData -= optionBouton.NavOuPrec_TransfertData;
                        if (optionBouton.Precedent_AutoriserPrecedent != null) btn.AutorisePrecedent -= optionBouton.Precedent_AutoriserPrecedent;
                    }
                }

                ((Control)(object)Composante!).Controls.Remove(btnSimpleBase);
            }

            dicBtnAction.Clear();
            base.ReleasePresenter();
        }

        public override void MajEtatControl()
        {
            base.MajEtatControl();
            if ((Composante?.ResolutionErreurEstAffiche ?? false) && (Composante!.AideResolutionErreur?.PeutEtreFermer ?? false))
            {
                Composante.AideResolutionErreur.FermerAideResolutionErreur();
            }
        }

        public bool BtnActionInitialise(string identifiant)
        {
            return dicBtnAction.ContainsKey(identifiant);
        }

        public bool BtnActionEstDisponible(string identifiant)
        {
            bool estDisponible = false;
            if (BtnActionInitialise(identifiant))
            {
                estDisponible = dicBtnAction[identifiant].btn.Enabled;
            }

            return estDisponible;
        }

        public void ConfigBtnAction(PositionBouton positionBouton, OptionBouton? optionBouton = null)
        {
            if (optionBouton != null && positionBouton != PositionBouton.Precedent)
            {
                if (optionBouton is null) new InvalidConstraintException();

                var btn = optionBouton!.TypeBouton == TypeBouton.Simple ? new BtnSimpleBase() :
                          optionBouton.TypeBouton == TypeBouton.Navigation ? new BtnNavigation() :
                          optionBouton.TypeBouton == TypeBouton.BackToTheFutur ? new BtnBackToTheFutur() :
                          optionBouton.TypeBouton == TypeBouton.BackTo ? new BtnBackTo() : new BtnPrecedent();

                btn.Text = optionBouton.Text;
                btn.TypeBtn = optionBouton.TypeBtnKind;
                btn.Location = ObtenirPositionBouton(positionBouton);
                btn.Size = new Size(168, 44);
                btn.Click += optionBouton.SimpleBase_Click;
                btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

                if (btn is BtnNavigation navigation)
                {
                    // Propriété pour le bouton de navigation
                    navigation.URL = optionBouton.NavigationURL ?? string.Empty;
                    navigation.PermetPrecedent = optionBouton.NavigationPermetPrecedent ?? false;
                    navigation.IgnoreGuardSiDirty = optionBouton.IgnoreGuardSiDirty ?? false;

                    // Évênement pour le bouton de navigation
                    navigation.transfertData += optionBouton.NavOuPrec_TransfertData;
                    navigation.ObtenirWinformURL += optionBouton.Navigation_ObtenirWinformURL;
                }
                else if (btn is BtnPrecedent precedent)
                {
                    precedent.TransfertData += optionBouton.NavOuPrec_TransfertData;
                    precedent.AutorisePrecedent += optionBouton.Precedent_AutoriserPrecedent;
                    precedent.IgnoreGuardSiDirty = optionBouton.IgnoreGuardSiDirty ?? false;
                }
                else if (btn is BtnBackTo backTo)
                {
                    backTo.TypeComposante = optionBouton.BackTo_TypeComposante;
                    backTo.OnObtenirComposanteType += optionBouton.BackTo_ObtenirComposanteType;
                    backTo.OnAutoriseAction += optionBouton.BackTo_AutoriserAction;
                }
                else if (btn is BtnBackToTheFutur backToTheFutur)
                {
                    backToTheFutur.TypeComposante = optionBouton.BackTo_TypeComposante;
                    backToTheFutur.OnObtenirComposanteType += optionBouton.BackTo_ObtenirComposanteType;
                    backToTheFutur.OnAutoriseAction += optionBouton.BackTo_AutoriserAction;
                }

                dicBtnAction[optionBouton.Identifiant] = (btn, optionBouton);
                ((Control)(object)Composante!).Controls.Add(btn);
            }
            else
            {
                BtnPrecedent btn = Composante!.ObtenirBtnPrecedent();
                string identifiant = ((optionBouton?.Identifiant != string.Empty) ? optionBouton?.Identifiant : null) ?? btnPrecedentId;

                if (optionBouton != null && optionBouton?.Text != string.Empty)
                {
                    btn.Text = optionBouton?.Text;
                }

                btn.TypeBtn = TypeBtnKind.btn_secondary;
                btn.IgnoreGuardSiDirty = optionBouton?.IgnoreGuardSiDirty ?? false;

                btn.TransfertData += optionBouton?.NavOuPrec_TransfertData;
                btn.AutorisePrecedent += optionBouton?.Precedent_AutoriserPrecedent;

                btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                dicBtnAction[identifiant] = (btn, optionBouton);
            }
        }

        public void BtnActionDisponible(bool disponible, string[] identifiants)
        {
            foreach (var identifiant in identifiants)
            {
                if (dicBtnAction[identifiant].btn.Enabled != disponible)
                {
                    dicBtnAction[identifiant].btn.Enabled = disponible;
                }
            }
        }

        public void BtnActionVisible(bool visible, bool disponible, string[] identifiants)
        {
            foreach (var identifiant in identifiants)
            {
                BtnSimpleBase btn = dicBtnAction[identifiant].btn;

                if (btn.Visible != visible) btn.Visible = visible;
                if (btn.Enabled != disponible) btn.Enabled = disponible;
            }
        }

        public void PerformClick(string identifiant)
        {
            BtnSimpleBase btn = dicBtnAction[identifiant].btn;

            btn.PerformClick();
        }

        private Point ObtenirPositionBouton(PositionBouton position) =>
                        PositionBouton.Position1 == position ? new(1250, 632) :
                        PositionBouton.Position2 == position ? new(1074, 632) :
                        PositionBouton.Position3 == position ? new(896, 632) : new(720, 632);
    }
}
