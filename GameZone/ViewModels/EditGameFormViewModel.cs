using GameZone.Attributes;

namespace GameZone.ViewModels
{
    public class EditGameFormViewModel:GameFormViewModel
    {
        public int Id { get; set; }
        public string? currentcover { get; set; }
        [AllowdExtensions(FileSettings.AllowedExtensions)]
		[MaxFileSize(FileSettings.MaxFileSizeInByte)]
     

		public IFormFile? Cover { get; set; } = default;

    }
}
