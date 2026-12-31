using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Tuan.API.ContractModel.Order;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class AliAppAuthController : BaseController
    {
        #region repo
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        #endregion

        [CheckPermission(PermissionList.AliAppAuthList)]
        public async Task<ActionResult> AliAppAuthList()
        {
            ViewBag.AppTypeModels = await GetAllAppTypeModels();
            ViewBag.AlipayAppAuthorizationUrl = WebConfig.AlipayAppAuthorizationUrl;
            ViewBag.AlipayAppAuthorizationUrl2 = WebConfig.AlipayAppAuthorizationUrl2;
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [CheckPermission(PermissionList.AliAppAuthList)]
        public async Task<ActionResult> ListView(string keyword, long? mallID, string isvAccount, int? status, long? ID, List<OPService.Enum.AliAppBizType> appTypes, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            keyword = keyword?.Trim();
            var request = new OPService.ContractModel.Ali.GetAppAuthListRequest
            {
                Status = status
            };
            var res = await Mc.OPService.Client.APIClient.GetInstance.GetAppAuthListAsync(request);
            var data = res.Data;
            if (data == null)
            {
                data = new List<OPService.ContractModel.Ali.AppAuthDTO>();
            }

            if (mallID.HasValue)
            {
                data = data.Where(t => t.MallInfos.Exists(s => s.MallID == mallID)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(isvAccount))
            {
                data = data.Where(t => t.ISVAccount == isvAccount).ToList();
            }

            if (appTypes != null)
            {
                data = data.Where(t => t.AppTypes != null && appTypes.Intersect(t.AppTypes).Any()).ToList();
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                data = data.Where(t => t.MallInfos.Exists(s => s.AlipayMallID != null && s.AlipayMallID.Contains(keyword) || s.AlipayMallName != null && s.AlipayMallName.Contains(keyword)) ||
                    t.AliMallID != null && t.AliMallID.Contains(keyword) ||
                    t.AliMallName != null && t.AliMallName.Contains(keyword) ||
                    t.AuthPID != null && t.AuthPID.Contains(keyword) ||
                    t.AuthAppId != null && t.AuthAppId.Contains(keyword))
                    .ToList();
            }

            count = data.Count;
            data = data.OrderBy(o => o.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.List = data;
            ViewBag.pager = pager;

            return View();
        }

        [CheckPermission(PermissionList.AliAppAuthEdit)]
        public async Task<ActionResult> AliAppAuthEdit(long? id)
        {
            if (!id.HasValue)
            {
                CommonBLL.GotoError(2);
                return View();
            }

            // 获取授权信息
            var res = await Mc.OPService.Client.APIClient.GetInstance.GetAppAuthAsync(new OPService.ContractModel.Ali.GetAppAuthRequest
            {
                ID = id.Value
            });
            var appAuthDto = res.Data;
            if (res.Code != OPService.Code.CodeEnum.Success || appAuthDto == null)
            {
                CommonBLL.GotoError(2);
                return View();
            }

            ViewBag.Model = appAuthDto;

            var appTypeModels = await GetAllAppTypeModels();
            ViewBag.AppTypeModels1 = appTypeModels.Where(t => t.IsSingle).ToList();
            ViewBag.AppTypeModels2 = appTypeModels.Where(t => !t.IsSingle).ToList();

            var moreMallAppTypes = appTypeModels.Where(t => t.IsSupportMoreMall).Select(t => t.AppType).ToList();
            // 当前是否为多商场模式
            var isCurMoreMallMode = appAuthDto.AppTypes.Intersect(moreMallAppTypes).Any();
            ViewBag.IsCurMoreMallMode = isCurMoreMallMode;

            // 控制各业务类型选项的可用状态：
            // 当前应用未选中任何业务时，则所有业务都是可用的；当前为多商场模式时，选中的多商场业务为可用状态，其他业务为不可用状态；当前为单商场模式时，多商场业务为不可用状态。
            var appTypeEnabledDict = new Dictionary<OPService.Enum.AliAppBizType, bool>();
            var allAppTypeEnabled = appAuthDto.AppTypes.Count == 0;
            foreach (var appTypeModel in appTypeModels)
            {
                var isEnabled = allAppTypeEnabled || appTypeModel.IsSupportMoreMall == isCurMoreMallMode;
                appTypeEnabledDict.Add(appTypeModel.AppType, isEnabled);
            }
            foreach(var appType in appAuthDto.AppTypes)
            {
                // 相拆业务，除了本业务类型，其他业务都不可用
                if (appTypeModels.FirstOrDefault(t=>t.AppType == appType)?.IsConflictOtherAppType == true)
                {
                    appTypeEnabledDict = appTypeEnabledDict.ToDictionary(k => k.Key, v => v.Key == appType);
                }
            }

            ViewBag.AppTypeEnabledDict = appTypeEnabledDict;
            var needAlipayPIDAppTypes = appTypeModels.Where(t => t.NeedAlipayPID).Select(t => t.AppType).ToList();
            ViewBag.NeedAlipayPIDAppTypes = string.Join(",", needAlipayPIDAppTypes.Select(t=>(int)t));
            ViewBag.InitNeedAlipayPID = needAlipayPIDAppTypes.ContainsAny(appAuthDto.AppTypes);

            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [CheckPermission(PermissionList.AliAppAuthEdit)]
        public async Task<JsonResult> DoEdit(OPService.ContractModel.Ali.AppAuthUpdateRequest req)
        {
            var flag = false;
            var err = "";
            try
            {
                if (req.AppTypes == null || !req.AppTypes.Any())
                {
                    return Json(new { success = flag, err = "业务类型至少要选一种，请选择" });
                }

                if (req.AlipayPublickKey != null && req.AlipayPublickKey.Length > 1000)
                {
                    return Json(new { success = flag, err = "参数有误，支付宝公钥过长，最大长度为1000字" });
                }

                req.UpdatorID = Identity.CMSUser.ID;
                req.Updator = Identity.CMSUser.Name;
                var res = await Mc.OPService.Client.APIClient.GetInstance.UpdateAppAuthAsync(req);
                if (res.Code == OPService.Code.CodeEnum.Success)
                {
                    flag = true;
                }
                else
                {
                    err = res.Message;
                }
                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AliAppAuthEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeStatus(long id, string authAppID, OPService.Enum.Status status)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var req = new OPService.ContractModel.Ali.AppAuthUpdateStatusRequest()
                    {
                        ID = id,
                        AuthAppID = authAppID,
                        Status = status,
                        UpdatorID = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Name,
                    };
                    var res = await Mc.OPService.Client.APIClient.GetInstance.UpdateAppAuthStatusAsync(req);

                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 获取支付宝业务类型
        /// </summary>
        /// <returns></returns>
        private async Task<List<OPService.ContractModel.Ali.AliAppTypeModel>> GetAllAppTypeModels()
        {
            var allAppTypes = new List<OPService.ContractModel.Ali.AliAppTypeModel>();
            var res = await Mc.OPService.Client.APIClient.GetInstance.GetAllAppTypesAsync(new OPService.ContractModel.RequestModel());
            if (res.Code == OPService.Code.CodeEnum.Success && res.Data != null)
            {
                allAppTypes = res.Data;
                // 移除废弃的服务订购
                allAppTypes.RemoveAll(t => t.AppType == OPService.Enum.AliAppBizType.ServiceOrder);
            }
            return allAppTypes;
        }
    }
}