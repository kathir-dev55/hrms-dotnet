namespace WebApi.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        /// <summary>Collection navigation: all Users currently assigned this Role.</summary>
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
