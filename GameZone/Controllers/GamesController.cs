

using GameZone.Services;

namespace GameZone.Controllers
{
    public class GamesController : Controller
    {
        private readonly ICategoriesService categoriesService;
        private readonly IDevicesService devicesService;
        private readonly IGamesServices gamesServices;

		public GamesController(IDevicesService devicesService,
            ICategoriesService categoriesService,
            IGamesServices gamesServices)
		{
			this.devicesService = devicesService;
			this.categoriesService = categoriesService;
			this.gamesServices = gamesServices;
		}


        public IActionResult Index()
        {
            var gemaes = gamesServices.GetAll();
            return View(gemaes);
        }
        public IActionResult Detalis(int id)
        {
            var game = gamesServices.GetById(id);
            if(game == null)
            {
                return NotFound();
            }
            return View (game); 
        }

        [HttpGet]
        public IActionResult Create()
        {

            CreateGameFormViewModel viewModel = new()
            {
                Categories = categoriesService.GetSelectList()
                ,
                Devices = devicesService.GetSelectList()
            };

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]//for security
        public async Task <IActionResult> Create(CreateGameFormViewModel model)
        {
            if (!ModelState.IsValid)
				//server side validation in end user in broswer
            {
                model.Categories = categoriesService.GetSelectList();
                model.Devices = devicesService.GetSelectList();
                return View(model);

			}
            await gamesServices.Create(model); 
			return RedirectToAction(nameof(Index));//if i change name of view will error

        }
		[HttpGet]
		public IActionResult Edit(int id)
		{
			var game = gamesServices.GetById(id);
			if (game == null)
			{
				return NotFound();
			}

			var viewModel = new EditGameFormViewModel
			{
				Id = id,
				Name = game.Name,
				CategoryId = game.CategoryId,
				Description = game.Description,
				SelectedDevices = game.Devices.Select(d => d.DeviceId).ToList(),
				Categories = categoriesService.GetSelectList(),
				Devices = devicesService.GetSelectList(),
                currentcover = game.Cover
			};

			return View("Edit",viewModel);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(EditGameFormViewModel model)
		{
			if (!ModelState.IsValid)
			{
				model.Categories = categoriesService.GetSelectList();
				model.Devices = devicesService.GetSelectList();
				return View(model);
			}

			var game = await gamesServices.Edit(model);
			if (game == null)
			{
				return BadRequest();
			}

			return RedirectToAction(nameof(Index));
		}
		[HttpDelete]
		public IActionResult Delete(int id)
		{
			var isDeleted = gamesServices.Delete(id);
		return isDeleted ? Ok () : BadRequest();  

		}


	}
}
