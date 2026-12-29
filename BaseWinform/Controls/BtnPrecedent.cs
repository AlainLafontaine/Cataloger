using BaseWinform.EventsArgs;
using BaseWinform.Interfaces;
using BaseWinform.Services;
using System.ComponentModel;

namespace BaseWinform.Controls
{
    public partial class BtnPrecedent : BtnSimpleBase, INavigationCtrl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NavigationService? NavigationService { get; set; }

        [Category("BaseWinform")]
        [Description("Se déclenche pour demander si la navigation vers la page précédente est permise.")]
        public event EventHandler<AutoriserPrecedentEventArgs>? AutorisePrecedent;

        [Category("BaseWinform")]
        [Description("Se déclenche pour demander si on doit récupérer une valeur pour le destinataire.")]
        public event EventHandler<TransfertDataEventArgs>? TransfertData;

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Category("BaseWinform")]
        [Description("IgnoreGuardSiDirty")]
        public bool IgnoreGuardSiDirty { get; set; }

        public BtnPrecedent()
        {
            InitializeComponent();
            this.Click += BtnPrecedent_Click;
        }

        private void BtnPrecedent_Click(object? sender, EventArgs e)
        {
            // Déclenche l'événement pour demander au parent
            var args = new AutoriserPrecedentEventArgs();

            AutorisePrecedent?.Invoke(this, args);
            if (args.EstPermis)
            {
                var argsValeur = new ObternirDataARetourne();

                TransfertData?.Invoke(this, argsValeur);
                this.NavigationService!.Precedent(argsValeur.Obtenir(), IgnoreGuardSiDirty);
            }
        }
    }

    public class ObternirDataARetourne : TransfertDataEventArgs
    {
        public ITransfertData? Obtenir() => transfertData; 
    }
}
