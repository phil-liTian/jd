using Mallcoo.Transfer.Protocol;
using Mallcoo.Transfer.Service.Client;
using Mc.PayCenter.Enum.Std;
using Mc.PayCenter.Protocol.Std;
using Mc.Settlement.Business;
using Mc.Settlement.Entity;
using Mc.Settlement.Enum;
using Mc.Settlement.MP.WebSite.Filter;
using Mc.Settlement.MP.WebSite.Util;
using Mc.Settlement.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;

namespace Mc.Settlement.MP.WebSite.Controllers
{
    public class SettlementController : BaseController
    {
        private CashPoolingBusiness _cashPoolingBusiness;
        private CashPlatformBussiness _cashPlatformBussiness;
        private PlatformAccountBussiness _platformAccountBussiness;
        public SettlementController(CashPoolingBusiness cashPoolingBusiness, CashPlatformBussiness cashPlatformBussiness, PlatformAccountBussiness platformAccountBussiness)
        {
            _cashPoolingBusiness = cashPoolingBusiness;
            _cashPlatformBussiness = cashPlatformBussiness;
            _platformAccountBussiness = platformAccountBussiness;
        }
        // GET: Settlement
        [CheckPermission(PermissionList.SettlementList)]
        public async Task<ActionResult> List()
        {
            var CashPlatforms = new List<CashPlatform>();
            CashPlatforms = await _cashPlatformBussiness.GetList(Status.Normal);
            ViewBag.CashPlat = CashPlatforms;
            return View();
        }
        [CheckPermission(PermissionList.SettlementList)]
        public async Task<ActionResult> ListView(string no, string approveNo, string agreementNo, string mallCashNo, string jsFunc, long? mallID, CashPoolingOperationType? operationType, long? cashPlatformID, int pageIndex = 1, int pageSize = 20)
        {
            var data = await _cashPoolingBusiness.GetDetailList(no, approveNo, agreementNo, mallCashNo, mallID, operationType, cashPlatformID, pageIndex, pageSize);
            long count = data.total;
            ViewBag.CashPlat = await _cashPlatformBussiness.GetList(Status.Normal);
            var recharge = data._list.Where(o => o.OperationType == CashPoolingOperationType.Recharge).Sum(o => o.Amount) + "";
            var cash = data._list.Where(o => o.OperationType == CashPoolingOperationType.Cashout).Sum(o => o.Amount) + "";
            ViewBag.pager = new Util.PageHelper().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})", recharge: recharge, cash: cash);

            return View(data._list);
        }
        [CheckPermission(PermissionList.SettlementCreate)]
        public async Task<ActionResult> Add()
        {
            var CashPlatforms = new List<CashPlatform>();
            CashPlatforms = await _cashPlatformBussiness.GetList(Status.Normal);
            ViewBag.MallList = await GetAllMallList();
            ViewBag.CashPlat = CashPlatforms;
            return View();
        }

        /// <summary>
        /// 生成调整记录
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> CreateCashPoll(CashPoolingDetail m)
        {
            try
            {
                m.Creator = base.Identity.CMSUser.Name;
                m.CreatorID = base.Identity.CMSUser.ID;
                decimal tempAmount = Convert.ToDecimal(m.Amount);
                m.Amount = Convert.ToDouble(tempAmount * 100);
                await _cashPoolingBusiness.CreateCashPoolingDetail(m);
                return Json(new { success = true, err = "" });
            }
            catch (Exception e)
            {
                return Json(new { success = false, err = e.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckCashPool(CashPoolingDetail m)
        {
            var success = await _cashPoolingBusiness.CheckCashPool(m);
            return Json(new { success });
        }
        /// <summary>
        /// 获取资金池信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cashPlatformID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetCashPooling(long mallID, long cashPlatformID, string mchNo)
        {
            var data = await _cashPoolingBusiness.GetCashPooling(mallID, cashPlatformID, mchNo);
            if (data != null)
            {
                data.AvailableMoney = data.AvailableMoney / 100;
            }
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetMallList(string keyword, int pageIndex = 1)
        {
            var dic = new Dictionary<string, string>();
            dic.Add("status", "1");
            dic.Add("keywords", keyword);
            dic.Add("pageIndex", pageIndex + "");
            dic.Add("pageSize", "20");
            var data = await Util.HttpHelper.PostUrl("Mall/GetMallList", dic);
            return Json(data);
        }
        private async Task<List<ResMallInfo>> GetAllMallList()
        {
            var result = new List<ResMallInfo>();
            try
            {
                var dic = new Dictionary<string, string>();
                dic.Add("status", "1");
                dic.Add("keywords", "");
                dic.Add("pageIndex", "1");
                dic.Add("pageSize", "999999");
                var res = await Util.HttpHelper.PostUrl("Mall/GetMallList", dic);
                var mallRes = JsonConvert.DeserializeObject<MallResponse>(res);
                if (mallRes.Status == 200)
                    result = mallRes.d;
                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }
        [HttpGet]
        public async Task<JsonResult> GetServicesList(long mallId, long platformID)
        {
            var res = new PayResponse<PlatformAccountResult>();
            res= await _platformAccountBussiness.GetPlatformAccount(mallId, platformID);
            return Json(res);
        }
    }
}