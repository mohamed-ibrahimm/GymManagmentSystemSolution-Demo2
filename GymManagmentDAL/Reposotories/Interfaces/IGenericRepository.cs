using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Reposotories.Interfaces
{
	public interface IGenericRepository<TEntity> where TEntity :BaseEntity , new()
	{
		IEnumerable<TEntity> GetAll(Func<TEntity,bool>? Condition=null);
		TEntity? GetById(int id);
		void Add(TEntity entity);
		void Update(TEntity entity);
		void Delete(TEntity entity);
	}
}
