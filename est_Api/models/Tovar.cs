namespace est_Api.models
{
    public class Tovar
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string  ?Photo { get; set; }
        public string? PhotoMobile { get; set; }
        public int Col { get; set; }
        public double Rating { get; set; }
        public double Price { get; set; }
        public string Razdel { get; set; }
    }
}
