using Mallcoo.PMS.Client;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MVip.Contract.Model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using RabbitMQ.Client.Framing.Impl;
using System.Data;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class ConsumeController : BaseController
    {
        private ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private ReturnBonusRuleRepo returnBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusRuleRepo>();
            }
        }
        private static Mc.ClientUser.ESRepository.ConsBonusHistoryRepo_ES consBonusHistoryRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.ConsBonusHistoryRepo_ES>();
            }
        }
        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }
        private static ConsumePromotionRepo consumePromotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePromotionRepo>();
            }
        }
        private RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private RVBaseQuickReplyRepo rvBaseQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVBaseQuickReplyRepo>();
            }
        }
        private RVMallQuickReplyRepo rvMallQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallQuickReplyRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static RVShopRuleConfigRepo rvShopRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVShopRuleConfigRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MpExportBusTaskRepo mpExportBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MpExportBusTaskRepo>();
            }
        }
        private static BrowseLogRepo browseLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BrowseLogRepo>();
            }
        }

        private static AdvanceConfigRepo advanceConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdvanceConfigRepo>();
            }
        }


        AIReceiptVerifyBusiness _AIReceiptVerifyBusiness = RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();

        /// <summary>
        /// 消费积分
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsBonusHistory)]
        public async Task<ActionResult> UserConsumeAdd(long? mallID)
        {
            ViewBag.userid = Identity.CMSUser.Name;
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;
            ViewBag.mallID = mallID;
            ViewBag.mccList = await memberCardConfigRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Status.Normal);
            return View();
        }



        /// <summary>
        /// 消费-会员消费积分(检查)-积分补登
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsBonusHistoryEdit)]
        public async Task<ActionResult> CheckUserConsumeAdd(long mallcardid, string postData)
        {
            bool flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<ConsBonusHistory>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                    var card = await userAgent.GetMallCard(mallID: model.MallID, ID: mallcardid);

                    if (card == null)
                    {
                        return Json(new { success = false, err = "该会员卡不存在" });
                    }

                    #region 重复积分判断

                    //交易流水号不为空
                    if (!string.IsNullOrWhiteSpace(model.TradeSerialNo))
                    {
                        long count = await consBonusHistoryRepo.GetCountByMallId(model.MallID, model.ShopID, model.TradeSerialNo);
                        if (count > 0)
                        {
                            return Json(new { success = false, err = "该小票已积过分，不能重复积分" });
                        }
                    }
                    else
                    {
                        long count = await consBonusHistoryRepo.GetCountByMallId(model.MallID, model.ShopID, amount: model.Amount, tradeTime: model.TradeTime);
                        if (count > 0)
                        {
                            return Json(new { success = false, err = "该小票已积过分，不能重复积分" });
                        }
                    }
                    #endregion

                    model.UserID = card.UID;
                    model.UserName = card.UserName;
                    model.CardNo = card.CardNo;
                    model.Mobile = card.Mobile;
                    model.BonusAction = BonusAction.Cost;


                    //交易编号
                    //var tradeid = await autoIncrementedRepo.GetIncValue(model.MallID, "ConsBonusHistory", "TradeID", 1, 1);
                    //model.TradeID = tradeid.ToString();
                    //业态
                    var mall = await mallRepo.GetAsync(x => x.ID == model.MallID);
                    var shop = await shopRepo.GetAsync(x => x.ID == model.ShopID);
                    if (mall != null && shop != null && shop.CommercialTypeID > 0)
                    {
                        model.CommercialTypeID = shop.CommercialTypeID;
                        model.CommercialTypeName = shop.CommercialTypeName;
                    }
                    //积分
                    //Mc.ClientUser.Service.ContractModel.BonusPostRequest request = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
                    //{
                    //    Cost = model.Amount,
                    //    BonusAction = model.BonusAction,    
                    //    Reason = model.Desc,
                    //    UserID = model.UserID,
                    //    MallID = model.MallID,
                    //    ShopID = model.ShopID ?? model.ShopID.Value,
                    //    BonusTime = model.TradeTime ?? model.TradeTime.Value,
                    //    RefID = model.TradeID,
                    //    CreatorID = Identity.CMSUser.ID,
                    //    Creator = Identity.CMSUser.Name
                    //};
                    //var response = await ClientUser.Client.APIClient.GetInstance.ModifyVipBonusAsync(request);

                    Mc.ClientUser.Service.ContractModel.GetConsumeBonusRequest request = new Service.ContractModel.GetConsumeBonusRequest()
                    {
                        Amount = model.Amount,
                        MallID = model.MallID,
                        ShopID = model.ShopID ?? model.ShopID.Value,
                        TradeSerialNo = model.TradeSerialNo,
                        Desc = model.Desc,
                        TradeTime = model.TradeTime.Value,
                        UserID = model.UserID,
                        DeviceID = model.DeviceID,
                        ConsBonusOrigin = ConsBonusOrigin.CRMRecord,
                        OpreateUserID = Identity.CMSUser.ID,
                        OpreateUserName = Identity.CMSUser.Name

                    };
                    var response = await ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonusAsync(request);

                    if (response.Code == 1)
                    {
                        //成功
                        flag = true;
                    }
                    else
                    {
                        return Json(new { success = false, err = "积分操作失败，" + response.Message });
                    }
                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 消费-会员积分历史
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ConsBonusHistory)]
        public async Task<ActionResult> UserHistoryListView(int consBonusOrigin, long? mallId, string cardNo, string mobile, DateTime? applytimestart, DateTime? applytimeend, string tradeSerialNo, string shopName, Enum.PayType? payType, int? bonusVerifyStatus, double? amountStart, double? amountEnd, int? cardtypeid,DateTime? createTimeStart,DateTime? createTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            
            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            DateTime? createStartTime = null;
            DateTime? createEndTime = null;
            if (cmsUser != null
                                && cmsUser.ID > 0
                                && cmsUser.DataPermission != null
                                && cmsUser.DataPermission.DataControlList?.Count > 0
                                && cmsUser.DataPermission.DataControlList.Contains(101)
                                && cmsUser.DataPermission.IsDataControl
                                && cmsUser.DataPermission.IsControlQuery
                                && cmsUser.DataPermission.DataControlByMonth.HasValue)
            {
                DateTime curTime = DateTime.Now;
                createStartTime = curTime.Date.AddMonths(-cmsUser.DataPermission.DataControlByMonth.Value);
                createEndTime = curTime;
                if (createTimeStart.HasValue)
                {
                    if (createTimeStart >= createStartTime && createTimeStart <= createEndTime)
                    {
                        createStartTime = createTimeStart;
                    }                    
                }
                if (createTimeEnd.HasValue)
                {
                    if (createTimeEnd >= createStartTime && createTimeEnd <= createEndTime)
                    {
                        createEndTime = createTimeEnd;
                    }
                }
            }
            else
            {
                createStartTime = createTimeStart;
                createEndTime = createTimeEnd;
            }

            #region 审核状态重构
            DataStatus? dataStatus = null;
            BonusVerifyStatus? bvStatus = null;
            if (bonusVerifyStatus.HasValue)
            {
                if (bonusVerifyStatus.Value == 100)
                {
                    dataStatus = DataStatus.Invalid;
                }
                else
                {
                    bvStatus = (BonusVerifyStatus)bonusVerifyStatus;
                }
            }
            #endregion

            #region 金额顺序处理
            if (amountStart.HasValue && amountEnd.HasValue && amountStart.Value > amountEnd.Value)
            {
                var tempAmount = amountEnd.Value;
                amountEnd = amountStart;
                amountStart = tempAmount;
            }
            #endregion

            Tuple<List<ConsBonusHistory>, long> data = null;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_ConsBonusHistory"]);
            //int openEs = AppSettingsConfig.EsData_ConsBonusHistory;
            if (openEs)
            {
                data = await consBonusHistoryRepoEs.GetList(consBonusOrigin, mallId, applytimestart, applytimeend, mobile, cardNo, tradeSerialNo, shopName, payType, bvStatus, createStartTime, createEndTime, dataStatus, amountStart, amountEnd, cardtypeid, pageIndex, pageSize);
            }
            else
            {
                data = await consBonusHistoryRepo.GetTupleList(consBonusOrigin, mallId, applytimestart, applytimeend, mobile, cardNo, tradeSerialNo, shopName, payType, bvStatus, createStartTime, createEndTime, dataStatus, amountStart, amountEnd, cardtypeid, pageIndex, pageSize);
            }
            var consBonusHistoryList = data.Item1;
            var count = (int)data.Item2;

            //long count = 0;
            //List<ConsBonusHistory> consBonusHistoryList = null;

            //count = await consBonusHistoryRepo.GetCount(consBonusOrigin, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType);
            //consBonusHistoryList = await consBonusHistoryRepo.GetList(consBonusOrigin, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType, pageIndex: pageIndex, pageSize: pageSize);

            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");

            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallId.Value);

            if (mallCardSetting != null)
            {
                if (mallCardSetting.CRMType == 2)
                {
                    ViewBag.IsThirdCRMType = true;
                }
            }

            var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == mallId.Value && t.Status == Status.Normal);
            if (returnBonusRule != null && returnBonusRule.IsOpenThirdCRMReturn)
            {
                ViewBag.IsOpenThirdCRMReturn = returnBonusRule.IsOpenThirdCRMReturn;
                // ViewBag.IsOpenReturnCoupon = returnBonusRule.IsOpenReturnCoupon;
            }

            if (consBonusHistoryList?.Count > 0)
            {
                var tradeIDs = consBonusHistoryList.Select(x => x.TradeID).ToList();
                var consumeList = await consumeRepo.GetListAsync(t => tradeIDs.Contains(t.TradeID) && t.MallID == mallId.Value, includeFieldExp: t => new { t.TotalAmount, t.TradeID });
                ViewBag.ConsumeList = consumeList;
            }

            ViewBag.ConsBonusHistoryList = consBonusHistoryList;
            ViewBag.pager = pager;

            ViewBag.memberCardConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallId.Value && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Title });

            //查询log记录
            BrowseLog browseLog = new BrowseLog();
            browseLog.MallID = mallId.Value;
            browseLog.CMSUserID = Identity.CMSUser.ID;
            browseLog.CMSUserName = Identity.CMSUser.Name;
            browseLog.CreateTime=DateTime.Now;
            browseLog.Content = consBonusHistoryList;
            await browseLogRepo.InsertAsync(browseLog);
            return View();
        }
        /// <summary>
        ///  消费积分导出
        /// </summary>
        /// 
        [CheckPermission(PermissionList.ConsBonusHistoryExcel)]
        public async Task<JsonResult> UserHistoryListExpor(long? mallId, string cardno, string mobile, DateTime? applytimestart, DateTime? applytimeend, string tradeSerialNo, string shopName, string jsFunc, int consBonusOrigin, Enum.PayType? payType, int? bonusVerifyStatus, double? amountStart, double? amountEnd, int? cardtypeid, DateTime? createTimeStart, DateTime? createTimeEnd, int exportCount = 200000)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            DateTime? createStartTime = null;
            DateTime? createEndTime = null;
            if (cmsUser != null
                                && cmsUser.ID > 0
                                && cmsUser.DataPermission != null
                                && cmsUser.DataPermission.DataControlList?.Count > 0
                                && cmsUser.DataPermission.DataControlList.Contains(101)
                                && cmsUser.DataPermission.IsDataControl
                                && cmsUser.DataPermission.IsControlExport
                                && cmsUser.DataPermission.DataControlByMonth.HasValue)
            {
                DateTime curTime = DateTime.Now;
                createStartTime = curTime.Date.AddMonths(-cmsUser.DataPermission.DataControlByMonth.Value);
                createEndTime = curTime;

                if (createTimeStart.HasValue)
                {
                    if (createTimeStart >= createStartTime && createTimeStart <= createEndTime)
                    {
                        createStartTime = createTimeStart;
                    }
                }
                if (createTimeEnd.HasValue)
                {
                    if (createTimeEnd >= createStartTime && createTimeEnd <= createEndTime)
                    {
                        createEndTime = createTimeEnd;
                    }
                }
            }
            else
            {
                createStartTime = createTimeStart;
                createEndTime = createTimeEnd;
            }

            #region 审核状态重构
            DataStatus? dataStatus = null;
            BonusVerifyStatus? bvStatus = null;
            if (bonusVerifyStatus.HasValue)
            {
                if (bonusVerifyStatus.Value == 100)
                {
                    dataStatus = DataStatus.Invalid;
                }
                else
                {
                    bvStatus = (BonusVerifyStatus)bonusVerifyStatus;
                }
            }
            #endregion

            #region 金额顺序处理
            if (amountStart.HasValue && amountEnd.HasValue && amountStart.Value > amountEnd.Value)
            {
                var tempAmount = amountEnd.Value;
                amountEnd = amountStart;
                amountStart = tempAmount;
            }
            #endregion

            long count = 0;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_ConsBonusHistory"]);
            //int openEs = AppSettingsConfig.EsData_ConsBonusHistory;
            if (openEs)
            {
                var data = await consBonusHistoryRepoEs.GetListExport(consBonusOrigin, mallId, applytimestart, applytimeend, mobile, cardno, tradeSerialNo, shopName, payType, bvStatus, createStartTime, createEndTime, dataStatus, amountStart, amountEnd, cardtypeid, 1, null);
                count = data.Item2;
            }
            else
            {
                count = await consBonusHistoryRepo.GetCount(consBonusOrigin, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardno, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType, bonusVerifyStatus: bvStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, amountStart: amountStart, amountEnd: amountEnd, cardtypeid: cardtypeid);
            }

            if (count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

            if (count > 5000000)
            {
                return JsonResult(new { success = false, mess = "当前导出数据量过大，请联系客户经理协助导出。" });
            }

            //long count = await consBonusHistoryRepo.GetCount(consBonusOrigin, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardno, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType);
            var Search = new { mallId = mallId, startTime = applytimestart, endTime = applytimeend, mobile = mobile, cardNo = cardno };
            SearchConsBonusHistoryViewModel searchModel = new SearchConsBonusHistoryViewModel()
            {
                MallID = mallId,
                CardNo = cardno,
                Mobile = mobile,
                TradeTimeStart = applytimestart,
                TradeTimeEnd = applytimeend,
                CreateTimeStart = createStartTime,
                CreateTimeEnd = createEndTime,
                ConsBonusOrigin = consBonusOrigin,
                TradeSerialNo = tradeSerialNo,
                ShopName = shopName,
                PayType = payType,
                CardTypeID = cardtypeid,
                AmountStart = amountStart,
                AmountEnd = amountEnd,
                BonusVerifyStatus = bvStatus,
                DataStatus = dataStatus
            };

            var searchModelJson = JsonConvert.SerializeObject(searchModel);

            var stateList = new List<ProcessState> { ProcessState .NotProcess, ProcessState .Processing};
            var mpExportBusTask = await mpExportBusTaskRepo.GetAsync(t => t.MpUserID == Identity.CMSUser.ID && t.MallID == mallId.Value && t.FilterExp.Equals(searchModelJson) && t.BusinessType == 4 && stateList.Contains(t.ProcessState));
            if (mpExportBusTask != null)
            {
                return JsonResult(new { success = false, mess = "请勿重复导出！" });
            }

            var mpExportBusTaskCount = await mpExportBusTaskRepo.CountAsync(t => t.MpUserID == Identity.CMSUser.ID && t.MallID == mallId.Value && t.BusinessType == 4 && stateList.Contains(t.ProcessState));
            if (mpExportBusTaskCount> 3)
            {
                return JsonResult(new { success = false, mess = "请勿频繁导出！" });
            }

            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = mallId.Value;
            exportexcel.ExportExcelType = ExportExcelType.SpendRecor;
            exportexcel.FilterExp = searchModelJson;
            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);

            //异步导出任务表
            var taskEntuty = new Entity.Task.MpExportBusTask()
            {
                MallID = mallId.Value,
                BusinessType = 4,
                FilterExp = searchModelJson,
                MpUserID = Identity.CMSUser.ID,
                ExportExcelID = exportexcel.ID,
                ExportCount = exportCount
            };

            await mpExportBusTaskRepo.InsertAsync(taskEntuty);

            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });

            #region 导出执行走异步处理
            //var title = "消费积分记录";
            //DateTime dt = DateTime.Now;
            //string filePath = Server.MapPath("~/Temp/BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

            //try
            //{
            //    int pagesize = 2000;
            //    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
            //    DataTable filedt = new DataTable();
            //    List<ConsBonusHistory> list2;
            //    //var list2 = await consBonusHistoryRepo.GetListrExcel(consBonusOrigin, pagesize, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardno, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType, id: null);
            //    if (openEs)
            //    {
            //        var dataList = await consBonusHistoryRepoEs.GetListExport(consBonusOrigin, mallId, applytimestart, applytimeend, mobile, cardno, tradeSerialNo, shopName, payType, bvStatus, createStartTime, createEndTime, dataStatus, amountStart, amountEnd, cardtypeid, pagesize, null);
            //        list2 = dataList.Item1;
            //    }
            //    else
            //    {
            //        list2 = await consBonusHistoryRepo.GetListrExcel(consBonusOrigin, pagesize, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardno, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType, bonusVerifyStatus: bvStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, amountStart: amountStart, amountEnd: amountEnd, cardtypeid: cardtypeid, id: null);
            //    }
            //    var shoplist = new List<Shop>();
            //    var consumePayList = new List<ConsumePay>();
            //    var consumePromotionList = new List<ConsumePromotion>();
            //    if (list2 != null && list2.Count > 0)
            //    {
            //        var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId.Value);
            //        bool isHidePhotoUrlExport = false;
            //        if (mallConfig != null)
            //        {
            //            isHidePhotoUrlExport = mallConfig.IsHidePosTicketBonusUrlExport;
            //        }

            //        var tradeIDs = list2.Select(x => x.TradeID).ToList();
            //        consumePayList = await consumePayRepo.GetListAsync(x => x.MallID == mallId.Value && tradeIDs.Contains(x.TradeID));
            //        consumePromotionList = await consumePromotionRepo.GetListAsync(x => x.MallID == mallId.Value && tradeIDs.Contains(x.TradeID));
            //        shoplist = await shopRepo.GetListAsync(x => x.MallID == mallId.Value && x.Status == Status.Normal);
            //        var consumeList = await consumeRepo.GetListAsync(t => tradeIDs.Contains(t.TradeID) && t.MallID == mallId.Value, includeFieldExp: t => new { t.ConsumePhotoList, t.TotalAmount, t.PromotionAmount, t.TradeID });
            //        var memberCardConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallId.Value && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Title });
            //        //导出Excel文件
            //        if (list2.Count < pagesize)
            //        {
            //            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
            //            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetIntegralRecordExcelDataTable(list2, shoplist, consumePayList, consumePromotionList, consumeList, cmsUser, memberCardConfigList, isHidePhotoUrlExport), filePath, fileName);
            //        }
            //        else
            //        {
            //            var firstdt = DownExcelBLL.GetIntegralRecordExcelDataTable(list2, shoplist, consumePayList, consumePromotionList, consumeList, cmsUser, memberCardConfigList, isHidePhotoUrlExport);
            //            filedt.Merge(firstdt);
            //            var tempid = list2[list2.Count - 1].ID;
            //            int fileindex = 1;
            //            for (int i = 1; i <= pagecount; i++)
            //            {
            //                List<ConsBonusHistory> list;
            //                //var list = await consBonusHistoryRepo.GetListrExcel(consBonusOrigin, pagesize, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardno, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType, id: tempid);
            //                if (openEs)
            //                {
            //                    var _dataList = await consBonusHistoryRepoEs.GetListExport(consBonusOrigin, mallId, applytimestart, applytimeend, mobile, cardno, tradeSerialNo, shopName, payType, bvStatus, createStartTime, createEndTime, dataStatus, amountStart, amountEnd, cardtypeid, pagesize, tempid);
            //                    list = _dataList.Item1;
            //                }
            //                else
            //                {
            //                    list = await consBonusHistoryRepo.GetListrExcel(consBonusOrigin, pagesize, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardno, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType, bonusVerifyStatus: bvStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, amountStart: amountStart, amountEnd: amountEnd, cardtypeid: cardtypeid, id: tempid);
            //                }
            //                if (list != null && list.Count > 0)
            //                {
            //                    //导出Excel文件
            //                    tempid = list[list.Count() - 1].ID;
            //                    var _tradeIDs = list.Select(x => x.TradeID).ToList();
            //                    var _consumePayList = await consumePayRepo.GetListAsync(x => x.MallID == mallId.Value && _tradeIDs.Contains(x.TradeID));
            //                    var _consumePromotionList = await consumePromotionRepo.GetListAsync(x => x.MallID == mallId.Value && _tradeIDs.Contains(x.TradeID));
            //                    var _consumeList = await consumeRepo.GetListAsync(t => _tradeIDs.Contains(t.TradeID) && t.MallID == mallId.Value, includeFieldExp: t => new { t.ConsumePhotoList, t.TotalAmount, t.PromotionAmount, t.TradeID });
            //                    var tempdt = DownExcelBLL.GetIntegralRecordExcelDataTable(list, shoplist, _consumePayList, _consumePromotionList, _consumeList, cmsUser, memberCardConfigList, isHidePhotoUrlExport);
            //                    filedt.Merge(tempdt);

            //                    if (filedt.Rows.Count == exportCount)
            //                    {
            //                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
            //                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
            //                        fileindex++;
            //                        filedt.Clear();
            //                    }
            //                }
            //                else
            //                {
            //                    break;
            //                }
            //            }
            //            if (filedt.Rows.Count > 0)
            //            {
            //                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
            //                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
            //                filedt.Clear();
            //            }
            //        }
            //        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
            //        {
            //            string errStr = "";
            //            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath("~/Temp/BonusRecord/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
            //            if (!issure)
            //            {
            //                var itemDesc = "压缩文件出错";
            //                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
            //                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //            }
            //            //删除临时导出目录
            //            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
            //            {
            //                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
            //            }

            //            var path = Server.MapPath("~/Temp/BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
            //            //var dpath = "BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
            //            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
            //            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
            //            var uploadUrl = WebConfig.Site_Upload;
            //            //var ossUrl = WebConfig.Site_Oss;
            //            var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "BonusRecord", path);
            //            if (System.IO.File.Exists(path))
            //            {
            //                System.IO.File.Delete(path);
            //            }
            //            if (string.IsNullOrEmpty(uploadResult.Item1))
            //            {
            //                //修改下载地址以及状态
            //                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
            //                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
            //                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
            //                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
            //            }
            //            else
            //            {
            //                //修改下载地址以及状态
            //                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
            //                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
            //                .Set(x => x.Desc, "文件上传OSS失败"));
            //                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //            }
            //            //if (isFlag)
            //            //{
            //            //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
            //            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
            //            //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
            //            //}
            //            //else
            //            //{
            //            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
            //            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //            //}
            //        }
            //        else
            //        {
            //            var itemDesc = "生成失败，异常原因：【服务器异常】";
            //            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
            //            return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //        }
            //    }
            //    else
            //    {
            //        return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //    }
            //}

            //catch (Exception ex)
            //{

            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //} 
            #endregion
        }

        [CheckPermission(PermissionList.BonusConfig)]
        public async Task<ActionResult> BonusConfig(long? mallID)
        {
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                ViewBag.IsInnerUser = 1;
            }
            MallConfig model = new MallConfig();
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            ViewBag.mallID = mallID;
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID.Value);
            if (mallCardSetting != null)
            {
                ViewBag.CRMType = mallCardSetting.CRMType;

                if (mallCardSetting != null)
                {
                    //云单商场或者第三方CRM
                    if (mallCardSetting.CRMType == 1 || mallCardSetting.CRMType == 2)
                    {
                        ViewBag.IsShowCsTicketBonusAboveLimit = true;
                    }
                }
            }

            model = (await mallConfigRepo.GetListAsync(x => x.MallID == mallID)).FirstOrDefault();
            if (model != null)
            {
                ////开启小票识别
                //if (model.IsOpenInvoiceDiscern)
                //{
                var aiRVMallPluginDetailModel = await _AIReceiptVerifyBusiness.GetAppStoreDetail(mallID.Value);
                ViewBag.AIRVMallPluginDetailModel = aiRVMallPluginDetailModel;
                //查询AI审核商场规则
                var rvMallRuleConfig = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == mallID && t.IsEnable && t.Status == Status.Normal);
                if (rvMallRuleConfig != null && rvMallRuleConfig.IsInvoiceAutomaticPass)
                {
                    //小票自动审核通过
                    ViewBag.IsInvoiceAutomaticPass = rvMallRuleConfig.IsInvoiceAutomaticPass;
                }
                //}
                return View(model);
            }
            return Content("您访问的商场不存在了,或者已经被删除了");
        }
        [ValidateInput(false)]
        [HttpPost]
        [CheckPermission(PermissionList.BonusConfig)]
        public async Task<JsonResult> BonusConfig(MallReq req)
        {
            if (req.MallID <= 0)
            {
                if (Identity.MallID <= 0)
                {
                    return JsonError("参数错误!");
                }
                req.MallID = Identity.MallID;
            }

            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(req.MallID, Identity.CMSUser))
            {
                return Json(new { success = false, err = "没有权限" });
            }

            if (req.ID > 0) //修改
            {
                MallConfig res = null;
                switch (req.Type)
                {
                    case 1:
                        res = await mallConfigRepo.FindOneAndUpdateAsync(x => x.ID == req.ID && x.MallID == req.MallID,
                        t =>
                    t.Set(x => x.IsScanBonus, req.IsScanBonus)
                   .Set(x => x.IsPhotoBonus, req.IsPhotoBonus)
                   .Set(x => x.BonusGuide, req.BonusGuide)
                   .Set(x => x.ConsumeDesc, req.ConsumeDesc)
                   .Set(x => x.GuideCopy, req.GuideCopy)
                   .Set(x => x.IsBonusGuideOpencard, req.IsBonusGuideOpencard)
                   .Set(x => x.BonusGuideOpencardDay, req.BonusGuideOpencardDay)
                   .Set(x => x.ConsumeCenterDesc, req.ConsumeCenterDesc)
                   .Set(x => x.ConsumeCenterDescURL, req.ConsumeCenterDescURL)
                  /* .Set(x => x.IsOpenGetUserBonusHistory, req.IsOpenGetUserBonusHistory)
                   .Set(x => x.IsCsTicketBonusAboveAmountUploadImage, req.IsCsTicketBonusAboveAmountUploadImage)
                   .Set(x => x.CsTicketBonusAboveAmount, req.CsTicketBonusAboveAmount)*/
                   .Set(x => x.UpdateTime, DateTime.Now)
                   .Set(x => x.Updator, Identity.CMSUser.Updator)
                   .Set(x => x.UpdatorID, Identity.CMSUser.UpdatorID)
                   );
                        break;
                    case 2:
                        res = await mallConfigRepo.FindOneAndUpdateAsync(x => x.ID == req.ID && x.MallID == req.MallID,
                                 t =>
                                t.Set(x => x.ConsumeDay, req.ConsumeDay)
                                .Set(x => x.ConsumeDayAfter, req.ConsumeDayAfter)
                                .Set(x => x.StrongSerialNumberShopList, req.StrongSerialNumberShopList)
                                .Set(x => x.UsersJudgedRepeatShopList, req.UsersJudgedRepeatShopList)
                                .Set(x => x.UpdateTime, DateTime.Now)
                                .Set(x => x.Updator, Identity.CMSUser.Updator)
                                .Set(x => x.UpdatorID, Identity.CMSUser.UpdatorID)
                                );
                        //同步强单号商户到众包层商户规则开启流水号去重开关
                        if (req.StrongSerialNumberShopList?.Count > 0)
                        {
                            await rvShopRuleConfigRepo.UpdateManyAsync(t => t.MallID == req.MallID
                            && req.StrongSerialNumberShopList.Contains(t.ShopID)
                            && !t.IsSerialNumRemoveDuplicate,
                            RVShopRuleConfigRepo.Update.Set(t => t.IsSerialNumRemoveDuplicate, true)
                            .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                            .Set(t => t.Updator, Identity.CMSUser.Name)
                            .Set(t => t.UpdateTime, DateTime.Now));
                        }
                        break;
                    case 3:
                        res = await mallConfigRepo.FindOneAndUpdateAsync(x => x.ID == req.ID && x.MallID == req.MallID,
                     t =>
                     t.Set(x => x.IsUserInfo, req.IsUserInfo)
                     .Set(x => x.IsManyPhoto, req.IsManyPhoto)
                     .Set(x => x.ManyPhotoType, req.ManyPhotoType)
                     .Set(x => x.ManyPhotoMinNumber, req.ManyPhotoMinNumber)
                     .Set(x => x.ManyPhotoMaxNumber, req.ManyPhotoMaxNumber)
                    .Set(x => x.PhotoNumber, req.PhotoNumber)
                    .Set(x => x.PosTicketBonusDataList, req.PosTicketBonusDataList)
                    .Set(x => x.PosTicketBonusBottomDesc, req.PosTicketBonusBottomDesc)
                    .Set(x => x.NotPosTicketBonusShopList, req.NotPosTicketBonusShopList)
                    .Set(x => x.ConsumeAmountRemind, req.ConsumeAmountRemind)

                    .Set(x => x.IsOpenGetUserBonusHistory, req.IsOpenGetUserBonusHistory)
                    .Set(x => x.IsCsTicketBonusAboveAmountUploadImage, req.IsCsTicketBonusAboveAmountUploadImage)
                    .Set(x => x.CsTicketBonusAboveAmount, req.CsTicketBonusAboveAmount)

                    .Set(x => x.IsOpenCsTicketBonusAboveLimit, req.IsOpenCsTicketBonusAboveLimit)

                    .Set(x => x.UpdateTime, DateTime.Now)
                    .Set(x => x.Updator, Identity.CMSUser.Updator)
                    .Set(x => x.UpdatorID, Identity.CMSUser.UpdatorID)
                    );
                        break;
                }
                //var res =await mallConfigRepo.FindOneAndUpdateAsync(x => x.ID == req.ID,
                //     t =>
                //     t.Set(x => x.IsScanBonus, req.IsScanBonus)
                //    .Set(x => x.IsPhotoBonus, req.IsPhotoBonus)
                //    .Set(x => x.BonusGuide, req.BonusGuide)
                //    .Set(x => x.ConsumeDay, req.ConsumeDay)
                //    .Set(x => x.ConsumeDesc, req.ConsumeDesc)
                //    .Set(x => x.IsUserInfo, req.IsUserInfo)
                //    .Set(x => x.GuideCopy, req.GuideCopy)
                //    .Set(x => x.IsBonusGuideOpencard, req.IsBonusGuideOpencard)
                //    .Set(x => x.BonusGuideOpencardDay, req.BonusGuideOpencardDay)
                //    .Set(x => x.ConsumeCenterDesc, req.ConsumeCenterDesc)
                //    .Set(x => x.ConsumeCenterDescURL, req.ConsumeCenterDescURL)
                //    .Set(x => x.PosTicketBonusDataList, req.PosTicketBonusDataList)
                //    .Set(x => x.IsManyPhoto, req.IsManyPhoto)
                //    .Set(x => x.PhotoNumber, req.PhotoNumber)
                //    .Set(x => x.PosTicketBonusBottomDesc, req.PosTicketBonusBottomDesc)
                //    );
                if (res != null)
                {
                    return JsonSuccess("修改成功");
                }
            }
            else  //添加
            {
                // 添加操作在创建商场的时候局添加了
                return JsonSuccess("该商场还没有创建,联系管理员");
            }

            return JsonError("操作失败!!");
        }

        [CheckPermission(PermissionList.BonusConfig)]
        [CheckPermission(PermissionList.AdvancedBonusConfig)]
        public async Task<ActionResult> AdvancedBonusConfig(long? mallID)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return Util.CommonBLL.GotoError(1, "登录超时或没有此权限", Identity.MallID.ToString());
            }
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                ViewBag.IsInnerUser = 1;
            }

            MallConfig model = new MallConfig();
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            ViewBag.mallID = mallID;
            //退货退积分规则
            var returnBonusRule = await returnBonusRuleRepo.GetAsync(x => x.MallID == mallID.Value);
            ViewBag.returnBonusRule = returnBonusRule;

            //是否显示退货退积分配置
            var isShowReturnConsumeConfig = true;
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID.Value);
            if (mallCardSetting != null)
            {
                if (mallCardSetting.CRMType == 2)
                {
                    ViewBag.IsThirdCRMType = true;
                }
                /*//云单商场或者第三方CRM
                if (mallCardSetting.CRMType == 1 || mallCardSetting.CRMType == 2)
                {
                    ViewBag.IsShowCsTicketBonusAboveLimit = true;
                }*/
                //CRMSaas3.0不显示退货退积分配置
                if (mallCardSetting.CRMType == 6)
                {
                    isShowReturnConsumeConfig = false;
                }

                ViewBag.CRMType = mallCardSetting.CRMType;
            }
            ViewBag.IsShowReturnConsumeConfig = isShowReturnConsumeConfig;

            //高级配置
            var advanceConfig= await advanceConfigRepo.GetAsync(x => x.MallID == mallID.Value);
            AdvanceConfigViewModel advanceConfigViewModel = new AdvanceConfigViewModel(mallID.Value);
            if (advanceConfig != null)
            {
                advanceConfigViewModel.ID = advanceConfig.ID;
                advanceConfigViewModel.MallID = advanceConfig.MallID;
                advanceConfigViewModel.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                advanceConfigViewModel.ConsumeBonusCheckEnabled = advanceConfig.ConsumeBonusCheckEnabled;
                advanceConfigViewModel.PosSalesVerifyEnabled = advanceConfig.PosSalesVerifyEnabled;
                advanceConfigViewModel.ExchangeRate = advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0
                    ? advanceConfig.ExchangeRateItems.FirstOrDefault().ExchangeRate
                    : 0;
            }
            ViewBag.advanceConfigViewModel = advanceConfigViewModel;

            model = (await mallConfigRepo.GetListAsync(x => x.MallID == mallID)).FirstOrDefault();
            if (model != null)
            {
                return View(model);
            }

            return Content("您访问的商场不存在了,或者已经被删除了");
        }

        #region old AdvancedBonusConfig
        //[ValidateInput(false)]
        //[HttpPost]
        //[CheckPermission(PermissionList.BonusConfig)]
        //[CheckPermission(PermissionList.AdvancedBonusConfig)]
        //public async Task<JsonResult> AdvancedBonusConfig(AdvancedBonusConfigRequest request)
        //{
        //    if (request.MallID <= 0)
        //    {
        //        if (Identity.MallID <= 0)
        //        {
        //            return JsonError("参数错误!");
        //        }
        //        request.MallID = Identity.MallID;
        //    }
        //    if (request.ID > 0) //修改
        //    {
        //        UpdateDefinition<MallConfig> updateModel;
        //        if (request.IsInvoiceAutomaticPass)
        //        {
        //            updateModel = MallConfigRepo.Update.Set(x => x.IsOpenInvoiceDiscern, request.IsOpenInvoiceDiscern)
        //           .Set(x => x.IsMallcooOutSource, request.IsMallcooOutSource)
        //           .Set(x => x.IsInvoiceAutomaticPass, request.IsInvoiceAutomaticPass)
        //           .Set(x => x.TradeTimeConfidence, request.TradeTimeConfidence)
        //           .Set(x => x.AmountConfidence, request.AmountConfidence)
        //           .Set(x => x.ShopConfidence, request.ShopConfidence)
        //           .Set(x => x.SerialNoConfidence, request.SerialNoConfidence)
        //           .Set(x => x.DeviceIDConfidence, request.DeviceIDConfidence)
        //           .Set(x => x.PayTypeConfidence, request.PayTypeConfidence);
        //        }
        //        else
        //        {
        //            updateModel = MallConfigRepo.Update.Set(x => x.IsOpenInvoiceDiscern, request.IsOpenInvoiceDiscern)
        //           .Set(x => x.IsMallcooOutSource, request.IsMallcooOutSource)
        //           .Set(x => x.IsInvoiceAutomaticPass, request.IsInvoiceAutomaticPass);
        //        }

        //        var res = await mallConfigRepo.FindOneAndUpdateAsync(x => x.ID == request.ID, updateModel);
        //        if (res != null)
        //        {
        //            return JsonSuccess("修改成功");
        //        }
        //    }
        //    else  //添加
        //    {
        //        // 添加操作在创建商场的时候局添加了
        //        return JsonSuccess("该商场还没有创建,联系管理员");
        //    }

        //    return JsonError("操作失败!!");
        //}
        #endregion
        #region new AdvancedBonusConfig
        [ValidateInput(false)]
        [HttpPost]
        [CheckPermission(PermissionList.BonusConfig)]
        [CheckPermission(PermissionList.AdvancedBonusConfig)]
        public async Task<ActionResult> AdvancedBonusConfig(string postData, string postReturnData,string forceReturnChannelList,string postAdvanceConfigData)
        {
            var flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<MallConfig>(postData, settings);
                    if (model.ID > 0)
                    {
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }

                        var mallConfig = await mallConfigRepo.GetAsync(t => t.ID == model.ID && t.MallID == model.MallID);
                        if (mallConfig != null)
                        {
                            await mallConfigRepo.FindOneAndUpdateAsync(x => x.ID == mallConfig.ID, MallConfigRepo.Update
                                .Set(t => t.IsOpenInvoiceDiscern, model.IsOpenInvoiceDiscern)
                                .Set(t => t.IsMallcooOutSource, model.IsMallcooOutSource)
                                //2021-05-06 AI小票SaaS版时隐藏
                                //.Set(t => t.IsNotShowReceiptDiscernResult, model.IsNotShowReceiptDiscernResult))
                                .Set(t => t.IsHideMallAdvanceRule, model.IsHideMallAdvanceRule)
                                .Set(t => t.IsHidePosTicketBonusUrlExport, model.IsHidePosTicketBonusUrlExport)
                                //.Set(t => t.StrongSerialNumberShopList, model.StrongSerialNumberShopList)
                                //.Set(t => t.IsOpenCsTicketBonusAboveLimit, model.IsOpenCsTicketBonusAboveLimit)
                                .Set(t => t.IsOpenCsTicketBonusReceiptDiscern, model.IsOpenCsTicketBonusReceiptDiscern)
                                //.Set(t => t.UsersJudgedRepeatShopList, model.UsersJudgedRepeatShopList)
                                .Set(t => t.UpdateTime, DateTime.Now)
                                .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                                .Set(t => t.Updator, Identity.CMSUser.Name));

                           /* //同步强单号商户到众包层商户规则开启流水号去重开关
                            if (model.StrongSerialNumberShopList?.Count > 0)
                            {
                                await rvShopRuleConfigRepo.UpdateManyAsync(t => t.MallID == model.MallID
                                && model.StrongSerialNumberShopList.Contains(t.ShopID)
                                && !t.IsSerialNumRemoveDuplicate,
                                RVShopRuleConfigRepo.Update.Set(t => t.IsSerialNumRemoveDuplicate, true)
                                .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                                .Set(t => t.Updator, Identity.CMSUser.Name)
                                .Set(t => t.UpdateTime, DateTime.Now));
                            }*/

                            flag = true;
                            //开启猫酷众包审核-自动创建该商场审核规则
                            if (model.IsMallcooOutSource)
                            {
                                var rvMallRuleConfig = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == mallConfig.MallID && t.Status != Status.Deleted);
                                if (rvMallRuleConfig == null)
                                {
                                    var rvMallConfigEntity = new RVMallRuleConfig()
                                    {
                                        MallID = mallConfig.MallID
                                    };
                                    var mall = await mallRepo.GetAsync(t => t.ID == mallConfig.MallID && t.Status == Status.Normal);
                                    if (mall != null)
                                    {
                                        rvMallConfigEntity.MallName = mall.Name;
                                    }
                                    await rvMallRuleConfigRepo.InsertAsync(rvMallConfigEntity);
                                    //平台快捷回复
                                    var baseQRList = await rvBaseQuickReplyRepo.GetListAsync();
                                    if (baseQRList != null && baseQRList.Count > 0)
                                    {
                                        var baseQuickReplyList = new List<RVMallQuickReply>();
                                        baseQRList.ForEach(t => baseQuickReplyList.Add(new RVMallQuickReply()
                                        {
                                            MallID = mallConfig.MallID,
                                            ReplyType = t.ReplyType,
                                            ReplyMaxType = t.ReplyMaxType,
                                            ReplyContent = t.ReplyContent,
                                            IsBase = true
                                        }));
                                        foreach (var item in baseQuickReplyList)
                                        {
                                            item.CreatorID = Identity.CMSUser.CreatorID;
                                            item.Creator = Identity.CMSUser.Creator;
                                            item.UpdatorID = Identity.CMSUser.CreatorID;
                                            item.Updator = Identity.CMSUser.Creator;
                                            await rvMallQuickReplyRepo.InsertAsync(item);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(postReturnData))
                {
                    var model = JsonConvert.DeserializeObject<ReturnBonusRule>(postReturnData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    if (!string.IsNullOrEmpty(forceReturnChannelList) && forceReturnChannelList != "[]")
                    {
                        string temp = forceReturnChannelList.Substring(1, forceReturnChannelList.Length - 2).Replace("\"", "");
                        var tempList = temp.Split(',').ToList();
                        var frcList = tempList.Select<string, ReturnChannelType>(x => (ReturnChannelType)System.Enum.Parse(typeof(ReturnChannelType), x)).ToList();
                        model.ForceReturnChannelList = frcList;
                    }
                    else
                    {
                        model.ForceReturnChannelList = null;
                    }

                    if (model.ID > 0)
                    {
                        var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.ID == model.ID && t.MallID == model.MallID);
                        if (returnBonusRule != null)
                        {
                            var oldomcc = returnBonusRule.ToBsonDocument();

                            returnBonusRule.MallID = model.MallID;
                            returnBonusRule.CanByReturnDay = model.CanByReturnDay;
                            returnBonusRule.LowerLimitBonus = model.LowerLimitBonus;
                            returnBonusRule.IsOpenReturnCoupon = model.IsOpenReturnCoupon;
                            returnBonusRule.IsOpenThirdCRMReturn = model.IsOpenThirdCRMReturn;
                            returnBonusRule.ForceReturnChannelList = model.ForceReturnChannelList;
                            returnBonusRule.UpdatorID = Identity.CMSUser.ID;
                            returnBonusRule.Updator = Identity.CMSUser.Name;
                            returnBonusRule.UpdateTime = DateTime.Now;

                            await returnBonusRuleRepo.UpdateAsync(x => x.ID == returnBonusRule.ID, returnBonusRule, oldomcc);
                            flag = true;
                        }
                    }
                    else
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        await returnBonusRuleRepo.InsertAsync(model);
                        flag = true;
                    }
                }

                if (!string.IsNullOrEmpty(postAdvanceConfigData))
                {
                    var model = JsonConvert.DeserializeObject<AdvanceConfigViewModel>(postAdvanceConfigData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    if(model.AmountSupportForeign && model.ExchangeRate.CompareTo(decimal.Zero) <= 0)
                    {
                        return Json(new { success = false, err = "当支持录入外币时，请填写外币汇率" });
                    }
                   
                    if (model.ID > 0)
                    {
                        var advanceConfig = await advanceConfigRepo.GetAsync(t => t.ID == model.ID && t.MallID == model.MallID);
                        if (advanceConfig != null)
                        {
                            var oldomcc = advanceConfig.ToBsonDocument();

                            advanceConfig.MallID = model.MallID;
                            advanceConfig.AmountSupportForeign = model.AmountSupportForeign;
                            // ConsumeBonusCheckEnabled / PosSalesVerifyEnabled：本页不维护，保留库内值（工单刷库）

                            List<ExchangeRateItem> ExchangeRateItems = new List<ExchangeRateItem>();
                            if (model.AmountSupportForeign || model.ExchangeRate.CompareTo(decimal.Zero) > 0)
                            {
                                ExchangeRateItem exchangeRateItem = new ExchangeRateItem();
                                exchangeRateItem.SourceCurrency = Currency.CNY;
                                exchangeRateItem.TargetCurrency = Currency.HKD;
                                exchangeRateItem.ExchangeRate = model.ExchangeRate;
                                exchangeRateItem.RevExchangeRate = model.ExchangeRate.CompareTo(decimal.Zero) > 0
                                    ? Math.Round(1 / exchangeRateItem.ExchangeRate, 4, MidpointRounding.AwayFromZero)
                                    : 0;
                                ExchangeRateItems.Add(exchangeRateItem);
                            }
                            advanceConfig.ExchangeRateItems = ExchangeRateItems;

                            advanceConfig.UpdatorID = Identity.CMSUser.ID;
                            advanceConfig.Updator = Identity.CMSUser.Name;
                            advanceConfig.UpdateTime = DateTime.Now;

                            await advanceConfigRepo.UpdateAsync(x => x.ID == advanceConfig.ID, advanceConfig, oldomcc);
                            flag = true;
                        }
                    }
                    else
                    {
                        AdvanceConfig advanceConfig = new AdvanceConfig();
                        advanceConfig.MallID = model.MallID;
                        advanceConfig.AmountSupportForeign = model.AmountSupportForeign;
                        // 新建默认 false；启用走工单刷库，不接页面入参

                        List<ExchangeRateItem> ExchangeRateItems = new List<ExchangeRateItem>();
                        if (model.AmountSupportForeign || model.ExchangeRate.CompareTo(decimal.Zero) > 0)
                        {
                            ExchangeRateItem exchangeRateItem = new ExchangeRateItem();
                            exchangeRateItem.SourceCurrency = Currency.CNY;
                            exchangeRateItem.TargetCurrency = Currency.HKD;
                            exchangeRateItem.ExchangeRate = model.ExchangeRate;
                            exchangeRateItem.RevExchangeRate = model.ExchangeRate.CompareTo(decimal.Zero) > 0
                                ? Math.Round(1 / exchangeRateItem.ExchangeRate, 4, MidpointRounding.AwayFromZero)
                                : 0;
                            ExchangeRateItems.Add(exchangeRateItem);
                        }
                        advanceConfig.ExchangeRateItems = ExchangeRateItems;


                        advanceConfig.CreatorID = Identity.CMSUser.ID;
                        advanceConfig.Creator = Identity.CMSUser.Name;
                        advanceConfig.UpdatorID = Identity.CMSUser.ID;
                        advanceConfig.Updator = Identity.CMSUser.Name;
                        await advanceConfigRepo.InsertAsync(advanceConfig);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 退货退积分规则-强制退货渠道配置初始化刷数据
        /// </summary>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        [CheckPermission(PermissionList.BonusConfig)]
        [CheckPermission(PermissionList.AdvancedBonusConfig)]
        public async Task<ActionResult> RefreshForceReturnChannelConfigData()
        {
            var list = new List<Enum.ReturnChannelType>()
            {
                Enum.ReturnChannelType.AliPay,
                Enum.ReturnChannelType.TMallCloudMall,
                Enum.ReturnChannelType.WeiXinMall,
                Enum.ReturnChannelType.PayBill,
                Enum.ReturnChannelType.Yunshanfu
            };

            await returnBonusRuleRepo.UpdateManyAsync(t => t.Status == Status.Normal, ReturnBonusRuleRepo.Update.Set(t => t.ForceReturnChannelList,list));
            return Json(new { success = true });
        }
        #endregion
        public async Task<JsonResult> GetBonusConfigModel(long ID, long? MallID)
        {
            if (MallID <= 0)
            {
                if (Identity.MallID <= 0)
                {
                    return JsonError("参数错误!");
                }
                MallID = Identity.MallID;
            }
            var model = await mallConfigRepo.GetByID(ID, MallID.Value);
            if (model != null)
            {
                return Json(new { Code = 200, Data = model.BonusGuide });
            }
            return Json(new { Code = 404, Data = "" });
        }

        //public async Task<JsonResult> UserHistoryListExpor(long? mallId, string cardno, string mobile, DateTime? applytimestart, DateTime? applytimeend, string jsFunc, int consBonusOrigin)
        //{
        //    if (!mallId.HasValue)
        //    {
        //        mallId = Identity.MallID;
        //    }
        //    long count = await consBonusHistoryRepo.GetCount(consBonusOrigin, mallId: mallId, startTime: applytimestart, endTime: applytimeend, mobile: mobile, cardNo: cardno);
        //    if (count > 0)
        //    {
        //        var Search = new { mallId = mallId, startTime = applytimestart, endTime = applytimeend, mobile = mobile, cardNo = cardno };
        //        ExportExcel exportexcel = new ExportExcel();
        //        exportexcel.UID = Identity.CMSUser.ID;
        //        exportexcel.MallID = mallId.Value;
        //        exportexcel.ExportExcelType = ExportExcelType.SpendRecor;
        //        exportexcel.FilterExp = Search.ToJson();
        //        exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
        //        exportexcel.ExportInTime = DateTime.Now;
        //        await exportExcelRepo.InsertAsync(exportexcel);

        //        var title = "消费积分记录";
        //        DateTime dt = DateTime.Now;
        //        string filePath = Server.MapPath("~/Temp/BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

        //        try
        //        {
        //            int pagesize = 10000;
        //            int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
        //            for (int i = 1; i <= pagecount; i++)
        //            {
        //                var list = await consBonusHistoryRepo.GetListrExcel(consBonusOrigin, i, pagesize, mallId, applytimestart, applytimeend, mobile, cardno);
        //                if (list != null && list.Count > 0)
        //                {
        //                    //导出Excel文件
        //                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
        //                    Mc.Web.Util.ExcelHelper.ExportExcel(DownExcelBLL.GetIntegralRecordExcelDataTable(list), filePath, fileName);
        //                }
        //                else
        //                {
        //                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //                }
        //            }
        //            if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
        //            {
        //                string errStr = "";
        //                bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath("~/Temp/BonusRecord/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
        //                if (!issure)
        //                {
        //                    var itemDesc = "压缩文件出错";
        //                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
        //                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //                }
        //                //删除临时导出目录
        //                if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
        //                {
        //                    System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
        //                }

        //                var path = Server.MapPath("~/Temp/BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
        //                var dpath = "BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
        //                var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
        //                if (System.IO.File.Exists(path))
        //                {
        //                    System.IO.File.Delete(path);
        //                }
        //                if (isFlag)
        //                {
        //                    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
        //                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
        //                    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
        //                }
        //                else
        //                {
        //                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
        //                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //                }
        //            }
        //            else
        //            {
        //                var itemDesc = "生成失败，异常原因：【服务器异常】";
        //                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
        //                return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //            }
        //        }

        //        catch (Exception ex)
        //        {

        //            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
        //            return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //        }
        //    }
        //    else
        //    {
        //        return JsonResult(new { success = false, mess = "没有可以导出的数据" });
        //    }
        //}
    }
}