using System.ComponentModel.DataAnnotations;
using Zzz.App.Core.Donnees;

namespace Cataloger.Core.Entities.DBManagers
{
    [TableBd("CAT_DATABASE")]
    public class DBManagerDb
    {
        [ClePrimaire]
        [ChampBd("LDB_NO_SEQ")]
        [SequenceBd("CAT_LDB_NO_SEQ")]
        public long DBManagerId { get; set; }

        [Required]
        [MaxLength(256)]
        [ChampBd("LDB_DATA_SOURC")]
        public string DataSource { get; set; } = string.Empty;

        [MaxLength(64)]
        [ChampBd("LDB_NAME")]
        public string Name { get; set; } = string.Empty;

        [ChampBd("LDB_ACTIF")]
        public bool Actif { get; set; } = false;
    }
}
