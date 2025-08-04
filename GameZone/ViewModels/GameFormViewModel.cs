namespace GameZone.ViewModels
{
    public class GameFormViewModel
    {
        public string Name { get; set; } = string.Empty;
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
        [Display(Name = "Supported Devices")]

        public List<int> SelectedDevices { get; set; } = default!;
        [MaxLength(2500)]
        public IEnumerable<SelectListItem> Devices { get; set; } = Enumerable.Empty<SelectListItem>();
        [MaxLength(32)]
        public string Description { get; set; } = string.Empty;
    }
}
