using System.ComponentModel.DataAnnotations;
using Zzz.App.Core.Donnees;

namespace Cataloger.Core.Entities.DBManagers
{
    public class DBManagerDb
    {
        [ClePrimaire]
        [ChampBd("LDB_NO_SEQ")]
        [SequenceBd("CAT_LDB_NO_SEQ")]
        public long DBManagerId { get; set; }

        [Required]
        [MaxLength(256)]
        [ChampBd("LDB_FULL_PATH")]
        public string FullPath { get; set; } = string.Empty;

        [MaxLength(64)]
        [ChampBd("LDB_NAME")]
        public string Name { get; set; } = string.Empty;
    }
}
