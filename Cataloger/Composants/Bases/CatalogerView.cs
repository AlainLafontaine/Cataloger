using System.ComponentModel;
using System.Reflection;
using BaseWinform.Composantes;
using BaseWinform.Controls;
using BaseWinform.Interfaces;
using Cataloger.Presenters;
using Zzz.App.Core.Configuration;

namespace Cataloger.Composants.Bases
{
    public partial class CatalogerView : BaseComposante, IInitObtenirPresenter
    {
        public event EventHandler? OnCorrectionCompletee;

        public AideResolutionErreur AideResolutionErreur { get => aideResolutionErreur; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NomComposante
        {
            get => nomComposante;
            set
            {
                nomComposante = value;

                // Recherche le parent
                Control parent = this;

                while (parent.Parent != null) parent = parent.Parent;

                Type type = parent.GetType();
                MethodInfo? method = type.GetMethod("NomComposante", BindingFlags.Instance | BindingFlags.Public);

                method?.Invoke(parent, [nomComposante]);
            }
        }

        public bool ResolutionErreurEstAffiche { get => aideResolutionErreur.Parent != null; }

        public IConfigurationApp? config = null;
        public SystemParameterService? systemParameterService = null;

        protected AideResolutionErreur aideResolutionErreur;

        private string nomComposante = "Le nom de la composante (BaseCtrl, propriéte NomComposante)";
        

        public CatalogerView()
        {
            InitializeComponent();
            aideResolutionErreur = new();
            aideResolutionErreur.IterateurActif = true;
            aideResolutionErreur.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        }

        public void InitServiceEssentiel(
            IConfigurationApp config,
            SystemParameterService systemParameterService
        )
        {
            this.config = config;
            this.systemParameterService = systemParameterService;
        }

        public string? ObtenirRepertoire(string key) => null; // imaRepertoireService?.ObtenirRepertoire(key);

        public BtnPrecedent ObtenirBtnPrecedent() => btnPrecedent;

        public override void MajEtatControl()
        {
            if (ResolutionErreurEstAffiche && aideResolutionErreur.PeutEtreFermer)
            {
                aideResolutionErreur.FermerAideResolutionErreur();
            }
        }

        public void FermerAideResolutionErreur() => aideResolutionErreur.FermerAideResolutionErreur();


        public void AfficheResolutionErreur(IEnumerable<ResolutionErreurInfo> erreurs)
        {
            if (!ResolutionErreurEstAffiche)
            {
                int width = this.Size.Width;
                int height = aideResolutionErreur.Size.Height;

                // Calcul l'ajustement pour la localisations de nos deux composantes enfants
                DeplaceCtrlPourResolutionErreur(width, height);

                // Affiche l'aide à la résolutions des erreurs
                aideResolutionErreur.Size = new(width, height);
                aideResolutionErreur.OnFermerAideResolutionErreur += AideResolutionErreur_FermerAideResolutionErreur;
                Controls.Add(aideResolutionErreur);
            }

            aideResolutionErreur.AddErreurs(erreurs);
        }

        public void CacherResolutionErreur()
        {
            aideResolutionErreur.OnFermerAideResolutionErreur -= AideResolutionErreur_FermerAideResolutionErreur;

            // Déconnecter les controls
            aideResolutionErreur.Clear();

            // Reposition des deux composantes enfants
            int width = this.Size.Width;
            int height = aideResolutionErreur.Size.Height;

            // Calcul l'ajustement pour la localisations de nos deux composantes enfants
            ReplaceCtrlApresResolutionErreur(width, height);

            // Retire l'aide à la résolution d'erreur
            Controls.Remove(aideResolutionErreur);
            Refresh();
        }

        public virtual void DeplaceCtrlPourResolutionErreur(int width, int height)
        {
            throw new NotImplementedException();
        }

        public virtual void ReplaceCtrlApresResolutionErreur(int width, int height)
        {
            throw new NotImplementedException();
        }

        private void ImaComposante_Load(object sender, EventArgs e)
        {
        }

        private void AideResolutionErreur_FermerAideResolutionErreur(object? sender, EventArgs e)
            => OnCorrectionCompletee?.Invoke(sender, e);
    }
}
