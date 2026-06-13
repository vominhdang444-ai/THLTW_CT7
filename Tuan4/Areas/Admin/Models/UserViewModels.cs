namespace Tuan3.Areas.Admin.Models
{
    public class UserListViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? FullName { get; set; }

        public string? Address { get; set; }

        public string? Age { get; set; }

        public bool EmailConfirmed { get; set; }

        public string Roles { get; set; } = string.Empty;

        public bool IsLocked { get; set; }
    }

    public class EditUserViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? FullName { get; set; }

        public string? Address { get; set; }

        public string? Age { get; set; }

        public bool EmailConfirmed { get; set; }

        public List<string> SelectedRoles { get; set; } = new List<string>();

        public List<string> AllRoles { get; set; } = new List<string>();
    }
}
