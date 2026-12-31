using Mc.OpenPlatform.Entity.Doc;
using Mc.OpenPlatform.MP.Service.Doc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    /// <summary>
    /// 文档平台控制器 - 不走原有鉴权体系
    /// </summary>
    public class DocController : Controller
    {
        private static readonly DocUserService _docUserService = new DocUserService();

        private const string SESSION_DOC_USER = "DocUser";

        #region 工具方法

        private DocUser GetCurrentDocUser()
        {
            var json = HttpContext.Session.GetString(SESSION_DOC_USER);
            if (string.IsNullOrEmpty(json)) return null;
            return JsonConvert.DeserializeObject<DocUser>(json);
        }

        private void SetCurrentDocUser(DocUser user)
        {
            HttpContext.Session.SetString(SESSION_DOC_USER, JsonConvert.SerializeObject(user));
        }

        #endregion

        #region 登录

        /// <summary>
        /// 登录页
        /// </summary>
        [HttpGet]
        public IActionResult Login()
        {
            if (GetCurrentDocUser() != null)
                return RedirectToAction("Index");
            return View();
        }

        /// <summary>
        /// 登录提交
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Login(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return Json(new { success = false, msg = "用户名或密码不能为空" });

            var user = await _docUserService.Login(userName, password);
            if (user == null)
                return Json(new { success = false, msg = "用户名或密码错误" });

            SetCurrentDocUser(user);
            return Json(new { success = true });
        }

        /// <summary>
        /// 退出登录
        /// </summary>
        public IActionResult Logout()
        {
            HttpContext.Session.Remove(SESSION_DOC_USER);
            return RedirectToAction("Login");
        }

        #endregion

        #region 文档主页

        /// <summary>
        /// 文档主页（无需登录）
        /// </summary>
        public IActionResult Index(string doc = "intro")
        {
            ViewBag.CurrentDoc = doc;
            ViewBag.CurrentUser = GetCurrentDocUser();
            return View();
        }

        #endregion

        #region 实名认证

        /// <summary>
        /// 实名认证页（需要登录）
        /// </summary>
        public IActionResult Auth()
        {
            var user = GetCurrentDocUser();
            if (user == null) return RedirectToAction("Login");
            ViewBag.CurrentUser = user;
            return View();
        }

        /// <summary>
        /// 提交个人实名认证
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SubmitPersonAuth(string realName, int idCardType, string idCardNo)
        {
            var user = GetCurrentDocUser();
            if (user == null) return Json(new { success = false, msg = "请先登录" });

            if (string.IsNullOrWhiteSpace(realName) || string.IsNullOrWhiteSpace(idCardNo))
                return Json(new { success = false, msg = "请填写完整信息" });

            var result = await _docUserService.SubmitPersonAuth(user.ID, realName, idCardType, idCardNo);
            return Json(new { success = result });
        }

        /// <summary>
        /// 提交企业实名认证
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SubmitCompanyAuth(string companyName, string creditCode,
            string legalPerson, string bankName, string bankAccount, int verifyAmount)
        {
            var user = GetCurrentDocUser();
            if (user == null) return Json(new { success = false, msg = "请先登录" });

            if (string.IsNullOrWhiteSpace(companyName) || string.IsNullOrWhiteSpace(creditCode)
                || string.IsNullOrWhiteSpace(legalPerson) || string.IsNullOrWhiteSpace(bankName)
                || string.IsNullOrWhiteSpace(bankAccount))
                return Json(new { success = false, msg = "请填写完整信息" });

            var result = await _docUserService.SubmitCompanyAuth(user.ID, companyName, creditCode, legalPerson, bankName, bankAccount, verifyAmount);
            return Json(new { success = result });
        }

        /// <summary>
        /// 获取当前用户认证信息（Ajax）
        /// </summary>
        public async Task<IActionResult> GetAuthInfo()
        {
            var user = GetCurrentDocUser();
            if (user == null) return Json(new { success = false, msg = "请先登录" });

            var auth = await _docUserService.GetRealName(user.ID);
            return Json(new { success = true, data = auth });
        }

        /// <summary>
        /// 认证详情页
        /// </summary>
        public async Task<IActionResult> AuthDetail()
        {
            var user = GetCurrentDocUser();
            if (user == null) return RedirectToAction("Login");
            ViewBag.CurrentUser = user;
            ViewBag.AuthInfo = await _docUserService.GetRealName(user.ID);
            return View();
        }

        #endregion

        #region 意见反馈

        /// <summary>
        /// 意见反馈页（无需登录）
        /// </summary>
        public IActionResult Feedback()
        {
            ViewBag.CurrentUser = GetCurrentDocUser();
            return View();
        }

        /// <summary>
        /// 提交意见反馈
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SubmitFeedback(int category, string title, string content, string contact)
        {
            if (string.IsNullOrWhiteSpace(title))
                return Json(new { success = false, msg = "请填写反馈标题" });
            if (string.IsNullOrWhiteSpace(content))
                return Json(new { success = false, msg = "请填写反馈内容" });

            var user = GetCurrentDocUser();
            var userID = user?.ID ?? 0;
            var userName = user?.NickName ?? user?.UserName ?? "匿名";

            var result = await _docUserService.SubmitFeedback(userID, userName, category, title, content, contact);
            return Json(new { success = result });
        }

        #endregion
    }
}