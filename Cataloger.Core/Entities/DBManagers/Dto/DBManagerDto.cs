using System.ComponentModel.DataAnnotations;

namespace Cataloger.Core.Entities.DBManagers.Dto
{
    public class DBManagerDto
    {
        public long DBManagerId { get; set; }

        [Required]
        [MaxLength(256)]
        public string DataSource { get; set; } = string.Empty;

        [Required]
        [MaxLength(64)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public bool Actif { get; set; } = false;
    }
}
