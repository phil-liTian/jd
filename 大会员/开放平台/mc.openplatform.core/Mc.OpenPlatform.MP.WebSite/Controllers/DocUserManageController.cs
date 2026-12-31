using Mc.OpenPlatform.MP.Service.Doc;
using Mc.OpenPlatform.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    /// <summary>
    /// 文档平台账号管理（走原有MP后台鉴权）
    /// </summary>
    public class DocUserManageController : BaseController
    {
        private static readonly DocUserService _docUserService = new DocUserService();

        /// <summary>
        /// 账号管理页
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 创建文档平台账号
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateAccount(string userName, string password, string nickName, string email)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return Json(new { success = false, msg = "用户名和密码不能为空" });

            var loginUser = Mc.OpenPlatform.MP.WebSite.Core.CheckLoginUtil.GetLoginUser();
            var createName = loginUser != null ? loginUser.ToString() : "管理员";
            var result = await _docUserService.CreateDocUser(userName, password, nickName, email, createName);
            if (!result)
                return Json(new { success = false, msg = "用户名已存在" });

            return Json(new { success = true, msg = "创建成功" });
        }
    }
}