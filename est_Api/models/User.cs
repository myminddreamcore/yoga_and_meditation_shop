namespace est_Api.models
{
    public class User
    {
        public int Id { get; set; }
        public string ?Surname { get; set; }
        public string ?Name { get; set; }
        public string ?Patronymic { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ?Phone { get; set; }
        public string ?Role { get; set; }
        public string ?status { get; set; }
        public string ?Photo { get; set; }
        public string? PhotoMobile { get; set; }
        public List<string> ?adresses { get; set; } = new List<string>();
        public Dictionary<int,string>? docs { get; set; } = new Dictionary<int, string>();
    }
}
