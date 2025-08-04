using GameZone.Models;

namespace GameZone.Services
{
	public interface IGamesServices
	{
		 Task Create(CreateGameFormViewModel model);
		IEnumerable<Game> GetAll();
		Game? GetById(int id);
		 Task<Game?> Edit(EditGameFormViewModel model);
		bool Delete(int id);

	}
}
