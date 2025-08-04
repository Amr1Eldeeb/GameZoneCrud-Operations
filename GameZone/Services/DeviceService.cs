
namespace GameZone.Services
{
	public class DeviceService : IDevicesService
	{
		private readonly ApplicationDbContext _context;
		public DeviceService(ApplicationDbContext context)
		{
			_context = context;
		}
		public IEnumerable<SelectListItem> GetSelectList()
		{
			return _context.
				Devices.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
				.OrderBy(x => x.Text).AsNoTracking().ToList();
		}
	}
}
