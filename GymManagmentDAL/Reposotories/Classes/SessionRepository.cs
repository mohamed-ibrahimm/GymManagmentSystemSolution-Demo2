using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Reposotories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Reposotories.Classes
{
	public class SessionRepository :GenericRepository<Session>, ISessionREpository
	{
		private readonly GymDBContext _dBContext;

		public SessionRepository(GymDBContext dBContext) : base(dBContext)
		{
			_dBContext = dBContext;
		}

		public Session? GerSessionWithTrainerandCategory(int sessionid)
		{
			 return _dBContext.Sessions.Include(x=>x.SessionTrainer)
				.Include(x=>x.SessionCategory).FirstOrDefault(x=>x.Id == sessionid);
		}

		public IEnumerable<Session> GetAllSessionWithTrainerandCategory()
		{
			return _dBContext.Sessions.Include(X=>X.SessionTrainer).Include(X => X.SessionCategory).ToList();
		}

		public int GetCountofBookedSlots(int sessionid)
		{
			return _dBContext.MemberSessions.Where(x=>x.SessionId == sessionid).Count();
		}
	}
}
