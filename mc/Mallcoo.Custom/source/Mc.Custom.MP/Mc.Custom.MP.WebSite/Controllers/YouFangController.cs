using Mc.Custom.Entity.YouFang;
using Mc.Custom.Enum.Common;
using Mc.Custom.Enum.YouFang;
using Mc.Custom.MP.Business.YouFang;
using Mc.Custom.MP.WebSite.Common;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class YouFangController : BaseController<YouFangService>
    {
        // GET: YouFang
        [CheckPermission(PermissionList.YouFangModifyBonus)]
        public ActionResult ModifyBonus(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [AsyncTimeout(1000 * 60 * 10)]
        [CheckPermission(PermissionList.YouFangModifyBonus)]
        public async Task<JsonResult> upload(long mallid)
        {
            var fileData = Request.Files[0];
            if (fileData != null)
            {
                try
                {
                    if (!fileData.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && !fileData.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new Exception("只能上传excel文件");
                    }
                    DataTable tab = ExcelUtil.ExcelToDataTable(fileData.InputStream, null, true, fileData.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? ExcelType.xlsx : ExcelType.xls);
                    var tuple = await baseBusiness.ModifyBonus(mallid, tab, Identity.CMSUser.RealName);
                    return Json(new { Success = tuple.Item1 == 1, Message = tuple.Item2 });
                }
                catch (Exception ex)
                {
                    return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new { Success = false, Message = "请选择要上传的文件！" }, JsonRequestBehavior.AllowGet);
            }

        }

        [CheckPermission(PermissionList.YouFangModifyBonus)]
        public async Task<ActionResult> downloadTemplate()
        {
            return (FileResult)await getCache("youfang.ModifyBonus", new Func<Task<object>>(async () =>
            {
                using (var stream = ExportUtil.CreateTemplate(
                    new List<sheetDetail>() {
                         new sheetDetail() {
                             Fields=new List<string>() { "手机号", "积分" },
                             defaultval=new List<excelCell>() {
                                 new excelCell() { Y = 0, X = 1, cellVal = "输入手机号" },
                                 new excelCell() { Y = 1, X = 1, cellVal = "输入积分值，正值增加，负值减少，例如：10，-20" }
                             },
                             sheetName="Sheet1"
                             }
                        }))
                {
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "批量修改会员积分模板.xlsx");
                }
            }));
        }

        [CheckPermission(PermissionList.YouFangModifyBonus)]
        public ActionResult ModifyBonusList(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [CheckPermission(PermissionList.YouFangModifyBonus)]
        [HttpPost]
        public async Task<ActionResult> ModifyBonusListView(long mallID, string mobile, string creator, DateTime? startTime, DateTime? endTime, bool? isSuc, string jsFunc, int pageIndex, int pageSize)
        {
            var data = await baseBusiness.GetTupleModifyBonusLogAsync(mallID, mobile, creator, startTime, endTime, isSuc, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        #region 消费积分规则
        [CheckPermission(permission: PermissionList.HJConsumeBonusConfigure)]
        public ActionResult ConsumeBonusConfigure(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> ConsumeBonusConfigureView(long mallid, ConfigureTypeEnum? configureType, long? cardConfigure, long? commercial, long? shop, string ruleName, string identifier, Status? status, string jsFunc, int pageIndex, int pageSize)
        {
            var data = await baseBusiness.GetYFConsumeBonusConfigures(mallid, configureType, cardConfigure, commercial, shop, ruleName, identifier, status, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteConsumeBonusConfigure(long Id)
        {
            try
            {
                await baseBusiness.UpdateStatusConsumeBonusConfigure(Id, Status.Delete, Identity.CMSUser.Name, Identity.CMSUser.ID);
                return Json(new { m = 1 });
            }
            catch (Exception ex)
            {
                return Json(new { m = 0, e = ex.Message });
            }

        }

        [HttpPost]
        public async Task<JsonResult> FreezedConsumeBonusConfigure(long Id)
        {
            try
            {
                await baseBusiness.UpdateStatusConsumeBonusConfigure(Id, Status.Freezed, Identity.CMSUser.Name, Identity.CMSUser.ID);
                return Json(new { m = 1 });
            }
            catch (Exception ex)
            {
                return Json(new { m = 0, e = ex.Message });
            }
        }


        [HttpPost]
        public async Task<JsonResult> NormalConsumeBonusConfigure(long Id)
        {
            try
            {
                await baseBusiness.UpdateStatusConsumeBonusConfigure(Id, Status.Normal, Identity.CMSUser.Name, Identity.CMSUser.ID);
                return Json(new { m = 1 });
            }
            catch (Exception ex)
            {
                return Json(new { m = 0, e = ex.Message });
            }
        }

        /// <summary>
        /// 添加消费积分规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(permission: PermissionList.HJConsumeBonusConfigureInsert)]
        public ActionResult ConsumeBonusConfigureInsert(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 编辑消费积分规则
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [CheckPermission(permission: PermissionList.HJConsumeBonusConfigureInsert)]
        public async Task<ActionResult> ConsumeBonusConfigureEdit(long Id)
        {
            var configure = await baseBusiness.GetConsumeBonusConfigure(Id);
            return View(configure);
        }

        /// <summary>
        /// 消费积分规则
        /// </summary>
        /// <param name="configure"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ConsumeBonusConfigureEdit(YFConsumeBonusConfigure configure)
        {
            try
            {
                configure.Updator = Identity.CMSUser.Name;
                configure.UpdatorID = Identity.CMSUser.ID;
                if (configure.ID == 0)
                {
                    configure.Creator = Identity.CMSUser.Name;
                    configure.CreatorID = Identity.CMSUser.ID;
                    await baseBusiness.CreateConsumeBonusConfigure(configure);
                }
                else
                {
                    var bonusConfigure = await baseBusiness.GetConsumeBonusConfigure(configure.ID);
                    if (bonusConfigure == null)
                    {
                        return Json(new { m = 0, e = "该数据不存在!" });
                    }
                    bonusConfigure.RuleName = configure.RuleName;
                    bonusConfigure.EnableTime = configure.EnableTime;
                    bonusConfigure.ConsumeUnit = configure.ConsumeUnit;
                    bonusConfigure.BonusUnit = configure.BonusUnit;
                    bonusConfigure.CardConfigures = configure.CardConfigures;
                    bonusConfigure.Commercials = configure.Commercials;
                    bonusConfigure.Shops = configure.Shops;
                    await baseBusiness.UpdateConsumeBonusConfigure(bonusConfigure);
                }
                return Json(new { m = 1, e = "保存成功!" });
            }
            catch (Exception ex)
            {
                return Json(new { m = 1, e = ex.Message });
            }

        }

        /// <summary>
        /// 查询消费积分规则 卡集
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="configureType"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetMemberCardConfig(long mallID, ConfigureTypeEnum? configureType, string Id)
        {
            List<Mc.ClientUser.Service.ContractModel.MemberCardConfigModel> memberCardConfigs = new List<ClientUser.Service.ContractModel.MemberCardConfigModel>();
            var memberCardConfig = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });

            var cardConfigures = await baseBusiness.GetMemberCardConfigures(mallID, configureType, Id.ToLong());
            memberCardConfig.Data.ForEach(s =>
            {
                if (!cardConfigures.Any(x => x.ID == s.ID))
                {
                    memberCardConfigs.Add(s);
                }
            });
            if (memberCardConfigs == null || !memberCardConfigs.Any())
            {
                return Json(new { m = 0, d = memberCardConfigs });
            }
            return Json(new { m = 1, d = memberCardConfigs });
        }

        [HttpPost]
        public async Task<JsonResult> GetCommercials(long mallID)
        {
            List<CommercialConfigure> commercials = new List<CommercialConfigure>();
            int pageIndex = 1, pageSize = 20; var getMore = true;
            do
            {
                var getMallCateList = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request()
                {
                    MallID = mallID,
                    PageIndex = pageIndex++,
                    PageSize = pageSize,
                    ParentID = 0
                });
                if (getMallCateList.Code == 1)
                {
                    if (getMallCateList.Data == null || !getMallCateList.Data.Any())
                    {
                        getMore = false;
                    }
                    else
                    {
                        commercials.AddRange(getMallCateList.Data.Select(s => new CommercialConfigure()
                        {
                            ID = s.ID,
                            Title = s.Name
                        }));
                        if (getMallCateList.Data.Count < pageSize)
                        {
                            getMore = false;
                        }
                    }
                }
                else
                {
                    getMore = false;
                }
            } while (getMore);
            return Json(new { m = 1, d = commercials });
        }

        [HttpPost]
        public async Task<JsonResult> GetSelectCommercials(long mallID)
        {
            var commercials = await baseBusiness.GetCommercials(mallID);
            return Json(new { m = 1, d = commercials.Select(s => s.ID) });
        }

        public ActionResult SelectShopView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        public ActionResult SelectCommercialView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetShops(long mallID)
        {
            var shops = await baseBusiness.GetShops(mallID);
            return Json(new { m = 1, d = shops.Select(s => s.ShopID) });
        }

        #endregion

        #region 消费积分活动规则
        [CheckPermission(permission: PermissionList.HJConsumeBonusActivityConfigure)]
        public ActionResult ConsumeBonusActivityConfigure(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> ConsumeBonusActivityConfigureView(long mallid, ConfigureTypeEnum? configureType, long? cardConfigure, long? commercial, long? shop, string ruleName, string identifier, Status? status, string jsFunc, int pageIndex, int pageSize)
        {
            var data = await baseBusiness.GetYFConsumeBonusActivityConfigures(mallid, configureType, cardConfigure, commercial, shop, ruleName, identifier, status, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteConsumeBonusActivityConfigure(long Id)
        {
            await baseBusiness.UpdateStatusConsumeBonusActivityConfigure(Id, Status.Delete);
            return Json(new { m = 1 });
        }

        [HttpPost]
        public async Task<JsonResult> FreezedConsumeBonusActivityConfigure(long Id)
        {
            await baseBusiness.UpdateStatusConsumeBonusActivityConfigure(Id, Status.Freezed);
            return Json(new { m = 1 });
        }

        [HttpPost]
        public async Task<JsonResult> NormalConsumeBonusActivityConfigure(long Id)
        {
            await baseBusiness.UpdateStatusConsumeBonusActivityConfigure(Id, Status.Normal);
            return Json(new { m = 1 });
        }

        [HttpPost]
        public async Task<JsonResult> GetMemberCardConfigActivity(long mallID, ConfigureTypeEnum? configureType, string Id)
        {
            List<Mc.ClientUser.Service.ContractModel.MemberCardConfigModel> memberCardConfigs = new List<ClientUser.Service.ContractModel.MemberCardConfigModel>();
            var memberCardConfig = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });
            var cardConfigures = await baseBusiness.GetMemberCardConfiguresActivity(mallID, configureType, Id.ToLong());
            memberCardConfig.Data.ForEach(s =>
            {
                if (!cardConfigures.Any(x => x.ID == s.ID))
                {
                    memberCardConfigs.Add(s);
                }
            });
            if (memberCardConfigs == null || !memberCardConfigs.Any())
            {
                return Json(new { m = 0, d = memberCardConfigs });
            }
            return Json(new { m = 1, d = memberCardConfigs });
        }

        [HttpPost]
        public async Task<JsonResult> ConsumeBonusActivityConfigureEdit(YFConsumeBonusActivityConfigure configure)
        {
            try
            {
                configure.Updator = Identity.CMSUser.Name;
                configure.UpdatorID = Identity.CMSUser.ID;
                if (configure.ID == 0)
                {
                    configure.Creator = Identity.CMSUser.Name;
                    configure.CreatorID = Identity.CMSUser.ID;
                    await baseBusiness.CreateConsumeBonusActivityConfigure(configure);
                }
                else
                {
                    var bonusConfigure = await baseBusiness.GetConsumeBonusActivityConfigure(configure.ID);
                    if (bonusConfigure == null)
                    {
                        return Json(new { m = 0, e = "该数据不存在!" });
                    }
                    bonusConfigure.RuleName = configure.RuleName;
                    bonusConfigure.StartTime = configure.StartTime;
                    bonusConfigure.EndTime = configure.EndTime;
                    bonusConfigure.ActivityModel = configure.ActivityModel;
                    bonusConfigure.ActivityTime = configure.ActivityTime;
                    bonusConfigure.Mulity = configure.Mulity;
                    bonusConfigure.CardConfigures = configure.CardConfigures;
                    bonusConfigure.Commercials = configure.Commercials;
                    bonusConfigure.Shops = configure.Shops;
                    bonusConfigure.ISBirthDay = configure.ISBirthDay;
                    bonusConfigure.BirthDayType = configure.BirthDayType;
                    await baseBusiness.UpdateConsumeBonusActivityConfigure(bonusConfigure);
                }
                return Json(new { m = 1, e = "保存成功!" });
            }
            catch (Exception ex)
            {
                return Json(new { m = 1, e = ex.Message });
            }

        }

        [CheckPermission(permission: PermissionList.HJConsumeBonusActivityConfigureInsert)]
        public async Task<ActionResult> ConsumeBonusActivityConfigureEdit(long Id)
        {
            var configure = await baseBusiness.GetConsumeBonusActivityConfigure(Id);
            return View(configure);
        }

        [CheckPermission(permission: PermissionList.HJConsumeBonusActivityConfigureInsert)]
        public ActionResult ConsumeBonusActivityConfigureInsert(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        public ActionResult SelectShopActivityView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        public ActionResult SelectCommercialActivityView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetActivityShops(long mallID)
        {
            var shops = await baseBusiness.GetActivityShops(mallID);
            return Json(new { m = 1, d = shops.Select(s => s.ShopID) });
        }

        [HttpPost]
        public async Task<JsonResult> GetSelectCommercialsActivity(long mallID)
        {
            var commercials = await baseBusiness.GetCommercialsActivity(mallID);
            return Json(new { m = 1, d = commercials.Select(s => s.ID) });
        }
        #endregion

        public async Task<JsonResult> GetMemberCardConfigAll(long mallID)
        {
            var memberCardConfig = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });
            return Json(new { m = memberCardConfig.Code, d = memberCardConfig.Data });
        }



    }
}