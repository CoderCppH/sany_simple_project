namespace WpfApp1.core_sqlite.Models
{
    public class PersonModel
    {
        public PersonModel()
        {
            
        }
        private PersonModel(   
            string firstname, 
            string lastname, 
            string login, 
            string email, 
            string password) 
        {
            Id = Guid.NewGuid();
            FirstName = firstname;
            LastName = lastname;
            Login = login;
            Email = email;
            Password = password;
        }
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

        public static PersonModel Create
            (
            string firstname,
            string lastname,
            string login,
            string email,
            string password)
        {

            return new PersonModel(
                firstname,
                lastname,
                login,
                email,
                password);
            
        }
    }
}
