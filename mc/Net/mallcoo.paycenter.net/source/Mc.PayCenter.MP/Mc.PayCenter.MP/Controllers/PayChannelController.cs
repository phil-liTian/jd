using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 支付渠道相关配置
    /// 此处功能影响面大，修改的时候需要加倍注意
    /// </summary>
    public class PayChannelController : BaseController
    {
        static readonly PayChannelService Service = new PayChannelService();
        static readonly SPMallService MallService = new SPMallService();
        static readonly AppAccountService AppService = AppAccountService.Instance;

        /// <summary>
        /// 支付渠道配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 渠道请求地址配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public ActionResult UrlRoute()
        {
            return View();
        }

        /// <summary>
        /// 渠道支付参数修改
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public ActionResult Params()
        {
            return View();
        }

        /// <summary>
        /// 添加平台
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<ActionResult> AddPlatform(int id = 0)
        {
            AppPlatform platform = null;
            var action = "添加";
            if (id > 0)
            {
                platform = await Service.GetPlatForm(id);
                action = "编辑";
            }
            platform = platform ?? new AppPlatform();
            ViewBag.Title = action + "应用平台";
            return View(platform);
        }
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<JsonResult> AddPlatform(AppPlatform platform)
        {
            try
            {
                platform.UpdateTime = DateTime.Now;
                platform.UpdatorId = Identity.CMSUser.ID;
                platform.Updator = Identity.CMSUser.NickName;
                await Service.UpdatePlatform(platform);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Message = ex.Message });
            }
        }
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<ActionResult> AddChannelGroup(int id = 0)
        {
            PayChannelGroup platform = null;
            var action = "添加";
            if (id > 0)
            {
                platform = await Service.GetGroup(id);
                action = "编辑";
            }
            platform = platform ?? new PayChannelGroup();
            ViewBag.Title = action + "支付渠道组";
            ViewBag.Platforms = await Service.GetAllPlatforms();
            ViewBag.MallList = MallService.GetAll();
            ViewBag.AppList = await AppService.GetAll();
            return View(platform);
        }
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<JsonResult> AddChannelGroup(PayChannelGroup group)
        {
            try
            {
                group.UpdateTime = DateTime.Now;
                group.UpdatorId = Identity.CMSUser.ID;
                group.Updator = Identity.CMSUser.NickName;
                await Service.UpdateGroup(group);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Message = ex.Message });
            }
        }
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<ActionResult> AddChannelInfo(int id = 0)
        {
            PayChannelInfo info = null;
            var action = "添加";
            if (id != 0)
            {
                info = await Service.GetChannelInfo(id);
                action = "编辑";
            }
            info = info ?? new PayChannelInfo();
            ViewBag.Title = action + "支付渠道";
            ViewBag.Platforms = await Service.GetAllPlatforms();
            ViewBag.PayGroups = await Service.GetAllGroup();
            return View(info);
        }

        /// <summary>
        /// 保存支付渠道信息
        /// </summary>
        /// <param name="info"></param>
        /// <param name="nameAble"></param>
        /// <param name="iconAble"></param>
        /// <param name="supportCombine"></param>
        /// <param name="supportSubsidy"></param>
        /// <param name="supportSharing"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<JsonResult> AddChannelInfo(PayChannelInfo info, string nameAble, string iconAble, string supportCombine, string supportSubsidy, string supportSharing
                                                     ,string supportFundOversea)
        {
            try
            {
                info.ReNameabled = nameAble == "on";
                info.ReIconabled = iconAble == "on";
                info.SupportCombine = supportCombine == "on";
                info.SupportSubsidy = supportSubsidy == "on";
                info.SupportSharing = supportSharing == "on";
                info.SupportFundOversea = supportFundOversea == "on";
                info.UpdateTime = DateTime.Now;
                info.UpdatorId = Identity.CMSUser.ID;
                info.Updator = Identity.CMSUser.NickName;
                info.AllowPlatforms = info.AllowPlatforms ?? new int[0];
                await Service.UpdateChannelInfo(info);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Message = ex.Message });
            }
        }

    }
}