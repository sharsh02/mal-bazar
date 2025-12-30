using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace malBazarLib.Entities
{
    [Table("favorite", Schema = "mal_bazar")]
    public class Favorite
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("post_id")]
        public int PostId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("PostId")]
        public SalePost SalePost { get; set; }
    }
}