using GymManagmentBLL.ViewModels.MembersViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Interfaces
{
	public interface IMemberService
	{
		IEnumerable<MemberViewModels> GetAllMember();

		bool CreateMember(CreateMemberViewModel createMember);

		MemberViewModels? GetMemberDetailes(int MemberId);

		MemberToUpdateViewModel? GetMemberToUpdate(int Memberid);
		HealthRecordViewModel? GetMemberHealthRecordDetails(int Memberid);


		bool UpdateMemberDetails(int MemberId, MemberToUpdateViewModel UpdatedMember);

		bool RemoveMember(int MemberId);
	}
}
