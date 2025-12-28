using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Reposotories.Interfaces
{
	public interface IUnitOfWork
	{
		public ISessionREpository  SessionRepository{ get; }
		IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();

		int Savechange();
	}
}
