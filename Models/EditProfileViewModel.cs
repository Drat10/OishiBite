namespace OishiBite.Models
{
    public class EditProfileViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string ShippingAddress { get; set; }
        public string PhoneNumber { get; set; }

        public IFormFile? ProfilePicture { get; set; }
        public string? ExistingProfilePicturePath { get; set; }
    }
}
