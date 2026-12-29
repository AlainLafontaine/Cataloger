using BaseWinform.EventsArgs;
using BaseWinform.Interfaces;
using BaseWinform.Services;
using System.ComponentModel;

namespace BaseWinform.Controls
{
    public partial class BtnBackToTheFutur : BtnSimpleBase, INavigationCtrl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NavigationService? NavigationService { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Type? TypeComposante
        {
            get;
            set;
        } = null;

        [Category("BaseWinform")]
        [Description("Se déclenche pour demander si l'on doit poursuivre l'action.")]
        public event EventHandler<AutoriserActionEventArgs>? OnAutoriseAction;

        [Category("BaseWinform")]
        [Description("Se déclenche pour demander le type de la composante pour le destinataire.")]
        public event EventHandler<BackTo_EventArgs>? OnObtenirComposanteType;

        public BtnBackToTheFutur()
        {
            InitializeComponent();
            this.Click += BtnBackToTheFutur_Click;
        }

        private void BtnBackToTheFutur_Click(object? sender, EventArgs e)
        {
            var args = new AutoriserActionEventArgs();

            OnAutoriseAction?.Invoke(this, args);
            if (args.EstPermis)
            {
                // Déclenche l'événement pour demander au parent
                var argsBackTo = new BackTo_EventArgs();

                OnObtenirComposanteType?.Invoke(this, argsBackTo);
                if (argsBackTo.TypeDelaComposante is null) throw new ArgumentNullException(nameof(argsBackTo.TypeDelaComposante));
                this.NavigationService!.BackToTheFutur(argsBackTo.TypeDelaComposante);
            }
        }
    }
}
