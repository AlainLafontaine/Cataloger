
using BaseWinform.Controls;

namespace Cataloger.Presenters.Bases
{
    public interface ICatalogerChildPresenter
    {
        // ---------------------------------------------------
        // --- Les propriétés                              ---
        // ---------------------------------------------------

        bool ResolutionErreurEstAffiche { get; }

        // ---------------------------------------------------
        // --- Les méthodes                                ---
        // ---------------------------------------------------

        void AfficheResolutionErreur(IEnumerable<ResolutionErreurInfo> erreurs);

        void CacherResolutionErreur();

        void FermerAideResolutionErreur();
    }
}
