namespace malBazar.Dtos
{
    public class EditSalePostRequest
    {
        public int PostId { get; set; }
        public int UserId { get; set; }

        public int RegionId { get; set; }
        public int CategoryId { get; set; }
        public decimal Age { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; }
    }

}
