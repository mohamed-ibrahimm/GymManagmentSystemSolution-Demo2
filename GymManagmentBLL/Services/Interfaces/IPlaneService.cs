using GymManagmentBLL.ViewModels.PlaneViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Interfaces
{
	public interface IPlaneService
	{
		IEnumerable<PlanViewModel> GetAllPlans();

		PlanViewModel? GetPlaneById(int planId);

		UpdatePlanViewModel? GetPlaneToUpdate(int planId);

		bool UpdatePlan(int planId, UpdatePlanViewModel updatedPlan);
		bool ToggleStatus(int planId);
	}
}
