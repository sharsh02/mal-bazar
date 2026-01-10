using malBazarLib.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace malBazarLib.Entities
{
    [Table("sale_post", Schema = "mal_bazar")]
    public class SalePost
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("region_id")]
        public int RegionId { get; set; }

        [Column("category_id")]
        public int CategoryId { get; set; }

        [Column("age")]
        public decimal Age { get; set; }

        [Column("description")]
        public string Description { get; set; }
        [Column("title")]
        public string Title { get; set; }

        [Column("weight")]
        public decimal Weight { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        [Column("currency")]
        public string Currency { get; set; }
        [Column("create_date")]
        public DateTime CreateDate { get; set; }
        [Column("status")]
        public SalePostStatus Status { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("RegionId")]
        public Region Region { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        public ICollection<SalePostImage> Images { get; set; }
        public ICollection<Favorite> Favorites { get; set; }

    }
}
