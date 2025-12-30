using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace malBazarLib.Entities
{
    [Table("user_phone", Schema = "mal_bazar")]
    public class UserPhone
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("number")]
        public string Number { get; set; }

        [Column("is_whatsapp")]
        public bool IsWhatsapp { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
