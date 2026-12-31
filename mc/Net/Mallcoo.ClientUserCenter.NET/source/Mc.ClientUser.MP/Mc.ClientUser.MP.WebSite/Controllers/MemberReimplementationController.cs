using Mc.ClientUser.Entity;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckDevConfig(Tool = DevConfigPermissionBusiness.MemberReimplementation)]
    public class MemberReimplementationController : BaseController
    {
        private readonly IDataProtector protector;
        private readonly IDevConfigIdentityProvider identity;
        private readonly ILogger<MemberReimplementationController> logger;
        private readonly MemberReimplementationBusiness business = new MemberReimplementationBusiness();

        public MemberReimplementationController(IDataProtectionProvider protection, IDevConfigIdentityProvider identity,
            ILogger<MemberReimplementationController> logger)
        {
            protector = protection.CreateProtector("MemberReimplementation.Preview.v1");
            this.identity = identity;
            this.logger = logger;
        }

        public IActionResult List() => View();

        [HttpPost]
        public async Task<IActionResult> Malls(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword) || keyword.Length > 100) return JsonError("请输入项目名称或MallID，最多100字符");
            keyword = keyword.Trim();
            var filter = long.TryParse(keyword, out var id)
                ? Builders<Mc.Mall.Entity.Mall>.Filter.Eq(t => t.ID, id)
                : Builders<Mc.Mall.Entity.Mall>.Filter.Regex(t => t.Name, new BsonRegularExpression(Regex.Escape(keyword), "i"));
            var malls = await RepositoryContainer.Resolve<MallRepo>().GetListAsync(filter, null,
                Builders<Mc.Mall.Entity.Mall>.Sort.Ascending(t => t.ID), 20, 0, readPreference: ReadPreference.Primary);
            return Json(new { success = true, data = malls.Select(t => new { id = t.ID.ToString(), name = t.Name }) });
        }

        [HttpPost]
        public async Task<IActionResult> Preview(long mallId, MemberReimplementationOperation operation)
        {
            if (!ModelState.IsValid) return JsonError("项目或操作参数不正确");
            try
            {
                var actor = identity.GetCurrentUser();
                var task = await business.PreviewAsync(mallId, operation, actor);
                logger.LogInformation("会员重新实施预览 MallID={MallID} Operation={Operation} Operator={Operator} Counts={Counts}",
                    task.MallID, task.Operation, task.Operator, string.Join(",", task.EstimatedCounts));
                return Json(new { success = true, token = protector.Protect(JsonConvert.SerializeObject(task)),
                    confirmation = MemberReimplementationRules.Confirmation(task), operation = MemberReimplementationRules.Name(operation),
                    counts = task.EstimatedCounts,
                    expiresAtUtc = task.CreateTimeUtc.AddMinutes(MemberReimplementationRules.PreviewValidMinutes) });
            }
            catch (ArgumentException ex) { return JsonError(ex.Message); }
            catch (Exception ex)
            {
                logger.LogError(ex, "会员重新实施预览失败 MallID={MallID}", mallId);
                return JsonError("预览失败，请稍后重试或联系研发检查查询索引");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(string token, string confirmation, string reason, bool acknowledged)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(token) || token.Length > 20000) return JsonError("请重新预览确认");
            MemberReimplementationTask preview;
            try { preview = JsonConvert.DeserializeObject<MemberReimplementationTask>(protector.Unprotect(token)); }
            catch { return JsonError("预览凭据失效，请重新预览确认"); }
            try
            {
                var actor = identity.GetCurrentUser();
                var error = await business.StartAsync(preview, actor, confirmation, reason, acknowledged);
                if (error == null)
                {
                    logger.LogInformation("会员重新实施任务已创建 TaskID={TaskID} MallID={MallID} Operation={Operation} Operator={Operator}",
                        preview.ID, preview.MallID, preview.Operation, actor?.Account);
                    return JsonSuccess("任务已提交，可关闭页面；请在执行记录中查看进度");
                }
                logger.LogWarning("会员重新实施提交被拒绝 TaskID={TaskID} MallID={MallID} Operation={Operation} Operator={Operator} Error={Error}",
                    preview.ID, preview.MallID, preview.Operation, actor?.Account, error);
                return JsonError(error);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "会员重新实施提交失败 MallID={MallID}", preview?.MallID);
                return JsonError("提交结果未确认，请先刷新执行记录；需要重试时使用本次确认，避免重复创建");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Resume(string taskId, string confirmation, string reason, bool acknowledged) =>
            Control(taskId, confirmation, reason, acknowledged, false);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Cancel(string taskId, string confirmation, string reason, bool acknowledged) =>
            Control(taskId, confirmation, reason, acknowledged, true);

        private async Task<IActionResult> Control(string taskId, string confirmation, string reason, bool acknowledged, bool cancel)
        {
            if (!ModelState.IsValid || !Guid.TryParseExact(taskId, "N", out _)) return JsonError("任务参数不正确");
            try
            {
                var actor = identity.GetCurrentUser();
                var error = await business.ControlAsync(taskId, actor, confirmation, reason, acknowledged, cancel);
                if (error == null)
                {
                    logger.LogInformation("会员重新实施控制成功 TaskID={TaskID} Action={Action} Operator={Operator}",
                        taskId, cancel ? "Cancel" : "Resume", actor?.Account);
                    return JsonSuccess(cancel ? "任务已取消，已执行的数据不会恢复" : "已继续，等待后台执行");
                }
                logger.LogWarning("会员重新实施控制被拒绝 TaskID={TaskID} Action={Action} Operator={Operator} Error={Error}",
                    taskId, cancel ? "Cancel" : "Resume", actor?.Account, error);
                return JsonError(error);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "会员重新实施控制失败 TaskID={TaskID}", taskId);
                return JsonError("操作结果未确认，请刷新执行记录");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ListView(long mallId, int pageIndex = 1)
        {
            if (!ModelState.IsValid || mallId <= 0 || pageIndex < 1 || pageIndex > 10000) return BadRequest("项目或页码不正确");
            try
            {
                var tasks = await RepositoryContainer.Resolve<MemberReimplementationTaskRepo>().QueryAsync(mallId, pageIndex);
                ViewBag.HasNext = tasks.Count > 20;
                ViewBag.PageIndex = pageIndex;
                return PartialView(tasks.Take(20).ToList());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "会员重新实施执行记录查询失败 MallID={MallID} Page={Page}", mallId, pageIndex);
                return Content("执行记录加载失败，请稍后重试");
            }
        }
    }
}
