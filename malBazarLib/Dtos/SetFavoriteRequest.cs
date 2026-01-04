using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace malBazarLib.Dtos
{
    public class SetFavoriteRequest
    {
        public int PostId { get; set; }
        public int UserId { get; set; }
    }
}
