using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace malBazarLib.Entities
{
    [Table("sale_post_image", Schema = "mal_bazar")]
    public class SalePostImage
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("image_url")]
        public string ImageUrl { get; set; }

        [Column("sale_post_id")]
        public int SalePostId { get; set; }

        [ForeignKey("SalePostId")]
        [JsonIgnore]
        public SalePost SalePost { get; set; }
    }
}
