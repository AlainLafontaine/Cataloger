using Cataloger.Composants.Bases;
using Cataloger.Composants.InterfacesViews;
using System.ComponentModel;

namespace Cataloger.Composants.LibrariesMngr
{
    public partial class LibraryMngr : CatalogerView, ILibraryMngrView
    {
        // --- Les evenements

        public event EventHandler? OnNewDataBase;
        public event EventHandler? OnSelectDataBase;
        public event EventHandler? OnLocateDataBase;

        // --- Les proprietes

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool NewDataBaseEnable { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SelectDatabaseEnable { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool LocateDatabaseEnable { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ChoixDatabaseEnable {
            get => btnDatabaseBrowser.Enabled;
            set => btnDatabaseBrowser.Enabled = value;
        }

        /// <summary>
        /// Constructeur de la vue pour la gestion de la librairie
        /// </summary>
        public LibraryMngr()
        {
            InitializeComponent();
        }

        public void CreateDate(DateTime date)
        {
        }

        public void ModifyDate(DateTime date)
        {
        }

        public void Description(string description)
        {
        }

        public void NbVideo(long nb)
        {
        }

        public void NbPhoto(long nb)
        {
        }

        public void NbCategory(long nb)
        {
        }

        private void btnNewDB_Click(object sender, EventArgs e)
            => OnNewDataBase?.Invoke(this, EventArgs.Empty);

        private void btnDatabaseBrowser_Click(object sender, EventArgs e)
            => OnSelectDataBase?.Invoke(this, EventArgs.Empty);

        private void btnDatabaseLocate_Click(object sender, EventArgs e)
            => OnLocateDataBase?.Invoke(this, EventArgs.Empty);
    }
}
