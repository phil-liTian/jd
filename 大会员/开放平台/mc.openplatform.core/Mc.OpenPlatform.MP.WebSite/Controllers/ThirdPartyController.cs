using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.MP.ContractModel.DTO.ThirdParty;
using Mc.OpenPlatform.MP.Service;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.Service.Shared;
using Mc.OpenPlatform.MP.Service.ThirdParty;
using Mc.OpenPlatform.MP.WebSite.Core;
using Mc.OpenPlatform.MP.WebSite.Filters;
using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.MP.WebSite.Controllers
{
    /// <summary>
    /// 第三方数据维护相关页面
    /// </summary>
    public class ThirdPartyController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 第三方商户编号服务
        /// </summary>
        private ThirdPartyShopCodeService tscService = new ThirdPartyShopCodeService();

        /// <summary>
        /// 任务服务
        /// </summary>
        private ExportTaskService etService = new ExportTaskService();

        /// <summary>
        /// 应用服务
        /// </summary>
        private AppService appService = new AppService();

        /// <summary>
        /// 标准版公共查询服务
        /// </summary>
        private SPService spService = new SPService();
        /// <summary>
        /// 开发者服务
        /// </summary>
        private DeveloperService deveService = new DeveloperService();

        /// <summary>
        /// 第三方系统类型服务
        /// </summary>
        private ThirdPartySysTypeService tpsysService = new ThirdPartySysTypeService();

        //下载中心地址
        private string Url = WebConfig.Site_MP;

        #endregion

        /// <summary>
        /// 第三方商户编号管理页面
        /// </summary>
        /// <returns></returns>
        [CheckPermissionThirdPartyAttribute(PermissionList.sp_ThirdPartyShopCodeList)]
        public async Task<ActionResult> ShopCodeManage()
        {
            var param = new GetThirdPartyShopCodeListParam();
            param.PageIndex = 1;
            param.PageSize = 10;
            param.MallID = MallID;

            var result = await tscService.GetPageList_MP(param);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Index.PageSelect({0})");
            ViewBag.isEdit = CheckLoginUtil.IsHasShopPermission(PermissionList.sp_ThirdPartyShopCodeEdit) ? "1" : "2";
            ViewBag.isBatchEdit = CheckLoginUtil.IsHasShopPermission(PermissionList.sp_ThirdPartyShopCodeBatchEdit) ? "1" : "2";

            ViewBag.PageData = JsonConvert.SerializeObject(result);
            ViewBag.ShopListAll = await spService.GetShopAll(MallID, false);//所有商户

            return View();
        }

        #region 第三方商户类型

        /// <summary>
        /// 编辑或者新增第三方商户类型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Edit(string id)
        {
            if(!string.IsNullOrEmpty(id))
            {
                ViewBag.SysTypeEn = await tpsysService.GetByID(id: id);
            }
            return View();
        }

        /// <summary>
        /// 编辑数据
        /// </summary>
        /// <param name="strForm"></param>
        /// <returns></returns>
        public async Task<JsonResult> PostEdit(string strForm)
        {
            ThirdPartySysType entity = JsonConvert.DeserializeObject<ThirdPartySysType>(strForm);
            bool isExists = await tpsysService.IsExists(id: entity.ID);
            if(isExists)
            {
                await tpsysService.Modify_Async(id: entity.ID, name: entity.Name);
            }
            else
            {
                await tpsysService.Insert_Async(id: entity.ID, name: entity.Name);
            }
            return Json(new { });
        }

        #endregion  

        /// <summary>
        /// 导入第三方商户编号页面
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ImportShopCode()
        {
            return View();
        }

        /// <summary>
        /// 第三方商户编号导出
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<JsonResult> thirdPartyShopCodeExport(GetThirdPartyShopCodeListParam param)
        {
            if (param != null && param.McShopID > 0 && param.ShopID <= 0)
            {
                param.ShopID = param.McShopID;
            }
            if (currentUser != null && currentUser.ID > 0 && param.MallID > 0)
            {
                var minute = WebConfig.Export_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var conditions = new BsonDocument();

                    #region 拼接条件

                    conditions.Add(nameof(GetThirdPartyShopCodeListParam.MallID), param.MallID);
                    conditions.Add(nameof(GetThirdPartyShopCodeListParam.IsDel), false);

                    if (!string.IsNullOrWhiteSpace(param.IsInline))
                    {
                        if (param.IsInline == "1")
                        {
                            conditions.Add(nameof(GetThirdPartyShopCodeListParam.IsInline), true);
                        }
                        if (param.IsInline == "2")
                        {
                            conditions.Add(nameof(GetThirdPartyShopCodeListParam.IsInline), false);
                        }
                    }

                    if (param.ShopID > 0)
                    {
                        conditions.Add(nameof(GetThirdPartyShopCodeListParam.ShopID), param.ShopID);
                    }

                    if (param.DevID > 0)
                    {
                        conditions.Add(nameof(GetThirdPartyShopCodeListParam.DevID), param.DevID);
                    }

                    if (!string.IsNullOrEmpty(param.ThirdPartyCode))
                    {
                        conditions.Add(nameof(GetThirdPartyShopCodeListParam.ThirdPartyCode), param.ThirdPartyCode);
                    }

                    if (!string.IsNullOrEmpty(param.TPSTID))
                    {
                        conditions.Add(nameof(GetThirdPartyShopCodeListParam.TPSTID), param.TPSTID);
                    }

                    #endregion

                    #region 查询条件是否在限定时间内再次查询
                    //bool flag = await etService.GetByTimeSlot(currentUser.ID, conditions.ToJson(), _minute, ExportExcelType.ThirdPartyShopCodeList);
                    //if (flag)
                    //{
                    //    return Json(new { success = true, mess = _minute + "分钟内已下载过", url = Url });
                    //}
                    //else
                    //{
                    //    ExportExcel entity = new ExportExcel();
                    //    entity.UID = currentUser.ID;
                    //    entity.MallID = MallID;
                    //    entity.ExportExcelType = ExportExcelType.ThirdPartyShopCodeList;
                    //    entity.FilterExp = conditions.ToJson();
                    //    entity.ExportExcelStatus = ExportExcelStatus.Queue;
                    //    entity.ExportInTime = DateTime.Now;
                    //    //插入数据
                    //    await etService.TaskInsert(entity);

                    //    return Json(new { success = true, mess = "请等待一段时间后去下载页面下载", url = Url });
                    //}

                    ExportExcel entity = new ExportExcel();
                    entity.UID = currentUser.ID;
                    entity.MallID = param.MallID;
                    entity.ExportExcelType = ExportExcelType.ThirdPartyShopCodeList;
                    entity.FilterExp = conditions.ToJson();
                    entity.ExportExcelStatus = ExportExcelStatus.Queue;
                    entity.ExportInTime = DateTime.Now;

                    //插入数据
                    await etService.TaskInsert(entity);

                    return Json(new { success = true, mess = "请等待一段时间后去下载页面下载", url = Url });

                    #endregion
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员", url = Url });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误", url = Url });
            }
        }

        #region 判断是否Int类型

        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        #endregion
    }
}