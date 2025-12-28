using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.SessionViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentPL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public ActionResult Index()
        {
            var Sessions = _sessionService.GetAllSession();
            return View(Sessions);
        }
        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "ID Can't Be 0 Or Less";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionById(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);

        }
        public ActionResult Create(int id)
        {
            LoadDropDownsCategory();
            LoadDropDownsTrainers();
            return View();
        }
        [HttpPost]
        public ActionResult Create(CreateSessionViewModel createSession)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownsCategory();
                LoadDropDownsTrainers();
                return View(createSession);
                
            }
            var result = _sessionService.CreateSession(createSession);

            if (result)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = "Session Failed to Create";
            LoadDropDownsCategory();
            LoadDropDownsTrainers();
            return View(createSession);
        }
        public ActionResult Edit (int id )
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild id ";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionToUpdate(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            LoadDropDownsTrainers();
            return View(session);
        }
        [HttpPost]
        public ActionResult Edit([FromRoute]int id,  UpdateSessionViewModel updateSession)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownsTrainers();
                return View(updateSession);
            }
            var result = _sessionService.UpdateSession(id, updateSession);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Updated Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Failed to Update";
            }
            return RedirectToAction(nameof(Index));

        }
        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild id ";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionById(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.SessionId = session.Id;
            return View();
        }
        [HttpPost]
        public ActionResult ConfirmDelete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild id ";
                return RedirectToAction(nameof(Index));
            }
            var result = _sessionService.RemoveSession(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Failed to Delete";
            }
            return RedirectToAction(nameof(Index));
        } 
        private void LoadDropDownsCategory()
        {
            var categoriesData = _sessionService.GetCategoriesForDropDown();
          


            if (categoriesData == null) categoriesData = new List<CategorySelectViewModel>();

            

            ViewBag.Categories = new SelectList(categoriesData, "Id", "Name");
            
        }
        private void LoadDropDownsTrainers()
        {
            var trainersData = _sessionService.GetTrainersForDropDown();
            if (trainersData == null) trainersData = new List<TrainerSessionViewModel>();
            ViewBag.Trainers = new SelectList(trainersData, "Id", "Name");
        }
    }
}
