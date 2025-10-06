using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIBCC2
{
    [Table("produto")]
    public class Produto
    {
        [Key]
        public int id { get; set; }

        [StringLength(35)]
        public string descricao { get; set; }
        
        public float quantidade { get; set; }
        
        public float valor { get; set; }

    }
}
