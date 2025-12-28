using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.MembersViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentPL.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public ActionResult Index()
        {
            var members = _memberService.GetAllMember();
            return View(members);
        }
        //baseurl/Member/MemberDetails/ id = 5
        public ActionResult MemberDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "iD OF MEMBER CANT BE 0 OR NEGATIVE";
                return RedirectToAction(nameof(Index));
            }
            var member = _memberService.GetMemberDetailes(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
                return View(member);

        }
        public ActionResult HealthrecordDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "iD OF MEMBER CANT BE 0 OR NEGATIVE";
                return RedirectToAction(nameof(Index));
            }
            var healthrecord = _memberService.GetMemberHealthRecordDetails(id);
            if (healthrecord == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(healthrecord);
        }
        public ActionResult Create()
        {
            return View();
        }
        public ActionResult CreateMember(CreateMemberViewModel createMember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "Check Data And Missing Field ");
                return View(nameof(Create) , createMember);

            }
            bool result= _memberService.CreateMember(createMember);
            if (result)
            {
                TempData["SuccessMessage"]= "Member Created Successfully";
            }
            else
            {
                TempData["ErrorMessage"]= "Failed To Create Member";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
