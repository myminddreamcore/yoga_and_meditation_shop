namespace est_Api.models
{
    public class Basket
    {
        public int id_busket { get; set; }
        public int id_user { get; set; }
        public int Col_tovar { get; set; }
        public int Id_tovar { get; set; }
        public string ?Photo { get; set; }
        public string? PhotoMobile { get; set; }
        public double Price { get; set; }
        public string Name { get; set; }
    }
}
