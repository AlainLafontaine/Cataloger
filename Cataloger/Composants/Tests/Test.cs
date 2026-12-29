using BaseWinform.Attributes;
using Cataloger.Composants.Bases;
using Cataloger.Composants.InterfacesViews;

namespace Cataloger.Composants
{
    [WinformURL("Tests")]
    public partial class Test : CatalogerView, ITestView
    {
        public Test()
        {
            InitializeComponent();
        }
    }
}
