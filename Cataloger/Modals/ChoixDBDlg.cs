using BaseWinform.Forms;
using Cataloger.Core.Entities.DBManagers.Dto;

namespace Cataloger.Modals
{
    public partial class ChoixDBDlg : BaseModalForm
    {
        public ChoixDBDlg()
        {
            InitializeComponent();

            btnOk.DialogResult = DialogResult.OK;
            btnAnnuler.DialogResult = DialogResult.Cancel;

            lboxDB.SelectionMode = SelectionMode.One;
            lboxDB.Appearance.Font = new Font("Segoe UI", 13);
            FormClosing += ChoixDemarcheDlg_FormClosing;
        }

        /// <summary>
        /// OK sans démarche sélectionnée : l'écran reste ouvert, comme <c>frmChoixDemarche.cmdTerminer_Click</c> (P2-6).
        /// </summary>
        private void ChoixDemarcheDlg_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK && lboxDB.SelectedIndex < 0)
                e.Cancel = true;
        }

        public DBManagerDto ObtenirReponse()
        {
            return (DBManagerDto)lboxDB.SelectedItem;
        }

        public void RemplirListe(IEnumerable<DBManagerDto> dbs)
        {
            lboxDB.DisplayMember = nameof(DBManagerDto.Name);  // Texte affiché
            lboxDB.DataSource = dbs.ToList();                  // using System.Linq;
        }

        private void btnOk_Click(object sender, EventArgs e) => this.Close();

        private void btnAnnuler_Click(object sender, EventArgs e) => this.Close();
    }
}
