using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 商场支付渠道相关配置
    /// 目前只有修改商场对于特定渠道的修改逻辑
    /// </summary>
    public class MallPayChannelController : BaseController
    {
        static readonly PayChannelService Service = new PayChannelService();
        static readonly SPMallService MallService = new SPMallService();
        static readonly AppAccountService AppService = AppAccountService.Instance;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.MallChannelEdit)]
        public ActionResult Index()
        {
            ViewBag.MallList = MallService.GetAll();
            return View();
        }
        [CheckPermission(PayCenterPermissionList.MallChannelEdit)]
        public async Task<ActionResult> ListView(string jsFunc, long mallId = 0, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await Service.GetMallChannels(mallId, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
      

        [CheckPermission(PayCenterPermissionList.MallChannelEdit)]
        public async Task<ActionResult> AddMallChannel(string id = "")
        {
            MallChannelConfig config = null;
            var action = "添加";
            if (!string.IsNullOrEmpty(id))
            {
                config = await Service.GetMallChannelConfig(id);
                action = "编辑";
            }
            else
            {
                config = new MallChannelConfig();
                var mallList = MallService.GetAll();
                ViewBag.MallList = mallList;
                var mid = mallList.FirstOrDefault()?.ID ?? 0;
                ViewBag.Channels = await Service.GetReNameableChannels(mid);
            }
            ViewBag.Title = action + "商场支付方式配置";
            return View(config);
        }
        [CheckPermission(PayCenterPermissionList.MallChannelEdit)]
        [HttpPost]
        public async Task<JsonResult> AddMallChannel(MallChannelConfig config, string isShowDescription)
        {
            try
            {
                config.ShowDescription = isShowDescription == "on";
                config.UpdateTime = DateTime.Now;
                config.UpdatorId = Identity.CMSUser.ID;
                config.Updator = Identity.CMSUser.NickName;
                await Service.UpdateMallChannelConfig(config);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Message = ex.Message });
            }
        }
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.MallChannelEdit)]
        public async Task<JsonResult> ReNameChannels(long mallId)
        {
            var list = await Service.GetReNameableChannels(mallId);
            return Json(new { Code = 1, Data = list, Message = "ok" });
        }

        [HttpPost]
        [CheckPermission(PayCenterPermissionList.MallChannelEdit)]
        public async Task<JsonResult> DeleteMallChannel(string id)
        {
            try
            {
                await Service.DeleteMallChannel(id);
                return Json(new { Code = 1, Message = "删除成功" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, ex.Message });
            }
        }
    }
}