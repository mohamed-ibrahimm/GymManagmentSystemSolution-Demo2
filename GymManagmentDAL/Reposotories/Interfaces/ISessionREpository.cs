using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Reposotories.Interfaces
{
	public interface ISessionREpository : IGenericRepository<Session>
	{
		IEnumerable<Session> GetAllSessionWithTrainerandCategory();

		int GetCountofBookedSlots(int sessionid);

		Session? GerSessionWithTrainerandCategory(int sessionid);
	}
}
