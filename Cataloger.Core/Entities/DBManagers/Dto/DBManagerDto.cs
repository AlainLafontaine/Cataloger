using System.ComponentModel.DataAnnotations;

namespace Cataloger.Core.Entities.DBManagers.Dto
{
    public class DBManagerDto
    {
        public long DBManagerId { get; set; }

        [Required]
        [MaxLength(256)]
        public string FullPath { get; set; } = string.Empty;

        [MaxLength(64)]
        public string Name { get; set; } = string.Empty;
    }
}
