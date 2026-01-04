using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace malBazarLib.Entities
{
    [Table("user", Schema = "mal_bazar")]
    public class User
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("login")]
        public string Login { get; set; }

        [Column("password")]
        public string Password { get; set; }

        [Column("description")]
        public string? Description { get; set; }
        [Column("isremove")]
        public bool IsRemove { get; set; }
        public ICollection<UserPhone> Phones { get; set; }
        public ICollection<Favorite> Favorites { get; set; }

    }
}
