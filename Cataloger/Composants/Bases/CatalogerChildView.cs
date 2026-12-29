using BaseWinform.Composantes;
using Cataloger.Presenters;
using Zzz.App.Core.Configuration;

namespace Cataloger.Composants.Bases
{
    public delegate void BtnActionDisponibleHandler(bool disponible, string[] identifiants);
    public delegate void BtnActionVisibleHandler(bool visible, bool disponible, string[] identifiants);

    public partial class CatalogerChildView : ChildComposante
    {
        // Déclaration de l’événement
        public event BtnActionDisponibleHandler? btnActionDisponible = null;
        public event BtnActionVisibleHandler? btnActionVisible = null;

        protected IConfigurationApp? config { get => ObtenirParent<CatalogerView>()?.config; }
        protected SystemParameterService? systemParameterService { get => ObtenirParent<CatalogerView>()?.systemParameterService; }

        public CatalogerChildView()
        {
            
            InitializeComponent();
        }

        public string? ObtenirRepertoire(string key) => ObtenirParent<CatalogerView>()?.ObtenirRepertoire(key);

        protected void BtnActionDisponible(bool disponible, string[] identifiants)
        {
            btnActionDisponible!(disponible, identifiants);
        }

        protected void BtnActionVisible(bool visible, bool disponible, string[] identifiants)
        {
            btnActionVisible!(visible, disponible, identifiants);
        }
    }
}
