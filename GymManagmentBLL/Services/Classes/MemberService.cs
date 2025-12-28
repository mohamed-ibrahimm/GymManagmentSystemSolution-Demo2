using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.MembersViewModel;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Reposotories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class MemberService : IMemberService
	{
		private readonly IUnitOfWork _unitOfWork;

		public MemberService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public bool CreateMember(CreateMemberViewModel createMember)
		{
			try
			{
				if (ISEmailExist(createMember.Email) || IsphoneExist(createMember.Phone))
					return false;

				var member = new Member()
				{
					Name = createMember.Name,
					Email = createMember.Email,
					phone = createMember.Phone,
					Gender = createMember.Gender,

					DateOfBirth = createMember.DateOfBirth,
					Address = new Address()
					{
						City = createMember.City,
						Street = createMember.Street,
						BuildingNumber = createMember.BuildingNumber
					},
					HealthRecord = new HealthRecord()
					{
						Height = createMember.HealthRecord.Height,
						Weight = createMember.HealthRecord.Weight,
						BloodType = createMember.HealthRecord.BloodType,
						Note = createMember.HealthRecord.Note

					}

				};
			_unitOfWork.GetRepository<Member>().Add(member);
				return _unitOfWork.Savechange() > 0;

			}
			catch (Exception)
			{
				throw;
			}


		}

		public IEnumerable<MemberViewModels> GetAllMember()
		{
			var Members= _unitOfWork.GetRepository<Member>().GetAll();
			if (Members is null || !Members.Any()) return [];
			//var MemberViewModel = new List<MemberViewModels>();
			#region Way01
			//foreach(var member in Members)
			//{
			//	var memberviewmodel = new MemberViewModels()
			//	{
			//		Id=member.Id,
			//		Name= member.Name,
			//		Email = member.Email,
			//		Phone = member.phone,
			//		Phote=member.phote,
			//		Gender= member.Gender.ToString()


			//	};
			//	MemberViewModel.Add(memberviewmodel);
			//} 
			#endregion
			#region Way02
			var MemberViewModel = Members.Select(member => new MemberViewModels
			{
				Id = member.Id,
				Name = member.Name,
				Email = member.Email,
				Phone = member.phone,
				Photo = member.phote,
				Gender = member.Gender.ToString()

			});
			#endregion
			return MemberViewModel;
		}

		public MemberViewModels? GetMemberDetailes(int MemberId)
		{
			var Member= _unitOfWork.GetRepository<Member>().GetById(MemberId);
			if (Member is null) return null;
			var Viewmodel = new MemberViewModels()
			{
				Name = Member.Name,
				Email = Member.Email,
				Phone = Member.phone,
				Gender=Member.Gender.ToString(),
				DateOfBirth = Member.DateOfBirth.ToShortDateString(),
				Address = $"{Member.Address.BuildingNumber} , {Member.Address.Street}, {Member.Address.City}",
				Photo = Member.phote

			};
			//active membership
			var ActiveMembership= _unitOfWork.GetRepository<Membership>().GetAll(X=>X.MemberId==MemberId && X.Status=="Active")
				.FirstOrDefault();

			if (ActiveMembership is not null)
			{
				Viewmodel.MembershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();
				Viewmodel.MembershipEndDate = ActiveMembership.EndDate.ToShortDateString();
				var plane= _unitOfWork.GetRepository<Plane>().GetById(ActiveMembership.PlaneId);

				Viewmodel.PlaneName = plane?.Name;


			}
			return Viewmodel;
		}

		public MemberToUpdateViewModel? GetMemberToUpdate(int Memberid)
		{
			var member= _unitOfWork.GetRepository<Member>().GetById(Memberid);
			if (member is null) return null;

			return new MemberToUpdateViewModel()
			{
				Email = member.Email,
				Name = member.Name,
				Phone = member.phone,
				Photo=member.phote,
				BuildingNumber=member.Address.BuildingNumber,
				Street = member.Address.Street,
				City = member.Address.City,


			};
		}

	

		public bool UpdateMemberDetails(int MemberId, MemberToUpdateViewModel UpdatedMember)
		{
			try
			{
				if(ISEmailExist(UpdatedMember.Email)||IsphoneExist(UpdatedMember.Phone))
					return false;
				var member= _unitOfWork.GetRepository<Member>().GetById(MemberId);
				if(member is null) return false;
				member.Email = UpdatedMember.Email;
				member.phone=UpdatedMember.Phone;
				member.Address.BuildingNumber = UpdatedMember.BuildingNumber;
				member.Address.Street = UpdatedMember.Street;
				member.Address.City = UpdatedMember.City;
				member.UpdatedAt=DateTime.Now;
				 _unitOfWork.GetRepository<Member>().Update(member);
				return _unitOfWork.Savechange() > 0;
			}
			catch
			{
				return false;
			}
		}


		public bool RemoveMember(int MemberId)
		{
			var MemberRepo= _unitOfWork.GetRepository<Member>();
			var member = MemberRepo.GetById(MemberId);
			if (member is null) return false;

			var HasactiveMemberSession = _unitOfWork.GetRepository<MemberSession>().GetAll(x => x.MemberId == MemberId && x.Session.StartDate > DateTime.Now).Any();
			if (HasactiveMemberSession) return false;
			var MembershipRepo= _unitOfWork.GetRepository<Membership>();
			var Membership = MembershipRepo.GetAll(x => x.MemberId == MemberId);
			try
			{
				if (Membership.Any())
				{
					foreach (var membership in Membership)
					{
						MembershipRepo.Delete(membership);
					}
				}
				MemberRepo.Delete(member);
				return _unitOfWork.Savechange() > 0;
			}
			catch
			{
				return false;

			}
		}
		public HealthRecordViewModel? GetMemberHealthRecordDetails(int Memberid)
		{
			var Memberhealthrecord = _unitOfWork.GetRepository<HealthRecord>().GetById(Memberid);
			if (Memberhealthrecord is null) return null;
			return new HealthRecordViewModel()
			{
				BloodType = Memberhealthrecord.BloodType,
				Height = Memberhealthrecord.Height,
				Weight = Memberhealthrecord.Weight,
				Note = Memberhealthrecord.Note
			};

		}


		#region Helpermethod
		private bool ISEmailExist(string email)
		{
			return  _unitOfWork.GetRepository<Member>().GetAll(x=>x.Email == email).Any();	

		}

		private bool IsphoneExist(string phone)
		{
			return _unitOfWork.GetRepository<Member>().GetAll(x => x.phone == phone).Any();

		}
		#endregion
	}
}
