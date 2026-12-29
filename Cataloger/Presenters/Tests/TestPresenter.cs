using BaseWinform.Attributes;
using Cataloger.Composants.InterfacesViews;
using Cataloger.Presenters.Bases;

namespace Cataloger.Presenters.Tests
{
    [PresenterURL("tests")]
    public class TestPresenter : CatalogerPresenter<ITestView>
    {
        public TestPresenter(
           ITestView view
        ) : base(view)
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
