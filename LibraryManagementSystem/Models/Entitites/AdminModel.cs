namespace LibraryManagementSystem.Models.Entitites
{
    public class AdminModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string MobileNumber { get; set; }
        public required string Role { get; set; }
        public required string Password { get; set; }

    }
}
