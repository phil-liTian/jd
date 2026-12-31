using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.MP.Models.AccountConfig;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    public class ServiceAccountController : BaseController
    {
        static ServiceAccountService _service = GlobalAppContext.ServiceProvider.GetRequiredService<ServiceAccountService>();
        // GET: ServiceAccount
        public ActionResult Index()
        {
            return Content("");
        }

        public ActionResult List()
        {
            return View();
        }
        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await _service.GetPage(pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
        public async Task<ActionResult> Add(long id = 0)
        {
            ServiceAccount account = null;
            ViewBag.Title = "编辑服务商账号";
            if (id > 0)
            {
                account = await _service.GetById(id);
            }
            if (account == null)
            {
                account = new ServiceAccount
                {
                    CreateTime = DateTime.Now,
                    CreateUserId = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.NickName,
                };
                ViewBag.Title = "新增服务商账号";
            }
            return View(account);
        }
        [HttpPost]
        public async Task<ActionResult> Add(ServiceAccountAddModel model)
        {
            try
            {
                var account = model.ToAccount();
                if (!string.IsNullOrEmpty(model.PlatformPayPublicKey))
                {
                    account.PlatformPayPublicKey = model.PlatformPayPublicKey.Replace("-----BEGIN PUBLIC KEY-----", "").Replace("-----END PUBLIC KEY-----", "").Replace("\r", "").Replace("\n", "").Trim();
                }
                if (!string.IsNullOrEmpty(model.PlatformPayPubKeyId))
                {
                    account.PlatformPayPubKeyId = model.PlatformPayPubKeyId.Trim();
                }
                account.Updator = Identity.CMSUser.NickName;
                account.UpdateTime = DateTime.Now;
                account.UpdateUserId = Identity.CMSUser.ID;
                await _service.SaveAccount(account);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<ActionResult> Remove(long id)
        {
            try
            {
                await _service.Remove(id);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }

        public async Task<ActionResult> ServiceAccountSelect(string selectId)
        {
            var list = await _service.GetAll();
            ViewBag.SelectId = selectId ?? "serviceAccount";
            return View(list);
        }

        /// <summary>
        /// 更新所有商场缓存下来的服务商的账号,刷数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ContentResult> UpdateAllServiceAccount()
        {
            List<string> result = await _service.UpdateMallServiceAccount();
            return Content(string.Join("\r\n", result));
        }


        /// <summary>
        /// 更新历史版本中心的服务商账号 刷数据，后面更新到核心功能中
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ContentResult> UpdateAllServiceAccountInVersion()
        {
            List<string> result = await _service.UpdateAllServiceAccountInVersion();
            return Content(string.Join("\r\n", result));
        }
    }
}