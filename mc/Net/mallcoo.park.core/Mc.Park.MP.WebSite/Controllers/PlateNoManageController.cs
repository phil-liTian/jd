using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class PlateNoManageController : BaseController
    {

        private static BindCarInfoRepo bindCarInfoRepo = RepositoryContainer.Resolve<BindCarInfoRepo>();
        private static BindCarSettingRepo bindCarSettingRepo = RepositoryContainer.Resolve<BindCarSettingRepo>();

        /// <summary>
        /// 停车场缴费订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckVersion("PlateNoManage", "PlateNoView")]
        public ActionResult EmptyList()
        {
            return View();
        }

        [CheckPermission(ParkPermission.PlateNoManage)]
        public async Task<ActionResult> PlateNoView()
        {
            return View();
        }

        [CheckPermission(ParkPermission.PlateNoManage)]
        public async Task<ActionResult> PlateNoListView(string plateNo, string mobile, string cardNo, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var count = await bindCarInfoRepo.GetCount(Identity.MallID, plateNo, mobile, cardNo);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.pager = pager;
            ViewBag.plateNoList = await bindCarInfoRepo.GetBindCarInfo(Identity.MallID, plateNo, mobile, cardNo, pageIndex, pageSize);
            return View();
        }

        /// <summary>
        /// 车牌绑定配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.PlateNoManage)]
        public async Task<ActionResult> PlateNoConfig(long mallID)
        {
            var BindCarSettingModel = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
            if (BindCarSettingModel == null)
            {
                //绑车默认为每月添加无限制，车辆绑定数量为2
                ViewBag.BindCarSetting = new Entity.BindCarSetting()
                {
                    MallID = mallID,
                    BindCarNumber = 2,
                    NumberLimited = 0,
                };
            }
            else
            {
                ViewBag.BindCarSetting = BindCarSettingModel;
            }
            return View();
        }

        /// <summary>
        /// 解绑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.PlateNoManage)]
        [HttpPost]
        public async Task<ActionResult> UnBindPlateNo(long mallID, string plateNo)
        {
            var flag = false;

            try
            {
                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.IsDel == false, x => x.Set(m => m.IsDel, true));
                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        [CheckPermission(ParkPermission.PlateNoManage)]
        [HttpPost]
        public async Task<ActionResult> PlateNoConfigEdit(long mallID, int bindCarNumber = 1, int numberLimited = 1)
        {
            var flag = false;

            try
            {
                if (CheckLoginUtil.IsHasPermission(Mc.Park.Enum.ParkPermission.PlateNoManage.ToString()))
                {
                    if (!await bindCarSettingRepo.ExistsAsync(x => x.MallID == mallID))
                    {
                        await bindCarSettingRepo.InsertAsync(new Entity.BindCarSetting()
                        {
                            MallID = mallID,
                            BindCarNumber = bindCarNumber,
                            NumberLimited = numberLimited,
                            CreateTime = DateTime.Now,
                            CreatorID = Identity.CMSUser.ID,
                            Creator = Identity.CMSUser.Name
                        });
                    }
                    else
                    {
                        await bindCarSettingRepo.FindOneAndUpdateAsync(x => x.MallID == mallID, x => x.Set(m => m.BindCarNumber, bindCarNumber).Set(m=>m.NumberLimited, numberLimited), writeConcern: WriteConcern.Acknowledged);
                    }
                    flag = true;
                }
                else
                {
                    return Json(new { success = flag, err = "权限不足！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
    }
}