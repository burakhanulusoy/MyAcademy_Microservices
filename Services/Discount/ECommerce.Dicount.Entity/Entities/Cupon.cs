namespace ECommerce.Dicount.Entity.Entities
{
    public class Cupon
    {

        public int Id { get; set; }
        public string Code { get; set; }
        public int DiscountRate { get; set; }
        public DateTime ExpireDate { get; set; }



    }
}
