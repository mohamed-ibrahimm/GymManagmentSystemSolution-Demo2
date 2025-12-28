using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.PlaneViewModel;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Reposotories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class PlanService : IPlaneService
	{
		private readonly IUnitOfWork _unitOfWork;

		public PlanService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}
		public IEnumerable<PlanViewModel> GetAllPlans()
		{
			var plans = _unitOfWork.GetRepository<Plane>().GetAll();
			if (plans is null || !plans.Any()) return [];

			return plans.Select(p => new PlanViewModel()
			{
				Id=p.Id,
				Name=p.Name,
				Description= p.Description,
				DurationDayes = p.DurationDays,
				Price = p.Price,
				ISActive = p.IsActive

			});
				
		}

		public PlanViewModel? GetPlaneById(int planId)
		{
			var plan= _unitOfWork.GetRepository<Plane>().GetById(planId);
			if(plan is null) return null;

			return new PlanViewModel()
			{
				Id = plan.Id,
				Name = plan.Name,
				Description = plan.Description,
				DurationDayes = plan.DurationDays,
				Price = plan.Price,
				ISActive = plan.IsActive

			};
		}

		public UpdatePlanViewModel? GetPlaneToUpdate(int planId)
		{
			var plan =_unitOfWork.GetRepository<Plane>().GetById(planId);
			if ( plan is null || HasActiveMembership(planId)) return null;
			return new UpdatePlanViewModel()
			{
				Description = plan.Description,
				DurationDays = plan.DurationDays,
				PlanName = plan.Name,
				Price = plan.Price
			};
		}

		

		public bool UpdatePlan(int planId, UpdatePlanViewModel updatedPlan)
		{
			var plane = _unitOfWork.GetRepository<Plane>().GetById(planId);
			if(plane is null || HasActiveMembership(planId)) return false;
			try
			{
				(plane.Description, plane.Price, plane.DurationDays, plane.UpdatedAt) =
				(updatedPlan.Description, updatedPlan.Price, updatedPlan.DurationDays, DateTime.Now);
				_unitOfWork.GetRepository<Plane>().Update(plane);
				return _unitOfWork.Savechange() > 0;
			}
			catch
			{
				return false;
			}
		}
		//softDelete
		public bool ToggleStatus(int planId)
		{
			var repo = _unitOfWork.GetRepository<Plane>();
			var plan= repo.GetById(planId);
			if (plan is null || HasActiveMembership(planId)) return false;

			plan.IsActive= plan.IsActive==true ? false : true;
			plan.UpdatedAt= DateTime.Now;
			try
			{
				repo.Update(plan);
				return _unitOfWork.Savechange() > 0;
			}
			catch
			{
				return false;
			}
		}

		#region Helper
		private bool HasActiveMembership(int planid)
		{
			var activemembership = _unitOfWork.GetRepository<Membership>()
				.GetAll(x => x.PlaneId == planid && x.Status == "Active");
			return activemembership.Any();

		}
		#endregion
	}
}
