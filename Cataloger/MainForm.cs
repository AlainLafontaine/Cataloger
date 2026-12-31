using BaseWinform.AccesAction;
using BaseWinform.Composantes;
using BaseWinform.Entites;
using BaseWinform.Forms;
using BaseWinform.Services;
using Cataloger.Composants.Bases;
using Cataloger.Presenters;
using Zzz.App.Core.Configuration;

namespace Cataloger
{
    public partial class MainForm : BaseForm
    {

        private CatalogerView? activeComposante = null;
        private bool suspendMajEtatControl = false;

        private readonly IConfigurationApp? config = null; 
        private readonly SystemParameterService? systemParametersPresenter = null;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(
            NavigationService navigationService,
            IConfigurationApp config,
            SystemParameterService systemParametersPresenter,
            DevExpressRestoreService restaureService,

            IsDesignModeService isDesignModeService
        ) : base(navigationService, restaureService, isDesignModeService)
        {
            this.systemParametersPresenter = systemParametersPresenter;
            this.config = config;

            InitializeComponent();

            PresenterDirectAccessAction.transmettreWinformActionMessage += DisplayWinformActionMessage;
            NavigationService.transmettreWinformActionMessage += DisplayWinformActionMessage;

        }

        protected override void NouvelleComposante(BaseComposante composante)
        {
            suspendMajEtatControl = true;            
            zoneTravail.Controls.Clear();
            zoneTravail.Controls.Add((CatalogerView)composante);
            suspendMajEtatControl = false;
        }

        protected override void RestoreComposante(BaseComposante composante)
        {
            suspendMajEtatControl = true;
            zoneTravail.Controls.Clear();
            zoneTravail.Controls.Add((CatalogerView)composante);
            suspendMajEtatControl = false;
        }

        protected override void MajEtatControl()
        {
            if (!IsDesignMode() && !suspendMajEtatControl)
            {
                activeComposante?.MajEtatControl();
                base.MajEtatControl();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (config is null) throw new ArgumentNullException(nameof(config));

            // Chargement de la première composante
            bool modeTest = bool.Parse(config["App:Demarrer:ModeTest"]) || (Control.ModifierKeys & Keys.Control) == Keys.Control;

            navigationService!.ShowPremierePage(config[modeTest ? "App:Demarrer:PresenterTest" : "App:Demarrer:Presenter"]);
        }

        private void DisplayWinformActionMessage(WinformActionMessage msg)
        {
            ShowNotification(msg);
        }
    }
}
