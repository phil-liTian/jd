using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 渠道管理Controller
    /// </summary>
    public class ChannelController : BaseController
    {
        #region 初始化

        #endregion

        #region 券核销渠道相关
        /// <summary>
        /// 券投放渠道
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelList)]
        public ActionResult UseChannelList()
        {
            return View();
        }

        /// <summary>
        /// 核销渠道页面分页查询
        /// </summary>      
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelList)]
        public async Task<ActionResult> UseChannelListView(UseChannel uc, long mallId, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.mallID = mallId;
            var data = await UseChannelService.GetInstance.GetPage(uc, pageSize, pageIndex);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, data.Item1, "UC.getList({0})");
            ViewBag.List = data.Item2;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 投放渠道管理
        /// </summary>
        /// <param name="ucid">投放渠道ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelEdit)]
        public async Task<ActionResult> UseChannelEdit(long ucid)
        {
            ViewBag.Title = "新增";

            if (ucid > 0)
            {
                ViewBag.ucModel = await UseChannelService.GetInstance.GetByID(ucid);
                ViewBag.Title = "编辑";
            }
            return View();
        }

        #region 投放渠道编辑
        /// <summary>
        /// 投放渠道编辑
        /// </summary>
        /// <param name="picformInfo">页面数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_PutInChannelEdit)]
        [HttpPost]
        public async Task<JsonResult> PostUseChannelEdit(string ucformInfo)
        {
            UseChannel ucModel = JsonConvert.DeserializeObject<UseChannel>(ucformInfo);
            await UseChannelService.GetInstance.AddOrUpdate(ucModel);
            return Json(new Result() { Code = Code.Success, Message = Code.Success.Description() });
        }
        #endregion

        #endregion
    }
}