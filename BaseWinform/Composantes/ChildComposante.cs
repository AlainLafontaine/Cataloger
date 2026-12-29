using BaseWinform.Controls;
using BaseWinform.EventsArgs;
using BaseWinform.Interfaces;
using BaseWinform.Utilitaires;

namespace BaseWinform.Composantes
{
    public delegate void EnvoyerMessageHandler(object sender, ChildComposanteMessageEventAgs e);

    public partial class ChildComposante : NavigationCtrl, IChildComposante
    {
        public event EventHandler? InitComposante2;
        public event EventHandler? InitChildComposante;
        public event EventHandler? FinaliseInitChildComposante;

        public void AcceptChanges() => ObtenirParent<BaseComposante>()!.AcceptChanges();
        public void RemiseAZeroIsDirty() => ObtenirParent<BaseComposante>()!.RemiseAZeroIsDirty();

        public ChildComposante()
        {
            InitializeComponent();
        }
    }
}
