namespace GameZone.ViewModels
{
    public class RegisterViewModel
    {
        [Display(Name ="First Name")]

        public string FirstName { get; set; }
        [Display(Name = "Last Name")]

        public string LastName { get; set; }
        [Display(Name = " Address")]

        public string Address { get; set; }
        [Display(Name = " Email ")]

        public string Email { get; set; }
        [Display(Name = "Password")]

        public string Password { get; set; }
    }
}
