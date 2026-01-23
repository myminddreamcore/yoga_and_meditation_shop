namespace est_Api.models
{
    public class Order
    {
        public int Id { get; set; }
        public int user_Id { get; set; }
        public string? Full_name { get; set; }
        public List<Basket>? order { get; set; } = new List<Basket>();
        public DateTime? date { get; set; }
        public string? status { get; set; }
        public string adress { get; set; }
        public string type_order { get; set; }
        public string type_pay { get; set; }
        public string description { get; set; }
    }
}
