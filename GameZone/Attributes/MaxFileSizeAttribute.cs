namespace GameZone.Attributes
{
	public class MaxFileSizeAttribute:ValidationAttribute
	{
		private readonly int _maxFileSize;
		public MaxFileSizeAttribute(int maxfilesize)
		{
			_maxFileSize = maxfilesize;
		}
		protected override ValidationResult?
			IsValid(object? value, ValidationContext validationContext)
		{
			var file = value as IFormFile;
			if (file != null)
			{
				if(file.Length > _maxFileSize)//Byte
				{
					return new ValidationResult($"Max Size Allowed is => {_maxFileSize} Bytes");

				}

				
			}
			return ValidationResult.Success;

		}
	}
}
