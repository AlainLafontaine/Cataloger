using BaseWinform.Interfaces;
using BaseWinform.Services;
using System.ComponentModel;

namespace BaseWinform.Controls
{
    public partial class NavigationCtrl : BaseCtrl, INavigationCtrl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NavigationService? NavigationService { get; set; }

        public NavigationCtrl() : base()
        {
            InitializeComponent();
        }
    }
}
