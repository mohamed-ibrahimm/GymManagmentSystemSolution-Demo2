using GymManagmentBLL.ViewModels.SessionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Interfaces
{
	public interface ISessionService
	{
		IEnumerable<SessionViewModel> GetAllSession();
		SessionViewModel? GetSessionById(int Sessionid);

		bool CreateSession(CreateSessionViewModel createSession);

		UpdateSessionViewModel? GetSessionToUpdate(int sessionid);

		bool UpdateSession(int sessionid, UpdateSessionViewModel updateSession);

		bool RemoveSession(int sessionid);
		IEnumerable<TrainerSessionViewModel> GetTrainersForDropDown();
		IEnumerable<CategorySelectViewModel> GetCategoriesForDropDown();

    }
}
