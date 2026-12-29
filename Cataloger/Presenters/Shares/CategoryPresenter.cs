using BaseWinform.Attributes;
using Cataloger.Composants.InterfacesViews;
using Cataloger.Presenters.Bases;

namespace Cataloger.Presenters.Shares
{
    public class CategoryPresenter : CatalogerChildPresenter<ICategoryView>
    {

        public CategoryPresenter(
        )
        {

        }

        public override void InitPresenter(object? sender, EventArgs? e)
        {
            base.InitPresenter(sender, e);
        }

        public override void ReleasePresenter()
        {
            base.ReleasePresenter();
        }
    }
}
