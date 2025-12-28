using AutoMapper;
using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.SessionViewModel;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Reposotories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class SessionService : ISessionService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public bool CreateSession(CreateSessionViewModel createSession)
		{
			try
			{
				//check if trainer is exist
				if (!IsTrainerExist(createSession.TrainerId)) return false;
				//check if category is exist
				if (!IsCategoryExist(createSession.CategoryId)) return false;

				//check if startdate is before enddate 
				if (!IsDateTimeValid(createSession.StartDate, createSession.EndDate)) return false;
				if (createSession.Capacity > 25 || createSession.Capacity < 0) return false;
				var sessionEntity = _mapper.Map<Session>(createSession);
				_unitOfWork.GetRepository<Session>().Add(sessionEntity);
				return _unitOfWork.Savechange() > 0;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Create Session Faild {ex}");
				return false;
			}

		}

		public IEnumerable<SessionViewModel> GetAllSession()
		{
			var session = _unitOfWork.SessionRepository.GetAllSessionWithTrainerandCategory();
			if (!session.Any()) return [];

			//return session.Select(S => new SessionViewModel
			//{
			//	Id = S.Id,
			//	Description = S.Description,
			//	StartDate = S.StartDate,
			//	EndDate = S.EndDate,
			//	Capacty = S.Capacty,
			//	TrainerName = S.SessionTrainer.Name,
			//	CategoryName = S.SessionCategory.CategoryName.ToString(),
			//	AvailableSlot = S.Capacty - _unitOfWork.SessionRepository.GetCountofBookedSlots(S.Id)


			//});
			var MappedSession = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(session);
			foreach (var Sessions in MappedSession)
			{
				Sessions.AvailableSlot = Sessions.Capacty - _unitOfWork.SessionRepository.GetCountofBookedSlots(Sessions.Id);
			}
			return MappedSession;
		}
        public IEnumerable<TrainerSessionViewModel> GetTrainersForDropDown()
        {
            var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
			return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerSessionViewModel>>(trainers);
        }

        public IEnumerable<CategorySelectViewModel> GetCategoriesForDropDown()
        {
           var categories= _unitOfWork.GetRepository<Category>().GetAll();
			return _mapper.Map<IEnumerable<Category>, IEnumerable<CategorySelectViewModel>>(categories);
        }


        public SessionViewModel? GetSessionById(int Sessionid)
		{
			var session = _unitOfWork.SessionRepository.GerSessionWithTrainerandCategory(Sessionid);
			if (session is null) return null;
			var MappedSession = _mapper.Map<Session, SessionViewModel>(session);
			MappedSession.AvailableSlot = MappedSession.Capacty - _unitOfWork.SessionRepository.GetCountofBookedSlots(MappedSession.Id);
			return MappedSession;

		}
		public UpdateSessionViewModel? GetSessionToUpdate(int sessionid)
		{
			var Session= _unitOfWork.SessionRepository.GetById(sessionid);
			if(!IsSessionAvailableToUpdate(Session!)) return null;

			return _mapper.Map<UpdateSessionViewModel>(Session);

		}

		public bool UpdateSession(int sessionid, UpdateSessionViewModel updateSession)
		{
			try
			{
				var Session= _unitOfWork.SessionRepository.GetById(sessionid);
				if (!IsSessionAvailableToUpdate(Session!)) return false;
				if(!IsTrainerExist(updateSession.TrainerId)) return false;

				if(!IsDateTimeValid(updateSession.StartDate, updateSession.EndDate) ) return false;

				_mapper.Map(updateSession, Session);
				Session!.UpdatedAt=DateTime.Now;
				_unitOfWork.GetRepository<Session>().Update(Session);
				return _unitOfWork.Savechange() > 0;


			}
			catch (Exception ex)
			{
				Console.WriteLine($"Update Session Faild {ex}");
				return false;
			}
		}

		public bool RemoveSession(int sessionid)
		{
			try
			{
				var session= _unitOfWork.SessionRepository.GetById(sessionid);
				if(!IsSessionAvailableForRemoving(session!))return false;

				_unitOfWork.SessionRepository.Delete(session!);
				return _unitOfWork.Savechange() > 0;

			}
			catch (Exception ex)
			{
				Console.WriteLine($"Remove Session Faild {ex}");
				return false;
			}
		}

		#region Helper
		private bool IsTrainerExist(int Trainerid)
		{

			return _unitOfWork.GetRepository<Trainer>().GetById(Trainerid) is not null;

		}

		private bool IsCategoryExist(int Categoryid)
		{
			return _unitOfWork.GetRepository<Category>().GetById(Categoryid) is not null;
		}
		private bool IsDateTimeValid(DateTime Startdate, DateTime Enddate)
		{
			return Startdate < Enddate;
		}

		private bool IsSessionAvailableToUpdate(Session session)
		{
			if (session is null) return false;
			//if session complete

			if (session.EndDate < DateTime.Now) return false;
			//if session Strarted
			if(session.StartDate <= DateTime.Now) return false;	

			//if session have active booking
			var HasactiveBooking= _unitOfWork.SessionRepository.GetCountofBookedSlots(session.Id) > 0;
			if (HasactiveBooking) return false;
			return true;
		}

		private bool IsSessionAvailableForRemoving(Session session)
		{
			if (session is null) return false;
			//if session started 
			if(session.StartDate <=DateTime.Now &&session.EndDate> DateTime.Now) return false;
			//if session is upcoming
			if(session.StartDate > DateTime.Now) return false;
			// if session have active booking
			var hasactivebooking=_unitOfWork.SessionRepository.GetCountofBookedSlots(session.Id) > 0;
			if (hasactivebooking) return false;
			return true;

		}





        #endregion
    }
}
