namespace dotnet_mvc_first_app.Models
{
    public class ProfileViewModel
    {
        public string Name { get; set; }
        public string Role { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public int FriendsCount { get; set; }
        public string Email { get; set; }
    }
}
