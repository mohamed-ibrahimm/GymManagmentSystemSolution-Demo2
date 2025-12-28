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
	public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
	{
		private readonly GymDBContext _dBContext;

		public GenericRepository(GymDBContext dBContext)
		{
			_dBContext = dBContext;
		}
		public void Add(TEntity entity)=> _dBContext.Set<TEntity>().Add(entity);


		public void Delete(TEntity entity)=> _dBContext.Set<TEntity>().Remove(entity);




		public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? Condition = null)
		{
			if(Condition is null)
				return _dBContext.Set<TEntity>().AsNoTracking().ToList();
			else
				return _dBContext.Set<TEntity>().AsNoTracking().Where(Condition).ToList();
		}

		public TEntity? GetById(int id) => _dBContext.Set<TEntity>().Find(id);


		public void Update(TEntity entity)=>_dBContext.Set<TEntity>().Update(entity);

	}
}
