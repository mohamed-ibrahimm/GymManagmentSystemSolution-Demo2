using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.PlaneViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentPL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlaneService _planeService;

        public PlanController(IPlaneService planeService)
        {
            _planeService = planeService;
        }
        public IActionResult Index()
        {
            var plans = _planeService.GetAllPlans();
            return View(plans);
        }
        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var plan = _planeService.GetPlaneById(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var plan = _planeService.GetPlaneById(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan cant be updated";
                return RedirectToAction(nameof(Index));
            }

            var updatePlan = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDayes
            };

            return View(updatePlan);
        }

        [HttpPost]
        public ActionResult Edit(int id, UpdatePlanViewModel updatePlan)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "check data validation");
                return View(updatePlan);
            }

            var result = _planeService.UpdatePlan(id, updatePlan);

            if (result)
                TempData["SuccessMessage"] = "Plan updated successfully";
            else
                TempData["ErrorMessage"] = "Plan failed to update";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public ActionResult Activate(int id)
        {
            var result = _planeService.ToggleStatus(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status changed successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "plan status failed to change";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}