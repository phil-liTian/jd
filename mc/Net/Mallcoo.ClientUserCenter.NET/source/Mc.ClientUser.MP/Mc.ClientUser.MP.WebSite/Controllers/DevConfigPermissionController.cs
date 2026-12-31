using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Models;
using Mc.ClientUser.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckDevConfig(AdminOnly = true)]
    public class DevConfigPermissionController : BaseController
    {
        private readonly DevConfigPermissionBusiness business;
        private readonly IDevConfigIdentityProvider identity;
        private readonly ILogger<DevConfigPermissionController> logger;

        public DevConfigPermissionController(DevConfigPermissionBusiness business, IDevConfigIdentityProvider identity,
            ILogger<DevConfigPermissionController> logger)
        {
            this.business = business;
            this.identity = identity;
            this.logger = logger;
        }

        public IActionResult List() => View(new DevConfigPermissionListModel { Administrators = business.GetAdministrators() });

        [HttpPost]
        public async Task<IActionResult> ListView(string keyword, bool? enabled, int pageIndex = 1)
        {
            if (!ModelState.IsValid || pageIndex < 1 || pageIndex > 100000 || keyword?.Length > 128)
                return BadRequest("搜索参数不正确，请调整后重试");
            return PartialView(await business.QueryAsync(keyword, enabled, pageIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(string account, string tools)
        {
            var actor = identity.GetCurrentUser();
            if (!business.IsAdministrator(actor) || !identity.HasMpPermission()) return Denied();
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(account) || account.Length > 128)
                return JsonError("请输入有效的已有 MP 账号");
            try
            {
                var target = identity.FindByAccount(account.Trim());
                var error = await business.AddAsync(actor, target, ParseTools(tools));
                return error == null ? JsonSuccess("账号已添加") : JsonError(error);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "添加研发工具授权失败");
                return JsonError("账号查询或授权保存失败，请重试");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(long userId, long revision, string tools, bool enabled)
        {
            var actor = identity.GetCurrentUser();
            if (!business.IsAdministrator(actor) || !identity.HasMpPermission()) return Denied();
            if (!ModelState.IsValid || userId <= 0 || revision <= 0) return JsonError("账号或版本参数不正确");
            try
            {
                var target = identity.FindByID(userId);
                if (business.IsAdministrator(target)) return JsonError("配置管理员由配置文件维护，不能在页面修改");
                var error = await business.UpdateAsync(actor, userId, revision, ParseTools(tools), enabled);
                return error == null ? JsonSuccess(enabled ? "授权已保存" : "授权已停用") : JsonError(error);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "修改研发工具授权失败 UserID={UserID}", userId);
                return JsonError("账号查询或授权保存失败，请重试");
            }
        }

        [HttpPost]
        public async Task<IActionResult> HistoryView(long userId)
        {
            if (!ModelState.IsValid || userId <= 0) return BadRequest("账号参数不正确");
            var account = await business.GetAsync(userId);
            return account == null ? NotFound("账号授权不存在，请刷新列表") : PartialView(account);
        }

        private JsonResult Denied() => new JsonResult(new { success = false, msg = "只有配置管理员可以管理账号授权" }) { StatusCode = 403 };
        private static string[] ParseTools(string tools) => (tools ?? "").Split(',');
    }
}
