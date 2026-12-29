using BaseWinform.Controls;
using BaseWinform.Interfaces;

namespace Cataloger.Composants.InterfacesViews
{
    public interface ICatalogerView : IBaseComposante
    {
        // --------------------------------------------------------------------
        // --- Propriété                                                    ---
        // --------------------------------------------------------------------
        AideResolutionErreur? AideResolutionErreur { get; }

        string NomComposante { get; set; }

        bool ResolutionErreurEstAffiche { get; }


        // --------------------------------------------------------------------
        // --- Méthodes                                                     ---
        // --------------------------------------------------------------------

        void AfficheResolutionErreur(IEnumerable<ResolutionErreurInfo> erreurs);

        void CacherResolutionErreur();

        void FermerAideResolutionErreur();

        void DeplaceCtrlPourResolutionErreur(int width, int height);

        void ReplaceCtrlApresResolutionErreur(int width, int height);

        BtnPrecedent ObtenirBtnPrecedent();


        // --------------------------------------------------------------------
        // --- Évênements                                                   ---
        // --------------------------------------------------------------------

        event EventHandler? OnCorrectionCompletee;
    }
}
