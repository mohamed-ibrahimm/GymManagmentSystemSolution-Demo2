using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Reposotories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Reposotories.Classes
{
	public class UnitOfWork : IUnitOfWork

	{
		private readonly Dictionary<Type, object> _repositories = new();
		private readonly GymDBContext _dBContext;

		public UnitOfWork(GymDBContext dBContext, ISessionREpository sessionRepository)
		{
			_dBContext = dBContext;
			SessionRepository = sessionRepository;
		}

		public ISessionREpository SessionRepository { get; }

		public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
		{
			//TEntity = Member 
			var EntityType = typeof(TEntity); // Member Type
			if (_repositories.TryGetValue(EntityType, out var Repo))
				return (IGenericRepository<TEntity>)Repo;
			var NewRepo= new GenericRepository<TEntity>(_dBContext);
			_repositories[EntityType] = NewRepo;
			return NewRepo;
		}

		public int Savechange()
		{
			return _dBContext.SaveChanges();
		}
	}
}
