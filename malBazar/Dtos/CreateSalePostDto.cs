using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace malBazar.Dtos
{
    public class CreateSalePostDto
    {
        public int UserId { get; set; }
        public int RegionId { get; set; }
        public int CategoryId { get; set; }
        public int Age { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; }

        public List<IFormFile> Images { get; set; }
    }
}
