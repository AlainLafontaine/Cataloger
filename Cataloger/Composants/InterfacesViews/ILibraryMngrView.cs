using Windows.ApplicationModel.VoiceCommands;

namespace Cataloger.Composants.InterfacesViews
{
    public interface ILibraryMngrView : ICatalogerView
    {
        // ---------------------------------------------------
        // --- Liste à charger                             ---
        // ---------------------------------------------------


        // ---------------------------------------------------
        // --- Propriété de sélections et de disponibilité ---
        // ---------------------------------------------------

        bool NewDataBaseEnable { get; set; }
        bool SelectDatabaseEnable { get; set; }
        bool LocateDatabaseEnable { get; set; }

        bool ChoixDatabaseEnable { get; set; }

        // ---------------------------------------------------
        // --- Les méthodes                                ---
        // ---------------------------------------------------

        void CreateDate(DateTime date);
        void ModifyDate(DateTime date);
        void Description(string description);

        void NbVideo(long nb);
        void NbPhoto(long nb);
        void NbCategory(long nb);

        // ---------------------------------------------------
        // --- Les évênements                              ---
        // ---------------------------------------------------

        event EventHandler? OnNewDataBase;
        event EventHandler? OnSelectDataBase;
        event EventHandler? OnLocateDataBase;

    }
}
