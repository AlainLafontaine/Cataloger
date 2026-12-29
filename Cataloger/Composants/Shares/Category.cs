using Cataloger.Composants.Bases;
using Cataloger.Composants.InterfacesViews;

namespace Cataloger.Composants
{
    public partial class Category : CatalogerView, ICategoryView
    {
        public Category()
        {
            InitializeComponent();
            customBorder.Left.Visible = true;
        }
    }
}
