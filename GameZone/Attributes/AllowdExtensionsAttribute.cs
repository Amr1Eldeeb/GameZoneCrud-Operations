namespace GameZone.Attributes
{
	public class AllowdExtensionsAttribute : ValidationAttribute
	{
		private readonly string _allowedExtensions;
        public AllowdExtensionsAttribute(string allowedExtensions)
        {
            _allowedExtensions = allowedExtensions;
        }
		protected override ValidationResult?
			IsValid(object? value, ValidationContext validationContext)
		{
			var file = value as IFormFile;
			if (file != null) { 
			var extension  = Path.GetExtension(file.FileName);
			var isallowed  = _allowedExtensions.Split(',')
					.Contains(extension ,StringComparer.OrdinalIgnoreCase);
				if (!isallowed)
				{
					return new ValidationResult($"Only {_allowedExtensions} Are Allowed");
				}
			}
			return ValidationResult.Success;

		}
	}
}
