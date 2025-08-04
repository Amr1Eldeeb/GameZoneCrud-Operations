using GameZone.Models;
using GameZone.Settings;

namespace GameZone.Services;
public class GameService : IGamesServices
	{
	private readonly ApplicationDbContext _context;
	private readonly IWebHostEnvironment _webHostEnvironment;
	private readonly string imgaespath;
	public GameService(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context)
	{
		_webHostEnvironment = webHostEnvironment;
		imgaespath = $"{_webHostEnvironment.WebRootPath}{FileSettings.ImagePath}";
		_context = context;
	}


	public async Task Create(CreateGameFormViewModel model)
	{
		var coverName = await SaveCover(model.Cover);
		Game game = new()
		{
			Name = model.Name,
			Description = model.Description,
			CategoryId = model.CategoryId,	
			Cover = coverName,
			Devices = model.SelectedDevices.Select(x=> new GameDevice { DeviceId =x  }).ToList()
		};
		_context.Add(game);
		 _context.SaveChanges();
	}


	public IEnumerable<Game> GetAll()
	{
		return  _context.Games
			.Include(x => x.Category)
			.Include(x => x.Devices)
			.ThenInclude(x=>x.Device)
			.AsNoTracking().
			ToList();
		
	}

    public Game? GetById(int id)
    {
		return _context.Games
			.Include(x => x.Category)
			.Include(x => x.Devices)
			.ThenInclude(x => x.Device)
			.AsNoTracking().
			SingleOrDefault(x => x.Id == id);
    }
	public async Task<Game?> Edit(EditGameFormViewModel model)
	{
		var game = _context.Games.Include(g=>g.Devices).SingleOrDefault(x=>x.Id==model.Id);

		if (game is null)
			return null;

		var hasNewCover = model.Cover is not null;
		var oldCover = game.Cover;

		game.Name = model.Name;
		game.Description = model.Description;
		game.CategoryId = model.CategoryId;
		game.Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList();

		if (hasNewCover)
		{
			game.Cover = await SaveCover(model.Cover!);
		}

		var effectedRows = _context.SaveChanges();

		if (effectedRows > 0)
		{
			if (hasNewCover)
			{
				var cover = Path.Combine(imgaespath, oldCover);
				File.Delete(cover);
			}
			_context.Games.Update(game);
			return game;
		}
		else
		{
			var cover = Path.Combine(imgaespath, game.Cover);
			File.Delete(cover);
			_context.Games.Update(game);

			return null;
		}
	}
	public bool Delete(int id)
	{
		var IsDeleted = false;
		var game = _context.Games.Find(id);
		if (game is null) {
			return IsDeleted;
		}
		_context.Games.Remove(game); 
		var effectedrows = _context.SaveChanges();
		if (effectedrows > 0) { 
		IsDeleted= true;
			var cover = Path.Combine(imgaespath ,game.Cover);
			File.Delete(cover);
		}
		return IsDeleted;
	}

	private async Task<string>SaveCover(IFormFile cover)
	{
		var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.FileName)}";
		var path = Path.Combine(imgaespath, coverName);
		using var stream = File.Create(path);
		await cover.CopyToAsync(stream);
		return coverName;
	}

	
}
