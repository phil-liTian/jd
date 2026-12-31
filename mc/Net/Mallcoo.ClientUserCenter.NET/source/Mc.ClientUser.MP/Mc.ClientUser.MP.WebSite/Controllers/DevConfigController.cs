using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Repository;
using MongoDB.Driver;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckDevConfig(Tool = DevConfigPermissionBusiness.AliPayCardUpgrade)]
    public class DevConfigController : BaseController
    {
        public const int UpgradeDetailPageSize = 10;

        private static readonly AliPayCardUpgradeTaskRepo TaskRepo = RepositoryContainer.Resolve<AliPayCardUpgradeTaskRepo>();
        private static readonly AliPayCardUpgradeDetailRepo DetailRepo = RepositoryContainer.Resolve<AliPayCardUpgradeDetailRepo>();
        private static readonly AliPayCardUpgradeLogRepo LogRepo = RepositoryContainer.Resolve<AliPayCardUpgradeLogRepo>();
        private static readonly AliPayCardConfigChangeLogRepo ChangeLogRepo = RepositoryContainer.Resolve<AliPayCardConfigChangeLogRepo>();
        private static readonly AliPayCRMConfigRepo ConfigRepo = RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
        private static readonly MemberCardConfigSNSRepo TemplateRepo = RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
        private static readonly MemberCardConfigRepo CardConfigRepo = RepositoryContainer.Resolve<MemberCardConfigRepo>();
        private static readonly MallRepo MallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static readonly AliPayCardUpgradeMpBusiness UpgradeBusiness = new AliPayCardUpgradeMpBusiness();

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AliPayCardUpgradeList()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AliPayCardUpgradeListView(string keyword, string statuses, DateTime? start, DateTime? end, int pageIndex = 1)
        {
            const int pageSize = 20;
            IReadOnlyCollection<long> mallIds = null;
            if (long.TryParse(keyword, out var mallId))
            {
                mallIds = new List<long> { mallId };
            }
            else if (!string.IsNullOrWhiteSpace(keyword))
            {
                var malls = await MallRepo.GetListAsync(t => t.Name.Contains(keyword)) ?? new List<Mc.Mall.Entity.Mall>();
                mallIds = malls.Select(t => t.ID).ToList();
                if (mallIds.Count == 0)
                {
                    ViewBag.MallNames = new Dictionary<long, string>();
                    ViewBag.Versions = new Dictionary<long, int>();
                    return PartialView(new List<AliPayCardUpgradeTask>());
                }
            }

            List<int> statusList = null;
            if (!string.IsNullOrWhiteSpace(statuses))
            {
                statusList = new List<int>();
                foreach (var part in statuses.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!int.TryParse(part, out var status))
                    {
                        return Content("状态参数不正确");
                    }
                    statusList.Add(status);
                }
            }

            var page = await TaskRepo.QueryPageAsync(mallIds, statusList, start, end, pageIndex, pageSize) ?? new List<AliPayCardUpgradeTask>();
            var pageMallIds = page.Select(t => t.MallID).Distinct().ToList();
            var mallMap = (await MallRepo.GetListAsync(t => pageMallIds.Contains(t.ID)) ?? new List<Mc.Mall.Entity.Mall>())
                .ToDictionary(t => t.ID, t => t.Name);
            var configMap = (await ConfigRepo.GetListAsync(t => pageMallIds.Contains(t.MallID),
                    readPreference: ReadPreference.Primary) ?? new List<AliPayCRMConfig>())
                .GroupBy(t => t.MallID)
                .ToDictionary(t => t.Key, t => t.First());
            ViewBag.MallNames = mallMap;
            ViewBag.Versions = configMap.ToDictionary(t => t.Key, t => AliPayCardRules.ResolveCardVersion(true, t.Value.CardVersion));
            ViewBag.UpgradeTaskIds = configMap.ToDictionary(t => t.Key, t => t.Value.UpgradeTaskID);
            return PartialView(page);
        }

        public async Task<IActionResult> AliPayCardUpgradeDetail(long taskId, string tab = null)
        {
            var task = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.Primary);
            if (task == null)
            {
                return Content("任务不存在");
            }

            var mall = await MallRepo.GetAsync(t => t.ID == task.MallID);
            ViewBag.MallName = mall?.Name;
            var config = await ConfigRepo.GetAsync(t => t.MallID == task.MallID, readPreference: ReadPreference.Primary);
            ViewBag.Config = config;
            ViewBag.CanSkip = AliPayCardUpgradeManualSkipRules.CanControl(task, config);
            ViewBag.ActivePanel = tab is "failed" or "details" or "logs" or "changes" or "templates" or "auth" ? tab : "overview";
            return View(task);
        }

        [HttpPost]
        public async Task<IActionResult> AddMalls(string mallIds)
        {
            var ids = (mallIds ?? "").Split(new[] { ',', '，', ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => long.TryParse(x.Trim(), out var id) ? id : 0)
                .Where(x => x > 0);
            var user = Operator();
            var mallList = ids.ToList();
            if (mallList.Count == 0)
            {
                return Json(new { success = false, err = CodeEnum.ParamsError.GetDesc() });
            }
            var results = await UpgradeBusiness.AddMallsAsync(mallList, user.id, user.name);
            return Json(new
            {
                success = true,
                results = (results ?? new List<AliPayCardUpgradeMallResult>()).Select(x => new { mallID = x.MallID, success = x.Success, message = x.Message })
            });
        }

        [HttpPost]
        public async Task<IActionResult> Readd(long taskId)
        {
            var user = Operator();
            if (taskId <= 0)
            {
                return Json(new { success = false, err = CodeEnum.ParamsError.GetDesc() });
            }
            var err = await UpgradeBusiness.ReaddAsync(taskId, user.id, user.name);
            return Json(new { success = err == null, err });
        }

        [HttpPost]
        public async Task<IActionResult> CheckConfig(long taskId)
        {
            var user = Operator();
            if (taskId <= 0)
            {
                return Json(new { success = false, err = CodeEnum.ParamsError.GetDesc() });
            }
            var err = await UpgradeBusiness.CheckConfigAsync(taskId, user.id, user.name);
            return Json(new { success = err == null, err });
        }

        [HttpPost]
        public async Task<IActionResult> Start(long taskId)
        {
            var user = Operator();
            if (taskId <= 0)
            {
                return Json(new { success = false, err = CodeEnum.ParamsError.GetDesc() });
            }
            var err = await UpgradeBusiness.StartAsync(taskId, user.id, user.name);
            return Json(new { success = err == null, err, msg = err == null ? "已开始，等待周期任务" : null });
        }

        [HttpPost]
        public async Task<IActionResult> Pause(long taskId)
        {
            var user = Operator();
            if (taskId <= 0)
            {
                return Json(new { success = false, err = CodeEnum.ParamsError.GetDesc() });
            }
            var err = await UpgradeBusiness.PauseAsync(taskId, user.id, user.name);
            return Json(new { success = err == null, err });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(long taskId)
        {
            var user = Operator();
            if (taskId <= 0)
            {
                return Json(new { success = false, err = CodeEnum.ParamsError.GetDesc() });
            }
            var err = await UpgradeBusiness.CancelAsync(taskId, user.id, user.name);
            return Json(new { success = err == null, err });
        }

        [HttpPost]
        public async Task<IActionResult> Rollback(long taskId)
        {
            var user = Operator();
            if (taskId <= 0)
            {
                return Json(new { success = false, err = CodeEnum.ParamsError.GetDesc() });
            }
            var err = await UpgradeBusiness.RollbackAsync(taskId, user.id, user.name);
            return Json(new { success = err == null, err, msg = err == null ? "回滚已提交，等待周期任务" : null });
        }

        [HttpPost]
        public async Task<IActionResult> RetryFailed(long taskId, string detailIds)
        {
            var ids = new List<long>();
            foreach (var part in (detailIds ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (!long.TryParse(part, out var id))
                {
                    return Json(new { success = false, err = "明细参数不正确" });
                }
                ids.Add(id);
            }
            var user = Operator();
            if (taskId <= 0 || ids.Count == 0)
            {
                return Json(new { success = false, err = CodeEnum.ParamsError.GetDesc() });
            }
            var err = await UpgradeBusiness.RetryFailedDetailsAsync(taskId, ids, user.id, user.name);
            return Json(new { success = err == null, err });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SkipFailedDetail(long taskId, long detailId, string reason)
        {
            reason = reason?.Trim();
            if (!ModelState.IsValid || taskId <= 0 || detailId <= 0)
                return Json(new { success = false, err = "任务或明细参数不正确", msg = (string)null });
            if (string.IsNullOrEmpty(reason) || reason.Length > 500)
                return Json(new { success = false, err = "跳过原因去除首尾空白后须为1至500字符", msg = (string)null });
            var user = Operator();
            if (user.id <= 0)
                return Json(new { success = false, err = "登录已失效，请重新登录", msg = (string)null });
            var err = await new AliPayCardUpgradeManualSkipBusiness(new AliPayCardUpgradeStore())
                .SkipAsync(taskId, detailId, reason, user.id, user.name);
            return Json(new { success = err == null, err, msg = err == null ? "已人工跳过，统计和升级日志等待周期归集；失败或暂停任务需手动恢复。" : null });
        }

        [HttpPost]
        public async Task<IActionResult> UpgradeLogListView(long taskId, int pageIndex = 1)
        {
            var logs = await LogRepo.GetListAsync(Builders<AliPayCardUpgradeLog>.Filter.Eq(t => t.TaskID, taskId), null,
                Builders<AliPayCardUpgradeLog>.Sort.Descending(t => t.CreateTime).Descending(t => t.ID),
                UpgradeDetailPageSize + 1, (Math.Max(pageIndex, 1) - 1) * UpgradeDetailPageSize)
                ?? new List<AliPayCardUpgradeLog>();
            return PartialView(UpgradeDetailPage(logs));
        }

        [HttpPost]
        public async Task<IActionResult> ConfigChangeLogListView(long mallId, int pageIndex = 1)
        {
            var logs = await ChangeLogRepo.GetListAsync(Builders<AliPayCardConfigChangeLog>.Filter.Eq(t => t.MallID, mallId), null,
                Builders<AliPayCardConfigChangeLog>.Sort.Descending(t => t.CreateTime).Descending(t => t.ID),
                UpgradeDetailPageSize + 1, (Math.Max(pageIndex, 1) - 1) * UpgradeDetailPageSize)
                ?? new List<AliPayCardConfigChangeLog>();
            return PartialView(UpgradeDetailPage(logs));
        }

        [HttpPost]
        public async Task<IActionResult> FailedDetailListView(long taskId, int pageIndex = 1)
        {
            var task = await TaskRepo.GetAsync(taskId, readPreference: ReadPreference.Primary);
            if (task == null) return NotFound("任务不存在");
            var modern = task.TaskModelVersion == 2;
            var details = await DetailRepo.GetListAsync(
                AliPayCardUpgradeDetailQuery.CreateFilter(taskId, modern, null, "failed"),
                null, Builders<AliPayCardUpgradeDetail>.Sort.Ascending(t => t.ID), UpgradeDetailPageSize + 1,
                (Math.Max(pageIndex, 1) - 1) * UpgradeDetailPageSize,
                readPreference: ReadPreference.Primary) ?? new List<AliPayCardUpgradeDetail>();
            ViewBag.Modern = modern;
            var config = await ConfigRepo.GetAsync(t => t.MallID == task.MallID, readPreference: ReadPreference.Primary);
            ViewBag.CanSkip = AliPayCardUpgradeManualSkipRules.CanControl(task, config)
                && !AliPayCardUpgradeManualSkipRules.HasPendingBatch(task);
            ViewBag.UpgradeTask = task;
            return PartialView(UpgradeDetailPage(details));
        }

        [HttpPost]
        public async Task<IActionResult> UpgradeDetailListView(long taskId, string userId, string status, int pageIndex = 1,
            string rollbackStatus = null)
        {
            if (taskId <= 0 || !AliPayCardUpgradeDetailQuery.TryParseUserId(userId, out var parsedUserId)
                || !AliPayCardUpgradeDetailQuery.IsValidStatus(status)
                || !AliPayCardUpgradeDetailQuery.IsValidRollbackStatus(rollbackStatus))
            {
                return BadRequest("请输入有效的用户 ID 和处理状态");
            }
            var task = await TaskRepo.GetAsync(taskId);
            if (task == null) return NotFound("任务不存在");
            var modern = task.TaskModelVersion == 2;
            var details = await DetailRepo.GetListAsync(
                AliPayCardUpgradeDetailQuery.CreateFilter(taskId, modern, parsedUserId, status, rollbackStatus),
                null, Builders<AliPayCardUpgradeDetail>.Sort.Ascending(t => t.ID), UpgradeDetailPageSize + 1,
                (Math.Max(pageIndex, 1) - 1) * UpgradeDetailPageSize,
                readPreference: ReadPreference.PrimaryPreferred) ?? new List<AliPayCardUpgradeDetail>();
            ViewBag.Modern = modern;
            ViewBag.Filtered = parsedUserId.HasValue || !string.IsNullOrEmpty(status) || !string.IsNullOrEmpty(rollbackStatus);
            return PartialView(UpgradeDetailPage(details));
        }

        [HttpPost]
        public async Task<IActionResult> AliPayCardTemplateListView(long taskId, string version, int pageIndex = 1)
        {
            const int pageSize = UpgradeDetailPageSize;
            if (taskId <= 0 || pageIndex < 1 || pageIndex > int.MaxValue / pageSize
                || !AliPayCardTemplateQuery.IsValidVersion(version))
            {
                return BadRequest("请选择有效的模板版本和页码");
            }
            var task = await TaskRepo.GetAsync(taskId);
            if (task == null) return NotFound("任务不存在");
            var projection = Builders<Mc.ClientUser.Entity.MemberCardConfigSNS>.Projection
                .Include(t => t.ID).Include(t => t.MallID).Include(t => t.MemberCardConfigID)
                .Include(t => t.RefID).Include(t => t.SNSType).Include(t => t.CardVersion)
                .Include(t => t.IsDeleted).Include(t => t.CreateTime);
            var documents = await TemplateRepo.GetCollection(ReadPreference.Primary)
                .Find(AliPayCardTemplateQuery.CreateFilter(task.MallID, version))
                .Sort(Builders<Mc.ClientUser.Entity.MemberCardConfigSNS>.Sort.Descending(t => t.ID))
                .Skip((pageIndex - 1) * pageSize).Limit(pageSize + 1).Project(projection).ToListAsync();
            var templates = UpgradeDetailPage(documents.Select(AliPayCardTemplateQuery.ReadTemplate).ToList());
            var config = await ConfigRepo.GetAsync(t => t.MallID == task.MallID, readPreference: ReadPreference.Primary);
            var cardIds = templates.Where(t => t.MemberCardConfigID > 0).Select(t => t.MemberCardConfigID).Distinct().ToList();
            var cardNames = new Dictionary<long, string>();
            if (cardIds.Count > 0)
            {
                var cards = await CardConfigRepo.GetListAsync(t => t.MallID == task.MallID && cardIds.Contains(t.ID))
                    ?? new List<Mc.ClientUser.Entity.MemberCardConfig>();
                cardNames = cards.GroupBy(t => t.ID).ToDictionary(t => t.Key, t => t.First().Title);
            }
            return PartialView(new AliPayCardTemplateListModel
            {
                Templates = templates,
                CardNames = cardNames,
                CurrentVersion = AliPayCardRules.ResolveCardVersion(config != null, config?.CardVersion ?? 0),
                TargetTemplateID = task.TargetTemplateID,
                Filtered = !string.IsNullOrEmpty(version)
            });
        }

        [HttpPost]
        [CheckLogin]
        public async Task<IActionResult> AliPayAppAuthListView(long taskId)
        {
            if (taskId <= 0) return BadRequest("任务参数不正确");
            var task = await TaskRepo.GetAsync(taskId);
            if (task == null) return NotFound("任务不存在");
            var result = await AliPayAppAuthQuery.LoadAsync(task.MallID);
            if (result.Error != null) return Json(new { success = false, err = result.Error });
            return PartialView(result.Model);
        }

        private List<T> UpgradeDetailPage<T>(List<T> items)
        {
            Response.Headers["X-Page-Has-Next"] = items.Count > UpgradeDetailPageSize ? "true" : "false";
            if (items.Count > UpgradeDetailPageSize)
            {
                items.RemoveRange(UpgradeDetailPageSize, items.Count - UpgradeDetailPageSize);
            }
            Response.Headers["X-Page-Document-Count"] = items.Count.ToString();
            return items;
        }

        [HttpPost]
        public async Task<IActionResult> UpgradeDetailView(long taskId, long detailId)
        {
            if (taskId <= 0 || detailId <= 0) return BadRequest("明细参数不正确");
            var task = await TaskRepo.GetAsync(taskId);
            if (task == null) return NotFound("任务不存在");
            var detail = await DetailRepo.GetAsync(d => d.TaskID == taskId && d.ID == detailId,
                readPreference: ReadPreference.PrimaryPreferred);
            if (detail == null) return NotFound("本任务中没有这条明细");
            ViewBag.Modern = task.TaskModelVersion == 2;
            return PartialView(detail);
        }

        public static string StatusName(int status)
        {
            return status switch
            {
                0 => "未纳入",
                10 => "待检查",
                11 => "待配置",
                12 => "已配置",
                20 => "升级中",
                21 => "已暂停",
                22 => "升级失败",
                30 => "升级完成",
                40 => "回滚中",
                41 => "回滚失败",
                42 => "回滚完成",
                90 => "已取消",
                _ => status.ToString()
            };
        }

        private (long id, string name) Operator()
        {
            var user = CheckLoginUtil.GetLoginUser();
            return (user?.ID ?? 0, user?.Name ?? "");
        }
    }
}
