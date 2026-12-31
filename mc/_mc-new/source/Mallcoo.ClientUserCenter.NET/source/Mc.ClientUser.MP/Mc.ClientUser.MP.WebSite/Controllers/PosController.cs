using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.Util;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol.Std;
using Mc.MVip.Contract.Model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Nest;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using RabbitMQ.Client.Framing.Impl;
using System.Data;
using System.Web;
using Status = Mc.Mall.Enum.Status;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class PosController : BaseController
    {
        #region 仓库

        private PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }

        private MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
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

        private QuickReplyRepo quickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<QuickReplyRepo>();
            }
        }
        private AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private ReceiptDiscernResultRepo receiptDiscernResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptDiscernResultRepo>();
            }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static Mc.ClientUser.ESRepository.CsTicketBonusRepo_ES csTicketBonusRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.CsTicketBonusRepo_ES>();
            }
        }
        private static Mc.ClientUser.ESRepository.PosTicketBonusRepo_ES posTicketBonusRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.PosTicketBonusRepo_ES>();
            }
        }
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private static MallReceiptSampleReVerifyTaskRepo mallReceiptSampleReVerifyTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallReceiptSampleReVerifyTaskRepo>();
            }
        }
        private static MallReceiptSampleReVerifyRecordRepo mallReceiptSampleReVerifyRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallReceiptSampleReVerifyRecordRepo>();
            }
        }
        private static UserReceiptDiscernRepo userReceiptDiscernRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserReceiptDiscernRepo>();
            }
        }
        private static MpExportBusTaskRepo mpExportBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MpExportBusTaskRepo>();
            }
        }
        private static OCRTemplateBusiness _OCRTemplateBusiness = RepositoryContainer.Resolve<OCRTemplateBusiness>();

        AIReceiptVerifyBusiness _AIReceiptVerifyBusiness = RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();

        AdvanceConfigRepo advanceConfigRepo = RepositoryContainer.Resolve<AdvanceConfigRepo>();

        #endregion

        /// <summary>
        /// 小票拍照积分列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusList)]
        public async Task<ActionResult> PosTicketBonusList(long? mallID)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            ///获取AI小票审核配置
            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(mallID.Value);
            if (rvConfig != null)
            {
                //营销中心授权&&不是众包审核==抽样复审
                if (rvConfig.IsAppStoreGranted && !rvConfig.IsMallcooOutSource)
                {
                    ViewBag.IsReceiptSampleReVerify = 1;
                    //抽样复审工单
                    var mallSampleReVerifyCount = await mallReceiptSampleReVerifyTaskRepo.CountAsync(t => t.MallID == mallID.Value);
                    ViewBag.MallSampleReVerifyCount = mallSampleReVerifyCount;
                }
                //营销中心授权
                ViewBag.IsAppStoreGranted = rvConfig.IsAppStoreGranted ? 1 : 0;

                //var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID.Value);
                //if (mallConfig != null && mallConfig.IsOpenInvoiceDiscern && mallConfig.IsMallcooOutSource)
                //众包审核
                if (rvConfig.IsMallcooOutSource)
                {
                    ViewBag.IsMallcooOutSource = 1;
                    var applyTimeEnd = DateTime.Now.Date.ToLocalTime().AddDays(1).AddSeconds(-1);
                    var applyTimeStart = DateTime.Now.Date.AddMonths(-1).ToLocalTime();
                    List<PosTicketBonusStatus> statusList = new List<PosTicketBonusStatus>() { PosTicketBonusStatus.WaitApprove, PosTicketBonusStatus.Fail };
                    List<RVApprovedActionRole> rvAppActionList = new List<RVApprovedActionRole>() { RVApprovedActionRole.AssignMallApproved, RVApprovedActionRole.MallApprovedIntervene };
                    ViewBag.AssignOrInterveneCount = await posTicketBonusRepo.CountAsync(
                        t => t.MallID == mallID.Value
                    && t.DelStatus != Status.Deleted
                    && t.CreateTime >= applyTimeStart
                    && t.CreateTime <= applyTimeEnd
                    && statusList.Contains(t.Status)
                    && rvAppActionList.Contains(t.RVApprovedActionRole)
                    );
                    //ViewBag.AssignOrInterveneCount = await posTicketBonusRepo.GetCount(mallID, "", "", applyTimeStart, applyTimeEnd, null,null, null, null, null, null, "", true);
                }
            }

            var qrlist = await quickReplyRepo.GetListAsync(x => x.MallID == mallID && x.IsDel == false, null, t => t.ID, SortType.Descending);
            ViewBag.qrlist = qrlist;

            return View();
        }

        /// <summary>
        /// 小票拍照积分列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusList)]
        public async Task<ActionResult> PosTicketBonusListView(long? mallId, string cardno, string mobile, DateTime? applytimestart, DateTime? applytimeend, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, string approver, bool? isAssignOrIntervene, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }

            Tuple<List<PosTicketBonus>, long> data = null;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_PosTicketBonus"]);

            //B202510302403741慢查询优化：如果是首页，且不调整任何默认筛选参数，则直接查库；如果调整了筛选参数，则走ES查询
            if (openEs)
            {
                //当首页 待审核 且 默认参数(录入时间在31天以内) 查询时，需要实时性查库；否则走ES查询
                if (pageIndex == 1)
                {
                    if (applytimestart.HasValue && applytimeend.HasValue && (applytimeend.Value - applytimestart.Value).TotalDays <= 31 && status.HasValue && status.Value== PosTicketBonusStatus.WaitApprove)
                    {
                        openEs = false;
                    }
                }
            }

            //第一页强制读库，以保证列表数据的实时性
            if (openEs)
            {
                data = await posTicketBonusRepoEs.GetList(mallId, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus, pageIndex, pageSize);
            }
            else
            {
                data = await posTicketBonusRepo.GetTupleList(mallId, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isAssignOrIntervene, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus, pageIndex, pageSize);
            }
            var posTicketBonusList = data.Item1;
            var count = (int)data.Item2;

            //var posTicketBonusList = await posTicketBonusRepo.GetList(mallID: mallId, cardno: cardno, mobile: mobile, applytimeStart: applytimestart, applytimeEnd: applytimeend, tradetimestart: tradetimestart, tradetimeend: tradetimeend, approvedtimestart: approvedtimestart, approvedtimeend: approvedtimeend, status: status, verifyErrCode: verifyErrCode, pageIndex: pageIndex, pageSize: pageSize);
            //long count = await posTicketBonusRepo.GetCount(mallId, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.PosTicketBonusList = posTicketBonusList;
            ViewBag.pager = pager;
            ///获取AI小票审核配置
            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(mallId.Value);
            if (rvConfig != null)
            {
                //营销中心授权&&不是众包审核==抽样复审
                if (rvConfig.IsAppStoreGranted && !rvConfig.IsMallcooOutSource)
                {
                    ViewBag.IsReceiptSampleReVerify = 1;
                    //抽样复审工单
                    if (posTicketBonusList?.Count > 0)
                    {
                        var posIDList = posTicketBonusList.Select(t => t.ID).ToList();
                        var mRSRRRecordList = await mallReceiptSampleReVerifyRecordRepo.GetListAsync(t => posIDList.Contains(t.RefID));
                        ViewBag.MallReceiptSampleReVerifyRecordList = mRSRRRecordList;
                    }
                }

                //营销中心授权
                ViewBag.IsAppStoreGranted = rvConfig.IsAppStoreGranted ? 1 : 0;

                if (rvConfig.IsMallcooOutSource)
                {
                    ViewBag.IsMallcooOutSource = 1;
                }
            }

            //var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId.Value);
            //if (mallConfig != null && mallConfig.IsOpenInvoiceDiscern && mallConfig.IsMallcooOutSource)
            //{
            //    ViewBag.IsMallcooOutSource = 1;
            //}

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            return View();
        }


        /// <summary>
        /// 导出拍照积分列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.PosTicketBonusListExcel)]
        public async Task<JsonResult> ExportPosTicketBonusByCondition(long? mallId, string cardno, string mobile, DateTime? applytimestart, DateTime? applytimeend, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, string approver, bool? isAssignOrIntervene, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, int exportCount = 200000)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }

            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_PosTicketBonus"]);
            long count = 0;
            if (openEs)
            {
                var data = await posTicketBonusRepoEs.GetListExport(mallId, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus, 1, null);
                count = data.Item2;
            }
            else
            {
                count = await posTicketBonusRepo.GetCount(mallId, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isAssignOrIntervene, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus);
            }
            if (count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
            if (count > 5000000)
            {
                return JsonResult(new { success = false, mess = "当前导出数据量过大，请联系客户经理协助导出。" });
            }
            SearchPosTicketBonusViewModel vm = new SearchPosTicketBonusViewModel
            {
                MallID = mallId.Value,
                CardNo = cardno,
                Mobile = mobile,
                ApplyTimeStart = applytimestart,
                ApplyTimeEnd = applytimeend,
                TradeTimeStart = tradetimestart,
                TradeTimeEnd = tradetimeend,
                ApprovedTimeStart = approvedtimestart,
                ApprovedTimeEnd = approvedtimeend,
                Status = status,
                Approver = approver,
                IsAssignOrIntervene = isAssignOrIntervene,
                IsInvoiceAutomaticPass = isInvoiceAutomaticPass,
                ReceiptActionStatus = receiptActionStatus,
                ReceiptSampleReVerifyStatus = receiptSampleReVerifyStatus,
                VerifyErrCode = verifyErrCode,
                Count=count
            };
            var searchModelJson = JsonConvert.SerializeObject(vm);
            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = mallId.Value;
            exportexcel.ExportExcelType = ExportExcelType.PosTicketBonusList;
            exportexcel.FilterExp = searchModelJson;
            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);

            //异步导出任务表
            var taskEntuty = new Entity.Task.MpExportBusTask()
            {
                MallID = mallId.Value,
                BusinessType = 5,
                FilterExp = searchModelJson,
                MpUserID = Identity.CMSUser.ID,
                ExportExcelID = exportexcel.ID,
                ExportCount = exportCount
            };

            await mpExportBusTaskRepo.InsertAsync(taskEntuty);
            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
        }


        /// <summary>
        /// 小票拍照积分编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> PosTicketBonusEdit(long? id, long mallID)
        {

            if (mallID <= 0)
            {
                mallID = Identity.MallID;
            }
            PosTicketBonus posTicketBonus = null;
            PosTicketBonus posTicketBonusNext = null;
            bool hasNext = true;
            long nextID = 0;
            bool isMCOutSource = false;
            //获取AI小票审核配置
            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(mallID);
            if (rvConfig != null && rvConfig.IsMallcooOutSource)
            {
                isMCOutSource = true;
            }
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                ViewBag.IsOpenInvoiceDiscern = 1;
            }
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID);
            //if (mallConfig != null && mallConfig.IsOpenInvoiceDiscern && mallConfig.IsMallcooOutSource)
            //{
            //    isMCOutSource = true;
            //}
            //获取高级配置
            var advanceConfig = await advanceConfigRepo.GetAsync(x => x.MallID == mallID);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                ViewBag.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                ViewBag.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            var currentuser = "";
            if (!id.HasValue)//选取一条
            {
                posTicketBonus = await posTicketBonusRepo.GetDefaultOne(mallID, isMCOutSource: isMCOutSource);
                if (posTicketBonus == null)
                {
                    hasNext = false;
                }
                else
                {
                    nextID = posTicketBonus.ID;
                }
            }
            else//编辑
            {
                posTicketBonus = await posTicketBonusRepo.GetAsync(id.Value);
                //拍照积分单为众包审核&&审核动作为空时(无审核条件)
                if (isMCOutSource && posTicketBonus != null && posTicketBonus.IsMcOutSource && posTicketBonus.RVApprovedActionRole == 0)
                {
                    ///重定向到拍照积分详情页面
                    return Redirect(WebConfig.SiteDomain_Current + "/Pos/PosTicketBonusDetail/" + posTicketBonus.ID + "?mallID=" + posTicketBonus.MallID);
                    //return View("Pos/PosTicketBonusDetail",new { id=posTicketBonus.ID,mallID=posTicketBonus.MallID });
                }

                if (posTicketBonus != null)
                {
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(posTicketBonus.MallID, Identity.CMSUser))
                    {
                        //return Json(new { success = false, err = "没有权限" });
                        return Util.CommonBLL.GotoError(1, "无权限", mallID.ToString());
                    }
                    currentuser = posTicketBonus.Approver;
                    posTicketBonusNext = await posTicketBonusRepo.GetDefaultOne(mallID, posTicketBonus.CreateTime, posTicketBonus.ID, isMCOutSource);
                    if (posTicketBonusNext == null)
                    {
                        hasNext = false;
                    }
                    else
                    {
                        nextID = posTicketBonusNext.ID;
                    }

                    //如果拍照积分积分已经录入了外币汇率，则以此为准
                    if (posTicketBonus != null && posTicketBonus.ExchangeRateItems != null && posTicketBonus.ExchangeRateItems.Count() > 0)
                    {
                        ViewBag.ExchangeRateItems = posTicketBonus.ExchangeRateItems;
                    }

                }
                else
                {
                    hasNext = false;
                }

                var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.MallID == mallID && t.RefID == id.Value && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (rdResult != null && rdResult.ID > 0 && rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
                {
                    var tradeObj = rdResult.OcrDataList.FirstOrDefault(t => t.Key == "shop");
                    if (tradeObj != null && (!string.IsNullOrWhiteSpace(tradeObj.Value) || !string.IsNullOrWhiteSpace(tradeObj.RefID) || !string.IsNullOrWhiteSpace(tradeObj.Code)))
                    {
                        var shopList = await shopRepo.GetShopListByCondition(mallID, tradeObj.RefID, tradeObj.Code, tradeObj.Value);
                        if (shopList != null && shopList.Count > 0)
                        {
                            ViewBag.orcShop = shopList[0];
                        }
                    }
                }
                ViewBag.ReceiptDiscernResult = rdResult;
            }

            //获取会员信息

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == posTicketBonus.MallID && t.UID == posTicketBonus.UID && t.IsBindUser == true && t.Status == Status.Normal);
            if (mallcard != null)
            {
                posTicketBonus.CardNo = mallcard.CardNo;
                posTicketBonus.Mobile = mallcard.Mobile;
            }
            ViewBag.PosTicketBonus = posTicketBonus;
            ViewBag.HasNext = hasNext;
            ViewBag.NextID = nextID;

            ViewBag.mallcard = mallcard;

            if (mallConfig != null && mallConfig.PosTicketBonusDataList != null && mallConfig.PosTicketBonusDataList.Count > 0)
            {
                var Additional1 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加1");
                var Additional2 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加2");
                if (Additional1 != null && Additional1.IsShow)
                {
                    ViewBag.Additional1IsShow = 1;
                    ViewBag.ShowName1 = Additional1.ShowName;
                }
                if (Additional2 != null && Additional2.IsShow)
                {
                    ViewBag.Additional2IsShow = 1;
                    ViewBag.ShowName2 = Additional2.ShowName;
                }
            }

            var qrlist = await quickReplyRepo.GetListAsync(x => x.MallID == mallID && x.IsDel == false, null, t => t.ID, SortType.Descending);
            ViewBag.qrlist = qrlist;

            ViewBag.currentuser = !string.IsNullOrEmpty(currentuser) ? currentuser : Identity.CMSUser.Name;

            if (mallConfig != null && posTicketBonus != null && posTicketBonus.ShopID.HasValue && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Contains(posTicketBonus.ShopID.Value))
            {
                ViewBag.IsNotBonusShop = 1;
            }
            //强单号商户判断
            if (mallConfig != null && posTicketBonus != null && posTicketBonus.ShopID.HasValue && mallConfig.StrongSerialNumberShopList != null && mallConfig.StrongSerialNumberShopList.Contains(posTicketBonus.ShopID.Value))
            {
                ViewBag.IsStrongSerialNumberShop = 1;
            }

            //消费金额提醒值
            ViewBag.ConsumeAmountRemind = mallConfig == null ? 0 : mallConfig.ConsumeAmountRemind;

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;
            return View();
        }

        /// <summary>
        /// 小票拍照积分详情
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> PosTicketBonusDetail(long? id, long mallID)
        {
            if (mallID <= 0)
            {
                mallID = Identity.MallID;
            }

            //获取高级配置
            var advanceConfig = await advanceConfigRepo.GetAsync(x => x.MallID == mallID);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                ViewBag.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                ViewBag.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            PosTicketBonus posTicketBonus = null;
            if (id.HasValue)//选取一条
            {
                posTicketBonus = await posTicketBonusRepo.GetAsync(id.Value);
                var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.MallID == mallID && t.RefID == id.Value && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                ViewBag.ReceiptDiscernResult = rdResult;

                //如果客服台积分已经录入了外币汇率，则以此为准
                if (posTicketBonus != null && posTicketBonus.ExchangeRateItems != null && posTicketBonus.ExchangeRateItems.Count() > 0)
                {
                    ViewBag.ExchangeRateItems = posTicketBonus.ExchangeRateItems;
                }
            }

            //获取会员信息
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == posTicketBonus.MallID && t.UID == posTicketBonus.UID && t.IsBindUser == true && t.Status == Status.Normal);

            if (mallcard != null)
            {
                posTicketBonus.CardNo = mallcard.CardNo;
                posTicketBonus.Mobile = mallcard.Mobile;
            }

            ViewBag.PosTicketBonus = posTicketBonus;
            ViewBag.mallcard = mallcard;

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == posTicketBonus.MallID);

            if (mallConfig != null && mallConfig.PosTicketBonusDataList != null && mallConfig.PosTicketBonusDataList.Count > 0)
            {
                var Additional1 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加1");

                var Additional2 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加2");

                if (Additional1 != null && Additional1.IsShow)
                {
                    ViewBag.Additional1IsShow = 1;
                    ViewBag.ShowName1 = Additional1.ShowName;
                }

                if (Additional2 != null && Additional2.IsShow)
                {
                    ViewBag.Additional2IsShow = 1;
                    ViewBag.ShowName2 = Additional2.ShowName;
                }
            }

            //ViewBag.currentuser = "猫酷";
            ///获取AI小票审核配置
            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(mallID);
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                ViewBag.IsOpenInvoiceDiscern = 1;
            }

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            return View();

        }
        /// <summary>
        /// 小票拍照积分编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> DoPosTicketBonusEdit(string op, string postData)
        {
            var flag = false;
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<PosTicketBonus>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    //if (string.IsNullOrWhiteSpace(model.CardNo))
                    //{
                    //    return Json(new { success = flag, err = "该会员卡不存在" });
                    //}
                    //var card = await mallCardRepo.GetByCardNoOrMobile(model.MallID, model.CardNo, model.Mobile);
                    //if (card == null)
                    //{
                    //    return Json(new { success = flag, err = "该会员卡不存在" });
                    //}
                    //调用代理
                    var entity = await posTicketBonusRepo.GetAsync(x => x.ID == model.ID);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    if (entity != null && entity.DelStatus == Status.Deleted)
                    {
                        return Json(new { success = flag, err = "已被用户撤销，请审核下一个" });
                    }
                    //if (entity != null && entity.Status != PosTicketBonusStatus.WaitApprove)
                    //{
                    //    return Json(new { success = flag, err = "已审核，请勿重复提交" });
                    //}
                    //if (op == "1" && entity !=null && model.TradeTime.HasValue && entity.CreateTime<model.TradeTime.Value)
                    //{
                    //    return Json(new { success = flag, err = "消费时间不能大于提交时间" });
                    //}
                    if (op == "1" && entity != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                    {
                        return Json(new { success = flag, err = "消费时间不能大于当前时间" });
                    }

                    entity.BonusAction = BonusAction.Cost;

                    if (op != "0")
                    {
                        IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                        var card = await userAgent.GetMallCard(mallID: model.MallID, userID: model.UID);

                        if (card == null)
                        {
                            return Json(new { success = flag, err = "该会员卡不存在(调用代理)" });
                        }
                        entity.UID = card.UID;
                        entity.CardNo = card.CardNo;
                        entity.Mobile = card.Mobile;
                    }

                    entity.TradeTime = model.TradeTime;
                    entity.Amount = model.Amount;
                    entity.ShopID = model.ShopID;
                    entity.ShopName = model.ShopName;
                    entity.SerialNo = model.SerialNo;
                    entity.DeviceID = model.DeviceID;
                    entity.Desc = model.Desc;
                    entity.OpDesc = model.OpDesc;
                    entity.Reason = model.Reason;
                    entity.PayType = model.PayType;
                    entity.OrderTotalAmount = model.OrderTotalAmount;
                    entity.PromotionTotalAmount = model.PromotionTotalAmount;
                    entity.ConsumePayList = model.ConsumePayList;
                    entity.ConsumePromotionList = model.ConsumePromotionList;

                   
                    if (entity != null)
                    {
                        if (op == "1")//审核通过
                        {
                            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == model.MallID);
                            int day = 7;
                            if (mallconfig != null)
                            {
                                day = mallconfig.ConsumeDay;
                            }

                            //获取高级配置
                            var advanceConfig = await advanceConfigRepo.GetAsync(x => x.MallID == model.MallID);
                            List<ExchangeRateItem> exchangeRateItems = new List<ExchangeRateItem>();
                            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
                            {
                                exchangeRateItems = advanceConfig.ExchangeRateItems;
                            }

                            entity.Currency = model.Currency;
                            entity.CurrencyAmount = model.CurrencyAmount;
                            entity.ExchangeRateItems = entity.ExchangeRateItems != null && entity.ExchangeRateItems.Count() > 0 ? entity.ExchangeRateItems : exchangeRateItems;

                            //if (mallconfig != null && entity.ShopID.HasValue && mallconfig.NotPosTicketBonusShopList != null && mallconfig.NotPosTicketBonusShopList.Contains(entity.ShopID.Value))
                            //{
                            //    return Json(new { success = flag, err = "该商户不参与拍照积分" });
                            //}

                            if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < entity.CreateTime)
                            {
                                return Json(new { success = flag, err = "提交时间超出消费时间" + day + "天，审核失败！" });
                            }

                            var posUpdate = PosTicketBonusRepo.Update.Set(t => t.UID, entity.UID)
                                    .Set(t => t.UserName, entity.UserName)
                                    .Set(t => t.CardNo, entity.CardNo)
                                    .Set(t => t.Mobile, entity.Mobile)
                                    .Set(t => t.TradeTime, entity.TradeTime)
                                    .Set(t => t.Amount, entity.Amount)
                                    .Set(t => t.ShopID, entity.ShopID)
                                    .Set(t => t.ShopName, entity.ShopName)
                                    .Set(t => t.SerialNo, entity.SerialNo)
                                    .Set(t => t.DeviceID, entity.DeviceID)
                                    .Set(t => t.Desc, entity.Desc)
                                    .Set(t => t.OpDesc, entity.OpDesc)
                                    .Set(t => t.PayType, entity.PayType)
                                    .Set(t => t.OrderTotalAmount, entity.OrderTotalAmount)
                                    .Set(t => t.PromotionTotalAmount, entity.PromotionTotalAmount)
                                    .Set(t => t.ConsumePayList, entity.ConsumePayList)
                                    .Set(t => t.ConsumePromotionList, entity.ConsumePromotionList)
                                    .Set(t => t.Reason, entity.Reason)
                                    .Set(t => t.ApprovedTime, DateTime.Now)
                                    .Set(t => t.ApproverID, Identity.CMSUser.ID)
                                    .Set(t => t.Approver, Identity.CMSUser.Name)
                                    .Set(t => t.UpdateTime, DateTime.Now)
                                    .Set(t => t.Currency, entity.Currency)
                                    .Set(t => t.CurrencyAmount, entity.CurrencyAmount)
                                    .Set(t => t.ExchangeRateItems, entity.ExchangeRateItems)

                                    ;

                            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == model.ID && (x.Status == PosTicketBonusStatus.WaitApprove || x.Status == PosTicketBonusStatus.Fail), posUpdate);
                            if (posTicketBonus == null)
                            {
                                return Json(new { success = flag, err = "该小票已被审核！" });
                            }

                            //Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                            //{
                            //    MallID = model.MallID,
                            //    ShopID = model.ShopID ?? model.ShopID.Value,
                            //    Amount = model.Amount,
                            //    TradeSerialNo = model.SerialNo,
                            //    TradeTime = model.TradeTime.Value,
                            //    UserID = entity.UID,
                            //    DeviceID = model.DeviceID,
                            //    Channel = 4,
                            //    BonusChannel = ConsBonusOrigin.PhotoBonus,
                            //    IsComplate = true,
                            //    OpreateUserID = Identity.CMSUser.ID,
                            //    OpreateUserName = Identity.CMSUser.Name,
                            //    RefID = entity.ID.ToString(),
                            //    Desc = entity.Desc,
                            //    PayType = entity.PayType
                            //};

                            Mc.Consume.Service.ContractModel.ConsumeRequestV2 request = new Consume.Service.ContractModel.ConsumeRequestV2()
                            {
                                MallID = model.MallID,
                                //ShopID = model.ShopID ?? model.ShopID.Value,
                                ShopID = model.ShopID ?? 0,
                                PayAmount = model.Amount,
                                TradeSerialNo = model.SerialNo,
                                TradeTime = model.TradeTime.Value,
                                UserID = entity.UID,
                                DeviceID = model.DeviceID,
                                Channel = 4,
                                BonusChannel = ConsBonusOrigin.PhotoBonus,
                                IsComplate = true,
                                OpreateUserID = Identity.CMSUser.ID,
                                OpreateUserName = Identity.CMSUser.Name,
                                RefID = entity.ID.ToString(),
                                Desc = entity.Desc,
                                PayType = entity.PayType,
                                TotalAmount = entity.OrderTotalAmount,
                                PromotionAmount = entity.PromotionTotalAmount,
                                ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(entity.ConsumePayList),
                                ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(entity.ConsumePromotionList),
                                BusinessSourceID = 204,

                                Currency = entity.Currency,
                                CurrencyAmount = entity.CurrencyAmount,
                                ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.Consume.Service.ContractModel.ExchangeRateItem>>(entity.ExchangeRateItems)
                            };

                            if (entity.PosTicketPhotoList?.Count > 0)
                            {
                                request.ConsumePhotoList = new List<string>();
                                foreach (var posPhoto in entity.PosTicketPhotoList)
                                {
                                    request.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                                }
                            }
                            Consume.Service.ContractModel.ConsumeResponse response = null;
                            bool isTimeoutErr = false;
                            try
                            {
                                response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);

                                if (mallconfig != null && mallconfig.IsOpenInvoiceDiscern && !posTicketBonus.IsBackInterface && !string.IsNullOrWhiteSpace(posTicketBonus.ReceiptSerialNo))
                                {
                                    var eventbt = await eventBusTaskRepo.GetAsync(t => t.MallID == posTicketBonus.MallID && t.RefID == posTicketBonus.ID && t.BusinessType == 5);
                                    if (eventbt == null)
                                    {
                                        var mallRule = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == posTicketBonus.MallID);
                                        if (mallRule == null || (mallRule != null && mallRule.DiscernServiceType != DiscernServiceType.SelfDevelopAI))
                                        {
                                            //写入异步任务 (小票识别人工审核结果回传任务)
                                            await eventBusTaskRepo.InsertAsync(new Entity.Task.EventBusTask()
                                            {
                                                RefID = posTicketBonus.ID,
                                                MallID = posTicketBonus.MallID,
                                                BusinessType = 5,
                                                BusinessChannel = 1
                                            });
                                        }
                                        //写入自研小票识别明细任务
                                        if (mallRule != null && (mallRule.DiscernServiceType == DiscernServiceType.SelfDevelopAI || mallRule.DiscernServiceType == DiscernServiceType.ThirdPartAndSelfDevelopAI))
                                        {
                                            await _OCRTemplateBusiness.InsertOcrDiscernResultDetail(posTicketBonus.ID);
                                        }
                                    }
                                    else if (eventbt.ProcessState == ProcessState.Fail)
                                    {
                                        await eventBusTaskRepo.UpdateOneAsync(t => t.ID == eventbt.ID, EventBusTaskRepo.Update.Set("ProcessState", ProcessState.NotProcess).Set("UpdateTime", DateTime.Now).Set("ErrMessage", "").Set("RunNumber", 0).Set("RunTime", DateTime.Now));
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                isTimeoutErr = true;
                            }
                            if (isTimeoutErr || (response != null && response.Code == 1))
                            {
                                //成功
                                flag = true;
                                return Json(new { success = flag, code = response.Code });
                            }
                            else
                            {
                                if (response != null)
                                {
                                    if (response.Code == 1001)
                                    {
                                        return Json(new { success = false, err = "该小票已积过分，不能重复积分" });
                                    }
                                    else
                                    {
                                        return Json(new { success = false, err = "积分操作失败，" + response.Message });
                                    }
                                }
                            }
                        }
                        else if (op == "0")//驳回
                        {
                            flag = true;
                            entity.ApprovedTime = DateTime.Now;
                            entity.ApproverID = Identity.CMSUser.ID;
                            entity.Approver = Identity.CMSUser.Name;
                            entity.Status = PosTicketBonusStatus.Reject;
                            entity.VerifyTime = null;
                            entity.VerifyMsg = "";
                            entity.UpdateTime = DateTime.Now;

                            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == model.ID && (x.Status == PosTicketBonusStatus.WaitApprove || x.Status == PosTicketBonusStatus.Fail), entity);
                            if (posTicketBonus == null)
                            {
                                return Json(new { success = false, err = "该小票已被审核！" });
                            }

                            var mallRule = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == posTicketBonus.MallID);
                            //写入自研小票识别明细任务
                            if (mallRule != null && (mallRule.DiscernServiceType == DiscernServiceType.SelfDevelopAI || mallRule.DiscernServiceType == DiscernServiceType.ThirdPartAndSelfDevelopAI))
                            {
                                await _OCRTemplateBusiness.InsertOcrDiscernResultDetail(posTicketBonus.ID);
                            }

                            #region 消息中心推送1.0
                            try
                            {
                                //发消息
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("auditFailReason", entity.Reason);
                                parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                TemplateMessage templateMessage = new TemplateMessage()
                                {
                                    BusinessModuleId = "point",
                                    BusinessNodeId = "pointcheckfail",
                                    MallId = (int)model.MallID,
                                    Parameters = parameters,
                                    UserId = entity.UID
                                };
                                //推送消息
                                TemplateMessageService.Instance.SendAsync(templateMessage);
                            }
                            catch (Exception ex)
                            {
                            }
                            #endregion
                            #region 消息中心推送2.0
                            try
                            {
                                //发消息
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("auditFailReason", entity.Reason);
                                parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                {
                                    Module = "point",
                                    Event = "pointcheckfail",
                                    MallId = entity.MallID,
                                    Parameters = parameters,
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = entity.UID }
                                };
                                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                            return Json(new { success = flag });
                        }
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
        /// 小票拍照积分重试
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> DoPosTicketBonusReSubmit(long id, long mallID)
        {
            try
            {
                //调用代理
                var entity = await posTicketBonusRepo.GetAsync(x => x.ID == id && x.MallID == mallID);
                if (entity != null)
                {
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    if (entity.DelStatus == Status.Deleted)
                    {
                        return Json(new { success = false, err = "已被用户撤销，请审核下一个" });
                    }

                    if (entity.TradeTime.HasValue && DateTime.Now < entity.TradeTime.Value)
                    {
                        return Json(new { success = false, err = "消费时间不能大于当前时间" });
                    }

                    var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == entity.MallID);
                    int day = 7;
                    if (mallconfig != null)
                    {
                        day = mallconfig.ConsumeDay;
                    }

                    //if (mallconfig != null && entity.ShopID.HasValue && mallconfig.NotPosTicketBonusShopList != null && mallconfig.NotPosTicketBonusShopList.Contains(entity.ShopID.Value))
                    //{
                    //    return Json(new { success = false, err = "该商户不参与拍照积分" });
                    //}

                    if (entity.TradeTime.HasValue && entity.TradeTime.Value.AddDays(day) < entity.CreateTime)
                    {
                        return Json(new { success = false, err = "提交时间超出消费时间" + day + "天，审核失败！" });
                    }

                    //Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                    //{
                    //    MallID = entity.MallID,
                    //    ShopID = entity.ShopID ?? entity.ShopID.Value,
                    //    Amount = entity.Amount,
                    //    TradeSerialNo = entity.SerialNo,
                    //    TradeTime = entity.TradeTime.Value,
                    //    UserID = entity.UID,
                    //    DeviceID = entity.DeviceID,
                    //    Channel = 4,
                    //    BonusChannel = ConsBonusOrigin.PhotoBonus,
                    //    IsComplate = true,
                    //    OpreateUserID = Identity.CMSUser.ID,
                    //    OpreateUserName = Identity.CMSUser.Name,
                    //    RefID = entity.ID.ToString(),
                    //    PayType = entity.PayType
                    //};
                    Mc.Consume.Service.ContractModel.ConsumeRequestV2 request = new Consume.Service.ContractModel.ConsumeRequestV2()
                    {
                        MallID = entity.MallID,
                        ShopID = entity.ShopID ?? entity.ShopID.Value,
                        PayAmount = entity.Amount,
                        TradeSerialNo = entity.SerialNo,
                        TradeTime = entity.TradeTime.Value,
                        UserID = entity.UID,
                        DeviceID = entity.DeviceID,
                        Channel = 4,
                        BonusChannel = ConsBonusOrigin.PhotoBonus,
                        IsComplate = true,
                        OpreateUserID = Identity.CMSUser.ID,
                        OpreateUserName = Identity.CMSUser.Name,
                        RefID = entity.ID.ToString(),
                        Desc = entity.Desc,
                        PayType = entity.PayType,
                        TotalAmount = entity.OrderTotalAmount,
                        PromotionAmount = entity.PromotionTotalAmount,
                        ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(entity.ConsumePayList),
                        ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(entity.ConsumePromotionList),
                        BusinessSourceID = 204,

                        Currency = entity.Currency,
                        CurrencyAmount = entity.CurrencyAmount,
                        ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.Consume.Service.ContractModel.ExchangeRateItem>>(entity.ExchangeRateItems)
                    };

                    if (entity.PosTicketPhotoList?.Count > 0)
                    {
                        request.ConsumePhotoList = new List<string>();
                        foreach (var posPhoto in entity.PosTicketPhotoList)
                        {
                            request.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                        }
                    }

                    var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);
                    if (response.Code == 1)
                    {
                        await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, Identity.CMSUser.ID).Set(t => t.Approver, Identity.CMSUser.Name));
                    }
                    else
                    {
                        if (response.Code == 1001)
                        {
                            return Json(new { success = false, err = "该小票已积过分，不能重复积分" });
                        }
                        else if (response.Code == 3 || response.Code == 8)
                        {
                            await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject).Set(t => t.Reason, response.Message).Set(t => t.VerifyErrCode, 0).Set(t => t.VerifyMsg, "").Set(t => t.VerifyTime, null).Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, Identity.CMSUser.ID).Set(t => t.Approver, Identity.CMSUser.Name));
                            return Json(new { success = true, data = new { type = 2, Reason = response.Message, Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
                        }
                        else
                        {
                            return Json(new { success = false, err = "积分操作失败，" + response.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true, data = new { type = 1, Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
        }

        /// <summary>
        /// 小票拍照积分重试
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> DoPosTicketBonusBatchReSubmit(List<int> idList, long mallID)
        {
            int isSuccessNumber = 0;
            int isErrNumber = 0;
            try
            {
                if (idList != null && idList.Count > 0)
                {
                    foreach (var item in idList)
                    {
                        //调用代理
                        var entity = await posTicketBonusRepo.GetAsync(x => x.ID == item && x.MallID == mallID);
                        if (entity != null)
                        {
                            if (entity.DelStatus == Status.Deleted)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "已被用户撤销，请审核下一个" });
                            }

                            if (entity.TradeTime.HasValue && DateTime.Now < entity.TradeTime.Value)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "消费时间不能大于当前时间" });
                            }

                            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == entity.MallID);
                            int day = 7;
                            if (mallconfig != null)
                            {
                                day = mallconfig.ConsumeDay;
                            }

                            //if (mallconfig != null && entity.ShopID.HasValue && mallconfig.NotPosTicketBonusShopList != null && mallconfig.NotPosTicketBonusShopList.Contains(entity.ShopID.Value))
                            //{
                            //    isErrNumber = isErrNumber + 1;
                            //    continue;
                            //    //return Json(new { success = false, err = "该商户不参与拍照积分" });
                            //}

                            if (entity.TradeTime.HasValue && entity.TradeTime.Value.AddDays(day) < entity.CreateTime)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "提交时间超出消费时间" + day + "天，审核失败！" });
                            }

                            //Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                            //{
                            //    MallID = entity.MallID,
                            //    ShopID = entity.ShopID ?? entity.ShopID.Value,
                            //    Amount = entity.Amount,
                            //    TradeSerialNo = entity.SerialNo,
                            //    TradeTime = entity.TradeTime.Value,
                            //    UserID = entity.UID,
                            //    DeviceID = entity.DeviceID,
                            //    Channel = 4,
                            //    BonusChannel = ConsBonusOrigin.PhotoBonus,
                            //    IsComplate = true,
                            //    OpreateUserID = Identity.CMSUser.ID,
                            //    OpreateUserName = Identity.CMSUser.Name,
                            //    RefID = entity.ID.ToString(),
                            //    PayType = entity.PayType
                            //};

                            Mc.Consume.Service.ContractModel.ConsumeRequestV2 request = new Consume.Service.ContractModel.ConsumeRequestV2()
                            {
                                MallID = entity.MallID,
                                ShopID = entity.ShopID ?? entity.ShopID.Value,
                                PayAmount = entity.Amount,
                                TradeSerialNo = entity.SerialNo,
                                TradeTime = entity.TradeTime.Value,
                                UserID = entity.UID,
                                DeviceID = entity.DeviceID,
                                Channel = 4,
                                BonusChannel = ConsBonusOrigin.PhotoBonus,
                                IsComplate = true,
                                OpreateUserID = Identity.CMSUser.ID,
                                OpreateUserName = Identity.CMSUser.Name,
                                RefID = entity.ID.ToString(),
                                Desc = entity.Desc,
                                PayType = entity.PayType,
                                TotalAmount = entity.OrderTotalAmount,
                                PromotionAmount = entity.PromotionTotalAmount,
                                ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(entity.ConsumePayList),
                                ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(entity.ConsumePromotionList),
                                BusinessSourceID = 204,

                                Currency = entity.Currency,
                                CurrencyAmount = entity.CurrencyAmount,
                                ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.Consume.Service.ContractModel.ExchangeRateItem>>(entity.ExchangeRateItems)
                            };

                            if (entity.PosTicketPhotoList?.Count > 0)
                            {
                                request.ConsumePhotoList = new List<string>();
                                foreach (var posPhoto in entity.PosTicketPhotoList)
                                {
                                    request.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                                }
                            }

                            var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);
                            if (response.Code == 1)
                            {
                                isSuccessNumber = isSuccessNumber + 1;
                                await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, Identity.CMSUser.ID).Set(t => t.Approver, Identity.CMSUser.Name));
                            }
                            else
                            {
                                if (response.Code == 1001)
                                {
                                    isErrNumber = isErrNumber + 1;
                                    //return Json(new { success = false, err = "该小票已积过分，不能重复积分" });
                                }
                                else if (response.Code == 3 || response.Code == 8)
                                {
                                    await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject).Set(t => t.Reason, response.Message).Set(t => t.VerifyErrCode, 0).Set(t => t.VerifyMsg, "").Set(t => t.VerifyTime, null).Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, Identity.CMSUser.ID).Set(t => t.Approver, Identity.CMSUser.Name));
                                    isErrNumber = isErrNumber + 1;
                                    //return Json(new { success = true, data = new { type = 2, Reason = response.Message, Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
                                }
                                else
                                {
                                    isErrNumber = isErrNumber + 1;
                                    //return Json(new { success = false, err = "积分操作失败，" + response.Message });
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            if (idList != null && idList.Count > 0)
            {
                if (isSuccessNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 1 } });
                }
                else if (isErrNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 2 } });
                }
                else
                {
                    return Json(new { success = true, data = new { type = 3, isSuccessNumber = isSuccessNumber, isErrNumber = isErrNumber } });
                }

            }
            return Json(new { success = true, data = new { type = 1 } });
        }

        /// <summary>
        /// 猫酷众包-拍照积分批量驳回
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> DoPosTicketBonusBatchRejectSubmit(List<int> idList, string reason, long mallID)
        {
            DateTime curTime = DateTime.Now;
            int isSuccessNumber = 0;
            int isErrNumber = 0;
            try
            {
                if (idList?.Count > 0)
                {
                    foreach (var item in idList)
                    {
                        //调用代理
                        var entity = await posTicketBonusRepo.GetAsync(x => x.ID == item && x.MallID == mallID);
                        if (entity != null)
                        {
                            if (entity.DelStatus == Status.Deleted)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "已被用户撤销，请审核下一个" });
                            }

                            if (entity.Status != PosTicketBonusStatus.Fail)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "已被用户撤销，请审核下一个" });
                            }

                            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == item,
                                 PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject)
                                 .Set(t => t.Reason, reason)
                                 .Set(t => t.VerifyTime, null)
                                 .Set(t => t.VerifyMsg, "")
                                 .Set(t => t.ApprovedTime, curTime)
                                 .Set(t => t.ApproverID, Identity.CMSUser.ID)
                                 .Set(t => t.Approver, Identity.CMSUser.Name));

                            if (posTicketBonus == null)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                            }

                            #region 消息中心推送1.0
                            try
                            {
                                //发消息
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("auditFailReason", posTicketBonus.Reason);
                                parameters.Add("applyTime", posTicketBonus.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                TemplateMessage templateMessage = new TemplateMessage()
                                {
                                    BusinessModuleId = "point",
                                    BusinessNodeId = "pointcheckfail",
                                    MallId = (int)posTicketBonus.MallID,
                                    Parameters = parameters,
                                    UserId = posTicketBonus.UID
                                };
                                //推送消息
                                TemplateMessageService.Instance.SendAsync(templateMessage);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                            #region 消息中心推送2.0
                            try
                            {
                                //发消息
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("auditFailReason", posTicketBonus.Reason);
                                parameters.Add("applyTime", posTicketBonus.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                {
                                    Module = "point",
                                    Event = "pointcheckfail",
                                    MallId = posTicketBonus.MallID,
                                    Parameters = parameters,
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = posTicketBonus.UID }
                                };
                                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                            }
                            catch (Exception ex)
                            {
                            }
                            #endregion

                            isSuccessNumber = isSuccessNumber + 1;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            if (idList != null && idList.Count > 0)
            {
                if (isSuccessNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 1 } });
                }
                else if (isErrNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 2 } });
                }
                else
                {
                    return Json(new { success = true, data = new { type = 3, isSuccessNumber = isSuccessNumber, isErrNumber = isErrNumber } });
                }

            }
            return Json(new { success = true, data = new { type = 1 } });
        }

        /// <summary>
        /// 操作备注等扩展字段的保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> DoPosTicketBonusExtSave(string postData, long mallID)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<PosTicketBonus>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                   
                    var entity = await posTicketBonusRepo.GetAsync(x => x.ID == model.ID && x.MallID== mallID);
                    if (entity == null || entity.DelStatus == Status.Deleted)
                    {
                        return Json(new { success = false, err = "数据不存在或已被删除，无法操作" });
                    }
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                  
                    var posUpdate = PosTicketBonusRepo.Update
                                    .Set(t => t.OpDesc, model.OpDesc)
                                    .Set(t => t.UpdateTime, DateTime.Now);

                    var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, posUpdate);
                    if (posTicketBonus == null)
                    {
                        return Json(new { success = false, err = "该小票不存在！" });
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });

        }


        #region 客服台积分
        /// <summary>
        /// 客服台积分列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusList)]
        public async Task<ActionResult> CsTicketBonusList(long? mallID)
        {
            //获取AI小票审核配置
            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(mallID.Value);
            //获取商场高级配置
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID.Value, includeFieldExp: t => new { t.IsOpenCsTicketBonusReceiptDiscern });
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern && mallConfig != null && mallConfig.IsOpenCsTicketBonusReceiptDiscern)
            {
                ViewBag.IsOpenCsTicketBonusReceiptDiscern = 1;
            }
            return View();
        }

        /// <summary>
        /// 客服台积分列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusList)]
        public async Task<ActionResult> CsTicketBonusListView(long? mallId, string cardno, string mobile, DateTime? applytimestart,
            DateTime? applytimeend, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern,
            int isOpenCsTicketBonusReceiptDiscern, Enum.PayType? payType, string consumePayListStr, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }

            List<Enum.PayType> consumePayList = null;
            if (!string.IsNullOrEmpty(consumePayListStr))
            {
                var tempList = consumePayListStr.Split(',').ToList();
                consumePayList = tempList.Select<string, Enum.PayType>(x => (Enum.PayType)System.Enum.Parse(typeof(Enum.PayType), x)).ToList();
            }

            Tuple<List<CsTicketBonus>, long> data = null;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_CsTicketBonus"]);

            //R2024060525262：如果不带任何参数，则直接查库；如果带了参数，则走ES查询
            if (openEs)
            {
                /*if (string.IsNullOrEmpty(cardno) && string.IsNullOrEmpty(mobile) && !applytimestart.HasValue && !applytimeend.HasValue && !status.HasValue && !verifyErrCode.HasValue
                    && !isAIReceiptDiscern.HasValue && !payType.HasValue && (consumePayList == null || consumePayList.Count <= 0))
                {
                    openEs = false;
                }*/
                //fix-20250912: 当首页 且 默认参数(录入时间在31天以内) 查询时，需要实时性查库；否则走ES查询
                if(pageIndex==1)
                {
                    if(applytimestart.HasValue && applytimeend.HasValue && (applytimeend.Value - applytimestart.Value).TotalDays <= 7){
                        openEs = false;
                    }
                }
            }

            //int openEs = AppSettingsConfig.EsData_CsTicketBonus;
            if (openEs)
            {
                data = await csTicketBonusRepoEs.GetList(mallId, cardno, mobile, applytimestart, applytimeend, status, verifyErrCode, isAIReceiptDiscern, payType, consumePayList, pageIndex, pageSize);
            }
            else
            {
                data = await csTicketBonusRepo.GetTupleList(mallId, cardno, mobile, applytimestart, applytimeend, status, verifyErrCode, isAIReceiptDiscern, payType, consumePayList, pageIndex, pageSize);
            }
            var list = data.Item1;
            var count = (int)data.Item2;

            //var list = await csTicketBonusRepo.GetList(mallID: mallId, cardno: cardno, mobile: mobile, applytimeStart: applytimestart, applytimeEnd: applytimeend, status: status, verifyErrCode: verifyErrCode, pageIndex: pageIndex, pageSize: pageSize);
            //long count = await csTicketBonusRepo.GetCount(mallId, cardno, mobile, applytimestart, applytimeend, status, verifyErrCode);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            //是否开启客服台积分AI小票识别
            ViewBag.IsOpenCsTicketBonusReceiptDiscern = isOpenCsTicketBonusReceiptDiscern;

            return View();
        }
        /// <summary>
        /// 导出拍照积分列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.CsTicketBonusListExcel)]
        public async Task<JsonResult> ExportCsTicketBonusByCondition(long? mallId, string cardno, string mobile, DateTime? applytimestart, DateTime? applytimeend, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern, int isOpenCsTicketBonusReceiptDiscern, Enum.PayType? payType, string consumePayListStr, int exportCount = 200000)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            List<Enum.PayType> consumePayList = null;
            if (!string.IsNullOrEmpty(consumePayListStr))
            {
                var tempList = consumePayListStr.Split(',').ToList();
                consumePayList = tempList.Select<string, Enum.PayType>(x => (Enum.PayType)System.Enum.Parse(typeof(Enum.PayType), x)).ToList();
            }
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_CsTicketBonus"]);
            //int openEs = AppSettingsConfig.EsData_PosTicketBonus;
            long count = 0;
            if (openEs)
            {
                var data = await csTicketBonusRepoEs.GetListExport(mallId, cardno, mobile, applytimestart, applytimeend, status, verifyErrCode, isAIReceiptDiscern, payType, consumePayList, 1, null);
                count = data.Item2;
            }
            else
            {
                count = await csTicketBonusRepo.GetCount(mallId, cardno, mobile, applytimestart, applytimeend, status, verifyErrCode, isAIReceiptDiscern, payType, consumePayList);
            }
            if (count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
            if (count > 5000000)
            {
                return JsonResult(new { success = false, mess = "当前导出数据量过大，请联系客户经理协助导出。" });
            }
            if (count > 0)
            {
                SearchCsTicketBonusViewModel vm = new SearchCsTicketBonusViewModel
                {
                    MallID = mallId.Value,
                    CardNo = cardno,
                    Mobile = mobile,
                    ApplyTimeStart = applytimestart,
                    ApplyTimeEnd = applytimeend,
                    Status = status,
                    ConsumePayList = consumePayList,
                    IsAIReceiptDiscern = isAIReceiptDiscern,
                    IsOpenCsTicketBonusReceiptDiscern = isOpenCsTicketBonusReceiptDiscern,
                    PayType = payType,
                    VerifyErrCode = verifyErrCode,
                     Count=count
                };
                var searchModelJson = JsonConvert.SerializeObject(vm);
                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallId.Value;
                exportexcel.ExportExcelType = ExportExcelType.CsTicketBonusList;
                exportexcel.FilterExp = searchModelJson;
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                //异步导出任务表
                var taskEntuty = new Entity.Task.MpExportBusTask()
                {
                    MallID = mallId.Value,
                    BusinessType = 6,
                    FilterExp = searchModelJson,
                    MpUserID = Identity.CMSUser.ID,
                    ExportExcelID = exportexcel.ID,
                    ExportCount = exportCount
                };
                await mpExportBusTaskRepo.InsertAsync(taskEntuty);
                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

        }
        /// <summary>
        /// 客服台积分编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<ActionResult> CsTicketBonusEdit(long? id, long mallID)
        {
            //获取高级配置
            var advanceConfig = await advanceConfigRepo.GetAsync(x => x.MallID == mallID);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                ViewBag.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                ViewBag.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            var currentuser = "";
            if (id.HasValue)
            {
                var model = await csTicketBonusRepo.GetAsync(t => t.ID == id.Value && t.MallID == mallID);
                ViewBag.model = model;
                currentuser = model.Approver;

                //如果客服台积分已经录入了外币汇率，则以此为准
                if(model!=null && model.ExchangeRateItems!=null && model.ExchangeRateItems.Count() > 0)
                {
                    ViewBag.ExchangeRateItems = model.ExchangeRateItems;
                }
            }
            ViewBag.currentuser = !string.IsNullOrEmpty(currentuser) ? currentuser : Identity.CMSUser.Name;

            ViewBag.mallID = Identity.MallID;

            //获取AI小票审核配置
            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(mallID);
            //获取商场高级配置
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID, includeFieldExp: t => new { t.IsOpenCsTicketBonusReceiptDiscern, t.IsOpenGetUserBonusHistory, t.IsCsTicketBonusAboveAmountUploadImage, t.CsTicketBonusAboveAmount,t.ConsumeAmountRemind });
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern && mallConfig != null && mallConfig.IsOpenCsTicketBonusReceiptDiscern)
            {
                ViewBag.isOpenCsTicketBonusReceiptDiscern = 1;
            }

            if (mallConfig != null && mallConfig.IsOpenGetUserBonusHistory)
            {
                ViewBag.IsGetUserBonusHistory = 1;
            }

            if (mallConfig != null && mallConfig.IsCsTicketBonusAboveAmountUploadImage)
            {
                ViewBag.IsCsTicketBonusAboveAmountUploadImage = mallConfig.IsCsTicketBonusAboveAmountUploadImage;
                ViewBag.CsTicketBonusAboveAmount = mallConfig.CsTicketBonusAboveAmount;
            }

            //消费金额提醒值
            ViewBag.ConsumeAmountRemind = mallConfig == null ? 0 : mallConfig.ConsumeAmountRemind;

            return View();
        }

        /// <summary>
        /// 客服台积分详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<ActionResult> CsTicketBonusDetail(long? id, long mallID)
        {
            //获取高级配置
            var advanceConfig = await advanceConfigRepo.GetAsync(x => x.MallID == mallID);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                ViewBag.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                ViewBag.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            var currentuser = "";
            if (id.HasValue)
            {
                var model = await csTicketBonusRepo.GetAsync(t => t.ID == id.Value && t.MallID == mallID);
                ViewBag.model = model;
                currentuser = model.Approver;

                //如果客服台积分已经录入了外币汇率，则以此为准
                if (model != null && model.ExchangeRateItems != null && model.ExchangeRateItems.Count() > 0)
                {
                    ViewBag.ExchangeRateItems = model.ExchangeRateItems;
                }
            }
            ViewBag.currentuser = !string.IsNullOrEmpty(currentuser) ? currentuser : Identity.CMSUser.Name;

            ViewBag.mallID = Identity.MallID;

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]

        public async Task<ActionResult> DoCsTicketBonusEdit(long userID, long mallID, string cardNoMobile, string postData, string checkCode)
        {
            bool flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<CsTicketBonus>(postData, settings);

                    var mallCard = await mallCardRepo.GetByCardNoMobile(model.MallID, cardNoMobile);
                    //var model = JsonConvert.DeserializeObject<BonusHistoryUser>(postData, settings);
                    if (mallCard == null)
                    {
                        return Json(new { success = false, err = "该会员卡号/手机号不存在" });
                    }

                    IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                    var card = await userAgent.GetMallCard(mallID: model.MallID, userID: mallCard.UID);

                    if (card == null)
                    {
                        return Json(new { success = false, err = "该会员卡不存在" });
                    }
                    if (model != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                    {
                        return Json(new { success = flag, err = "消费时间不能大于当前时间" });
                    }

                    var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == model.MallID);
                    int day = 7;
                    if (mallconfig != null)
                    {
                        day = mallconfig.ConsumeDay;
                    }

                    //获取高级配置
                    var advanceConfig = await advanceConfigRepo.GetAsync(x => x.MallID == mallID);
                    List<ExchangeRateItem> exchangeRateItems = new List<ExchangeRateItem>();
                    if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
                    {
                        exchangeRateItems = advanceConfig.ExchangeRateItems;
                    }

                    #region 重复积分判断

                    //交易流水号不为空
                    //if (!string.IsNullOrWhiteSpace(model.SerialNo))
                    //{
                    //    long count = await csTicketBonusRepo.GetCountByMallId(model.MallID, model.ShopID, model.SerialNo);
                    //    if (count > 0)
                    //    {
                    //        return Json(new { success = false, err = "已积分，不能重复积分" });
                    //    }
                    //}
                    //else
                    //{
                    //    long count = await csTicketBonusRepo.GetCountByMallId(model.MallID, model.ShopID, amount: model.Amount, tradeTime: model.TradeTime);
                    //    if (count > 0)
                    //    {
                    //        return Json(new { success = false, err = "已积分，不能重复积分" });
                    //    }
                    //}
                    #endregion
                    CsTicketBonus csTicketBonus = null;
                    if (model.ID <= 0)
                    {
                        if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < DateTime.Now)
                        {
                            return Json(new { success = flag, err = "消费时间超出有效期" + day + "天，操作失败！" });
                        }

                        var csTicketBonusIncNo = await autoIncrementedRepo.GetIncValue(model.MallID, "CsTicketBonus", nameof(CsTicketBonus.CsTicketBonusIncNo));
                        model.CsTicketBonusIncNo = csTicketBonusIncNo;
                    }
                    else
                    {
                        csTicketBonus = await csTicketBonusRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                        if (csTicketBonus != null)
                        {
                            if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < csTicketBonus.CreateTime)
                            {
                                return Json(new { success = flag, err = "消费时间超出有效期" + day + "天，操作失败！" });
                            }

                            model.CsTicketBonusIncNo = csTicketBonus.CsTicketBonusIncNo;
                        }
                    }
                    
                    if (csTicketBonus != null && csTicketBonus.ExchangeRateItems != null && csTicketBonus.ExchangeRateItems.Count() > 0 ){
                        exchangeRateItems = csTicketBonus.ExchangeRateItems;
                    }
                    //Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                    //{
                    //    MallID = model.MallID,
                    //    ShopID = model.ShopID ?? model.ShopID.Value,
                    //    Amount = model.Amount,
                    //    TradeSerialNo = model.SerialNo,
                    //    TradeTime = model.TradeTime.Value,
                    //    UserID = card.UID,
                    //    DeviceID = model.DeviceID,
                    //    Channel = 4,
                    //    BonusChannel = ConsBonusOrigin.CRMRecord,
                    //    IsComplate = true,
                    //    OpreateUserID = Identity.CMSUser.ID,
                    //    OpreateUserName = Identity.CMSUser.Name,
                    //    RefID = model.CsTicketBonusIncNo.ToString(),
                    //    Desc = model.Desc,
                    //    PayType = model.PayType
                    //};

                    Mc.Consume.Service.ContractModel.ConsumeRequestV2 request = new Consume.Service.ContractModel.ConsumeRequestV2()
                    {
                        MallID = model.MallID,
                        ShopID = model.ShopID ?? model.ShopID.Value,
                        PayAmount = model.Amount,
                        TradeSerialNo = model.SerialNo,
                        TradeTime = model.TradeTime.Value,
                        UserID = card.UID,
                        DeviceID = model.DeviceID,
                        Channel = 4,
                        BonusChannel = ConsBonusOrigin.CRMRecord,
                        IsComplate = true,
                        OpreateUserID = Identity.CMSUser.ID,
                        OpreateUserName = Identity.CMSUser.Name,
                        RefID = model.CsTicketBonusIncNo.ToString(),
                        Desc = model.Desc,
                        PayType = model.PayType,
                        TotalAmount = model.OrderTotalAmount,
                        PromotionAmount = model.PromotionTotalAmount,
                        ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(model.ConsumePayList),
                        ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(model.ConsumePromotionList),
                        ConsumePhotoList = model.CsTicketPhotoList,
                        BusinessSourceID = 204,
                        
                        Currency=model.Currency,
                        CurrencyAmount=model.CurrencyAmount,
                        ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.Consume.Service.ContractModel.ExchangeRateItem>>(exchangeRateItems),
                    };

                    Consume.Service.ContractModel.ConsumeResponse response = null;
                    bool isTimeoutErr = false;
                    try
                    {
                        response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);
                    }
                    catch (Exception ex)
                    {
                        isTimeoutErr = true;
                    }
                    if (isTimeoutErr || (response != null && response.Code == 1))
                    {
                        if (model.ID > 0)
                        {
                            //var csTicketBonus = await csTicketBonusRepo.GetAsync(x => x.ID == model.ID);
                            if (csTicketBonus != null)
                            {
                                UpdateDefinition<CsTicketBonus> csUpdate = null;
                                if (isTimeoutErr)
                                {
                                    csUpdate = CsTicketBonusRepo.Update.Set(t => t.UID, card.UID)
                                    .Set(t => t.UserName, card.UserName)
                                    .Set(t => t.CardNo, card.CardNo)
                                    .Set(t => t.Mobile, card.Mobile)
                                    .Set(t => t.Amount, model.Amount)
                                    .Set(t => t.ShopID, model.ShopID)
                                    .Set(t => t.ShopName, model.ShopName)
                                    .Set(t => t.TradeTime, model.TradeTime)
                                    .Set(t => t.SerialNo, model.SerialNo)
                                    .Set(t => t.DeviceID, model.DeviceID)
                                    .Set(t => t.Desc, model.Desc)
                                    .Set(t => t.OpDesc, model.OpDesc)
                                    .Set(t => t.PayType, model.PayType)
                                    .Set(t => t.OrderTotalAmount, model.OrderTotalAmount)
                                    .Set(t => t.PromotionTotalAmount, model.PromotionTotalAmount)
                                    .Set(t => t.ConsumePayList, model.ConsumePayList)
                                    .Set(t => t.ConsumePromotionList, model.ConsumePromotionList)
                                    .Set(t => t.Status, PosTicketBonusStatus.Fail)
                                    .Set(t => t.VerifyErrCode, 7)
                                    .Set(t => t.ApprovedTime, DateTime.Now)
                                    .Set(t => t.ApproverID, Identity.CMSUser.ID)
                                    .Set(t => t.Approver, Identity.CMSUser.Name)

                                    .Set(t => t.Currency, model.Currency)
                                    .Set(t => t.CurrencyAmount, model.CurrencyAmount)
                                    .Set(t => t.ExchangeRateItems, exchangeRateItems)
                                    ;
                                }
                                else
                                {
                                    //var oldCsTicketBonus = csTicketBonus.ToBsonDocument();
                                    csUpdate = CsTicketBonusRepo.Update.Set(t => t.UID, card.UID)
                                        .Set(t => t.UserName, card.UserName)
                                        .Set(t => t.CardNo, card.CardNo)
                                        .Set(t => t.Mobile, card.Mobile)
                                        .Set(t => t.Amount, model.Amount)
                                        .Set(t => t.ShopID, model.ShopID)
                                        .Set(t => t.ShopName, model.ShopName)
                                        .Set(t => t.TradeTime, model.TradeTime)
                                        .Set(t => t.SerialNo, model.SerialNo)
                                        .Set(t => t.DeviceID, model.DeviceID)
                                        .Set(t => t.Desc, model.Desc)
                                        .Set(t => t.OpDesc, model.OpDesc)
                                        .Set(t => t.PayType, model.PayType)
                                        .Set(t => t.OrderTotalAmount, model.OrderTotalAmount)
                                        .Set(t => t.PromotionTotalAmount, model.PromotionTotalAmount)
                                        .Set(t => t.ConsumePayList, model.ConsumePayList)
                                        .Set(t => t.ConsumePromotionList, model.ConsumePromotionList)
                                        .Set(t => t.ApprovedTime, DateTime.Now)
                                        .Set(t => t.ApproverID, Identity.CMSUser.ID)
                                        .Set(t => t.Approver, Identity.CMSUser.Name)
                                        .Set(t => t.Currency, model.Currency)
                                        .Set(t => t.CurrencyAmount, model.CurrencyAmount)
                                        .Set(t => t.ExchangeRateItems, csTicketBonus.ExchangeRateItems != null && csTicketBonus.ExchangeRateItems.Count() > 0 ? csTicketBonus.ExchangeRateItems : exchangeRateItems)
                                        ;
                                }

                                await csTicketBonusRepo.UpdateOneAsync(t => t.ID == csTicketBonus.ID, csUpdate);
                                //成功
                                flag = true;
                            }
                        }
                        else
                        {
                            model.UID = card.UID;
                            model.UserName = card.UserName;
                            model.CardNo = card.CardNo;
                            model.Mobile = card.Mobile;
                            model.BonusAction = BonusAction.Cost;
                            model.CsTicketBonusSource = CsTicketBonusSource.MallBackstage;

                            //model.Bonus = response.Data.Bonus;
                            model.ApprovedTime = DateTime.Now;
                            model.ApproverID = Identity.CMSUser.ID;
                            model.Approver = Identity.CMSUser.Name;
                            //model.Status = PosTicketBonusStatus.Approving;
                            //model.CsTicketBonusIncNo = csTicketBonusIncNo;
                            if (isTimeoutErr)
                            {
                                model.Status = PosTicketBonusStatus.Fail;
                                model.VerifyErrCode = 7;
                            }

                            model.ExchangeRateItems = exchangeRateItems;

                            await csTicketBonusRepo.InsertAsync(model);

                            //用户小票识别结果
                            if (!string.IsNullOrWhiteSpace(checkCode))
                            {
                                var userRD = await userReceiptDiscernRepo.GetAsync(t => t.MallID == request.MallID && t.CheckCode == checkCode && t.ReceiptOrigin == 1 && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                                if (userRD != null)
                                {
                                    ClientUser.Entity.ReceiptDiscernResult rdrEntity = ModelConverter.ConvertObject<ClientUser.Entity.UserReceiptDiscern, ClientUser.Entity.ReceiptDiscernResult>(userRD);
                                    rdrEntity.RefID = model.ID;
                                    await receiptDiscernResultRepo.InsertAsync(rdrEntity);
                                    await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == model.ID, CsTicketBonusRepo.Update.Set(t => t.IsReceiptDiscern, true));
                                }
                            }
                            //成功
                            flag = true;
                            // return Json(new { success = flag, code = response.Code });
                        }
                    }
                    else
                    {
                        if (response != null)
                        {
                            if (response.Code == 1001)
                            {
                                return Json(new { success = false, err = "已积分，不能重复积分" });
                            }
                            else
                            {
                                return Json(new { success = false, err = "积分操作失败，" + response.Message });
                            }
                        }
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
        /// 客服台积分重试
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]

        public async Task<ActionResult> DoCsTicketBonusReSubmit(long id, long mallID)
        {
            try
            {
                var csTicketBonus = await csTicketBonusRepo.GetAsync(x => x.ID == id && x.MallID == mallID);

                if (csTicketBonus != null)
                {
                    if (csTicketBonus.TradeTime.HasValue && DateTime.Now < csTicketBonus.TradeTime.Value)
                    {
                        return Json(new { success = false, err = "消费时间不能大于当前时间" });
                    }

                    var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == csTicketBonus.MallID);
                    int day = 7;
                    if (mallconfig != null)
                    {
                        day = mallconfig.ConsumeDay;
                    }
                    if (csTicketBonus.TradeTime.HasValue && csTicketBonus.TradeTime.Value.AddDays(day) < csTicketBonus.CreateTime)
                    {
                        return Json(new { success = false, err = "消费时间超出有效期" + day + "天，操作失败！" });
                    }

                    //Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                    //{
                    //    MallID = csTicketBonus.MallID,
                    //    ShopID = csTicketBonus.ShopID ?? csTicketBonus.ShopID.Value,
                    //    Amount = csTicketBonus.Amount,
                    //    TradeSerialNo = csTicketBonus.SerialNo,
                    //    TradeTime = csTicketBonus.TradeTime.Value,
                    //    UserID = csTicketBonus.UID,
                    //    DeviceID = csTicketBonus.DeviceID,
                    //    Channel = 4,
                    //    BonusChannel = ConsBonusOrigin.CRMRecord,
                    //    IsComplate = true,
                    //    OpreateUserID = Identity.CMSUser.ID,
                    //    OpreateUserName = Identity.CMSUser.Name,
                    //    RefID = csTicketBonus.CsTicketBonusIncNo.ToString(),
                    //    PayType = csTicketBonus.PayType
                    //};

                    Mc.Consume.Service.ContractModel.ConsumeRequestV2 request = new Consume.Service.ContractModel.ConsumeRequestV2()
                    {
                        MallID = csTicketBonus.MallID,
                        ShopID = csTicketBonus.ShopID ?? csTicketBonus.ShopID.Value,
                        PayAmount = csTicketBonus.Amount,
                        TradeSerialNo = csTicketBonus.SerialNo,
                        TradeTime = csTicketBonus.TradeTime.Value,
                        UserID = csTicketBonus.UID,
                        DeviceID = csTicketBonus.DeviceID,
                        Channel = 4,
                        BonusChannel = ConsBonusOrigin.CRMRecord,
                        IsComplate = true,
                        OpreateUserID = Identity.CMSUser.ID,
                        OpreateUserName = Identity.CMSUser.Name,
                        RefID = csTicketBonus.CsTicketBonusIncNo.ToString(),
                        Desc = csTicketBonus.Desc,
                        PayType = csTicketBonus.PayType,
                        TotalAmount = csTicketBonus.OrderTotalAmount,
                        PromotionAmount = csTicketBonus.PromotionTotalAmount,
                        ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(csTicketBonus.ConsumePayList),
                        ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(csTicketBonus.ConsumePromotionList),
                        ConsumePhotoList = csTicketBonus.CsTicketPhotoList,
                        BusinessSourceID = 204,

                        Currency = csTicketBonus.Currency,
                        CurrencyAmount = csTicketBonus.CurrencyAmount,
                        ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.Consume.Service.ContractModel.ExchangeRateItem>>(csTicketBonus.ExchangeRateItems)
                    };

                    var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);

                    if (response.Code == 1)
                    {
                        await csTicketBonusRepo.UpdateOneAsync(t => t.ID == csTicketBonus.ID, CsTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.Approver, Identity.CMSUser.Name).Set(t => t.ApproverID, Identity.CMSUser.ID));
                    }
                    else
                    {
                        return Json(new { success = false, err = "积分操作失败，" + response.Message });
                    }
                    //return Json(new { success = true, data = new { Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true, data = new { Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
        }

        /// <summary>
        /// 客服台积分重试
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]

        public async Task<ActionResult> DoCsTicketBonusBatchReSubmit(List<int> idList, long mallID)
        {
            int isSuccessNumber = 0;
            int isErrNumber = 0;
            try
            {
                if (idList != null && idList.Count > 0)
                {
                    foreach (var item in idList)
                    {
                        var csTicketBonus = await csTicketBonusRepo.GetAsync(x => x.ID == item && x.MallID == mallID);

                        if (csTicketBonus != null)
                        {
                            if (csTicketBonus.TradeTime.HasValue && DateTime.Now < csTicketBonus.TradeTime.Value)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "消费时间不能大于当前时间" });
                            }

                            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == csTicketBonus.MallID);
                            int day = 7;
                            if (mallconfig != null)
                            {
                                day = mallconfig.ConsumeDay;
                            }
                            if (csTicketBonus.TradeTime.HasValue && csTicketBonus.TradeTime.Value.AddDays(day) < csTicketBonus.CreateTime)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                                //return Json(new { success = false, err = "消费时间超出有效期" + day + "天，操作失败！" });
                            }

                            //Mc.Consume.Service.ContractModel.ConsumeRequest request = new Consume.Service.ContractModel.ConsumeRequest()
                            //{
                            //    MallID = csTicketBonus.MallID,
                            //    ShopID = csTicketBonus.ShopID ?? csTicketBonus.ShopID.Value,
                            //    Amount = csTicketBonus.Amount,
                            //    TradeSerialNo = csTicketBonus.SerialNo,
                            //    TradeTime = csTicketBonus.TradeTime.Value,
                            //    UserID = csTicketBonus.UID,
                            //    DeviceID = csTicketBonus.DeviceID,
                            //    Channel = 4,
                            //    BonusChannel = ConsBonusOrigin.CRMRecord,
                            //    IsComplate = true,
                            //    OpreateUserID = Identity.CMSUser.ID,
                            //    OpreateUserName = Identity.CMSUser.Name,
                            //    RefID = csTicketBonus.CsTicketBonusIncNo.ToString(),
                            //    PayType = csTicketBonus.PayType
                            //};

                            Mc.Consume.Service.ContractModel.ConsumeRequestV2 request = new Consume.Service.ContractModel.ConsumeRequestV2()
                            {
                                MallID = csTicketBonus.MallID,
                                ShopID = csTicketBonus.ShopID ?? csTicketBonus.ShopID.Value,
                                PayAmount = csTicketBonus.Amount,
                                TradeSerialNo = csTicketBonus.SerialNo,
                                TradeTime = csTicketBonus.TradeTime.Value,
                                UserID = csTicketBonus.UID,
                                DeviceID = csTicketBonus.DeviceID,
                                Channel = 4,
                                BonusChannel = ConsBonusOrigin.CRMRecord,
                                IsComplate = true,
                                OpreateUserID = Identity.CMSUser.ID,
                                OpreateUserName = Identity.CMSUser.Name,
                                RefID = csTicketBonus.CsTicketBonusIncNo.ToString(),
                                Desc = csTicketBonus.Desc,
                                PayType = csTicketBonus.PayType,
                                TotalAmount = csTicketBonus.OrderTotalAmount,
                                PromotionAmount = csTicketBonus.PromotionTotalAmount,
                                ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(csTicketBonus.ConsumePayList),
                                ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(csTicketBonus.ConsumePromotionList),
                                ConsumePhotoList = csTicketBonus.CsTicketPhotoList,
                                BusinessSourceID = 204,

                                Currency = csTicketBonus.Currency,
                                CurrencyAmount = csTicketBonus.CurrencyAmount,
                                ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.Consume.Service.ContractModel.ExchangeRateItem>>(csTicketBonus.ExchangeRateItems)
                            };

                            var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);

                            if (response.Code == 1)
                            {
                                isSuccessNumber = isSuccessNumber + 1;
                                await csTicketBonusRepo.UpdateOneAsync(t => t.ID == csTicketBonus.ID, CsTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.Approver, Identity.CMSUser.Name).Set(t => t.ApproverID, Identity.CMSUser.ID));
                            }
                            else
                            {
                                isErrNumber = isErrNumber + 1;
                                //return Json(new { success = false, err = "积分操作失败，" + response.Message });
                            }
                            //return Json(new { success = true, data = new { Approver = Identity.CMSUser.Name, ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") } });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            if (idList != null && idList.Count > 0)
            {
                if (isSuccessNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 1 } });
                }
                else if (isErrNumber == idList.Count)
                {
                    return Json(new { success = true, data = new { type = 2 } });
                }
                else
                {
                    return Json(new { success = true, data = new { type = 3, isSuccessNumber = isSuccessNumber, isErrNumber = isErrNumber } });
                }

            }
            return Json(new { success = true, data = new { type = 1 } });
        }

        /// <summary>
        /// 操作备注等扩展字段的保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<ActionResult> DoCsTicketBonusExtSave(string postData, long mallID)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<CsTicketBonus>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    var entity = await csTicketBonusRepo.GetAsync(x => x.ID == model.ID && x.MallID == mallID);
                    if (entity == null)
                    {
                        return Json(new { success = false, err = "数据不存在或已被删除，无法操作" });
                    }
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    var posUpdate = CsTicketBonusRepo.Update
                                    .Set(t => t.OpDesc, model.OpDesc);

                    var csTicketBonus = await csTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, posUpdate);
                    if (csTicketBonus == null)
                    {
                        return Json(new { success = false, err = "该小票不存在！" });
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });

        }
        #endregion


        #region 拍照积分快捷回复
        [CheckPermission(PermissionList.PosTicketQuickReplyList)]
        public ActionResult QuickReply(long mallID)
        {
            return View();
        }

        [CheckPermission(PermissionList.PosTicketQuickReplyList)]
        public async Task<ActionResult> QuickReplyListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            var list = await quickReplyRepo.GetList(mallID, pageIndex, pageSize);
            long count = await quickReplyRepo.GetCount(mallID);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        public async Task<JsonResult> DoQuickReplySave(string postData)
        {
            bool flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<QuickReply>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdateTime = DateTime.Now;
                    if (model.ID == 0)
                    {
                        var temp = await quickReplyRepo.GetListAsync(x => x.MallID == model.MallID && x.ReplyType == model.ReplyType && x.IsDel == false);
                        if (temp != null && temp.Count > 0)
                        {
                            return Json(new { success = flag, err = "回复类型已存在！" });
                        }

                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.CreateTime = DateTime.Now;
                        await quickReplyRepo.InsertAsync(model);
                    }
                    else
                    {
                        var temp = await quickReplyRepo.GetListAsync(x => x.MallID == model.MallID && x.ReplyType == model.ReplyType && x.IsDel == false && x.ID != model.ID);
                        if (temp != null && temp.Count > 0)
                        {
                            return Json(new { success = flag, err = "回复类型已存在！" });
                        }

                        var orginModel = await quickReplyRepo.GetAsync(model.ID);
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(orginModel.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        var oldomcc = orginModel.ToBsonDocument();
                        await quickReplyRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    }

                    //成功
                    flag = true;
                    return Json(new { success = flag });
                }
                else
                {
                    return Json(new { success = flag, err = "数据错误，请重试！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        public async Task<JsonResult> DoDelQuickReply(long id, long mallId)
        {
            var flag = false;
            try
            {
                if (id > 0)
                {
                    var model = await quickReplyRepo.GetAsync(t => t.ID == id && t.MallID == mallId);
                    if (model != null)
                    {
                        var oldmcc = model.ToBsonDocument();

                        model.IsDel = true;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        model.UpdateTime = DateTime.Now;

                        await quickReplyRepo.UpdateAsync(t => t.ID == id, model, oldmcc);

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

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        public async Task<JsonResult> CheckReplyTypeIsExist(long id, long mallId, string replytype)
        {
            try
            {
                if (!string.IsNullOrEmpty(replytype))
                {
                    var model = await quickReplyRepo.GetAsync(t => t.MallID == mallId && t.ReplyType == replytype && t.ID != id && t.IsDel == false);
                    if (model != null)
                    {
                        return Json(new { success = false, err = "回复类型已存在" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }
        #endregion

        #region {后台登记拍照积分记录}
        /// <summary>
        /// 拍照积分记录登记(后台人员替会员录入拍照积分)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> RegisterPosTicketBonus(long mallID)
        {
            ViewBag.currentuser = Identity.CMSUser.Name;

            ViewBag.mallID = Identity.MallID;
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == Identity.MallID);
            if (mallConfig != null && mallConfig.PosTicketBonusDataList != null && mallConfig.PosTicketBonusDataList.Count > 0)
            {
                var Additional1 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加1");
                var Additional2 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加2");
                if (Additional1 != null && Additional1.IsShow)
                {
                    ViewBag.Additional1IsShow = 1;
                    ViewBag.ShowName1 = Additional1.ShowName;
                }
                if (Additional2 != null && Additional2.IsShow)
                {
                    ViewBag.Additional2IsShow = 1;
                    ViewBag.ShowName2 = Additional2.ShowName;
                }
            }

            //获取高级配置
            var advanceConfig = await advanceConfigRepo.GetAsync(x => x.MallID == mallID);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                ViewBag.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                ViewBag.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            //消费金额提醒值
            ViewBag.ConsumeAmountRemind = mallConfig == null ? 0 : mallConfig.ConsumeAmountRemind;


            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="cardNoMobile"></param>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ActionResult> DoRegisterPosTicketBonus(string cardNoMobile, string postData)
        {
            bool flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<PosTicketBonus>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }
                    var mallCard = await mallCardRepo.GetByCardNoMobile(model.MallID, cardNoMobile);
                    if (mallCard == null)
                    {
                        return Json(new { success = false, err = "该会员卡号/手机号不存在" });
                    }

                    IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                    var card = await userAgent.GetMallCard(mallID: model.MallID, userID: mallCard.UID);

                    if (card == null)
                    {
                        return Json(new { success = false, err = "该会员卡不存在" });
                    }
                    if (model != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                    {
                        return Json(new { success = flag, err = "消费时间不能大于当前时间" });
                    }

                    var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == model.MallID);
                    int day = 7;
                    if (mallconfig != null)
                    {
                        day = mallconfig.ConsumeDay;
                    }

                    if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < DateTime.Now)
                    {
                        return Json(new { success = flag, err = "消费时间超出有效期" + day + "天，操作失败！" });
                    }

                    if (model.ShopID.HasValue && model.Amount > 0 && model.TradeTime.HasValue)
                    {
                        var posTicketBonus = await posTicketBonusRepo.CheckIsExist(model.MallID, card.UID, model.ShopID, model.Amount, model.TradeTime, model.DeviceID, model.SerialNo, model.Additional1, model.Additional2, model.PayType);
                        if (posTicketBonus != null)
                        {
                            return Json(new { success = flag, err = "拍照积分记录已存在，不能重复提交" });
                        }
                    }

                    //获取高级配置
                    var advanceConfig = await advanceConfigRepo.GetAsync(x => x.MallID == model.MallID);
                    List<ExchangeRateItem> exchangeRateItems = new List<ExchangeRateItem>();
                    if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
                    {
                        exchangeRateItems = advanceConfig.ExchangeRateItems;
                    }


                    Service.ContractModel.RegisterPosTicketBonusRequest request = new Service.ContractModel.RegisterPosTicketBonusRequest()
                    {
                        MallID = model.MallID,
                        ShopID = model.ShopID,
                        ShopName = model.ShopName,
                        Amount = model.Amount,
                        SerialNo = model.SerialNo,
                        TradeTime = model.TradeTime,
                        UID = card.UID,
                        DeviceID = model.DeviceID,
                        PayType = model.PayType,
                        Additional1 = model.Additional1,
                        Additional2 = model.Additional2,
                        PosTicketPhoto = model.PosTicketPhoto,
                        PosTicketPhotoList = model.PosTicketPhotoList,
                        Desc = model.Desc,
                        OpDesc=model.OpDesc,
                        OrderTotalAmount = model.OrderTotalAmount,
                        PromotionTotalAmount = model.PromotionTotalAmount,
                        ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.ClientUser.Service.ContractModel.ConsumePayDModel>>(model.ConsumePayList),
                        ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.ClientUser.Service.ContractModel.ConsumePromotionDModel>>(model.ConsumePromotionList),

                        Currency = model.Currency,
                        CurrencyAmount = model.CurrencyAmount,
                        ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.ClientUser.Service.ContractModel.ExchangeRateItem>>(exchangeRateItems)
                    };


                    Mc.ClientUser.Service.ContractModel.RegisterPosTicketBonusResponse response = null;
                    bool isTimeoutErr = false;
                    try
                    {
                        response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.RegisterPosTicketBonusAsync(request);

                    }
                    catch (Exception ex)
                    {
                        return Json(new { success = false, err = "操作失败，调用超时" });
                    }
                    if (response != null && response.Code == 1)
                    {
                        return Json(new { success = true, data = response.Data });
                    }
                    else
                    {
                        if (response != null)
                        {
                            return Json(new { success = false, err = "操作失败，" + response.Message });
                        }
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
        #endregion

        /// <summary>
        /// 获取图片-(暂时拍照积分与客服台积分使用)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PosTicketBonusList, PermissionList.CsTicketBonusList, PermissionList.ConsBonusHistory)]
        public async Task<ActionResult> GetImage(long mallID, long id, string photo, double photoWidth, double photoHeight)
        {
            if (mallID <= 0 || string.IsNullOrEmpty(photo))
            {
                return null;
            }

            if (!photo.StartsWith("sp_mall"))
            {
                photo = WebConfig.img_folder + "/" + photo;
            }

            var imageUrl = ImageUtility.GetPhotoByUrl(photo, photoWidth, photoHeight);

            var imageStram = await ImageTools.GetImageStream(imageUrl);

            return new FileStreamResult(imageStram, "image/jpeg");
        }


        /// <summary>
        /// AI小票识别
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> DoReceiptDiscern(string photo, long mallID)
        {
            //TODO 调用用户中心服务AI小票识别接口

            //List<Entity.OcrDataList> dataList = new List<OcrDataList>()
            //{
            //    new OcrDataList()
            //    {
            //        Key="shop",
            //        Value="商户A",
            //        Code="798798745",
            //        RefID="1004576",
            //    },
            //    new OcrDataList()
            //    {
            //    Key="date",
            //        Value="2023-08-31 17:37:06",
            //        Code="798798745",
            //        RefID="1004576",
            //    },
            //    new OcrDataList()
            //    {
            //    Key="money",
            //        Value="100.88",
            //        Code="798798745",
            //        RefID="1004576",
            //    }
            //};
            List<Mc.ClientUser.Service.ContractModel.OcrDataCModel> ocrDataList = null;
            var checkCode = "";
            Mc.ClientUser.Service.ContractModel.ReceiptDiscernResponse receiptDiscernRes = null;
            try
            {
                receiptDiscernRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReceiptDiscernAsync(new Service.ContractModel.ReceiptDiscernRequest()
                {
                    MallID = mallID,
                    ImageUrl = photo,
                    ReceiptOrigin = 1
                });
            }
            catch (Exception ex)
            {
            }

            if (receiptDiscernRes != null &&
                receiptDiscernRes.Code == 1
                    && receiptDiscernRes.Data != null
                    && receiptDiscernRes.Data.OcrDataList?.Count > 0)
            {
                ocrDataList = receiptDiscernRes.Data.OcrDataList;
                checkCode = receiptDiscernRes.Data.CheckCode;
            }

            return Json(new { success = true, data = ocrDataList, checkCode = checkCode });
        }

        /// <summary>
        /// 消费积分预计算
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]

        public async Task<ActionResult> DoConsumeBonusCheck(long userID, long mallID, string cardNoMobile, string postData)
        {
            if (string.IsNullOrEmpty(postData))
            {
                return Json(new { success = false, err = "提交数据为空" });
            }

            try
            {
                var model = JsonConvert.DeserializeObject<CsTicketBonus>(postData, settings);

                var mallCard = await mallCardRepo.GetByCardNoMobile(model.MallID, cardNoMobile);
                if (mallCard == null)
                {
                    return Json(new { success = false, err = "该会员卡号/手机号不存在" });
                }

                IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                var card = await userAgent.GetMallCard(mallID: model.MallID, userID: mallCard.UID);

                if (card == null)
                {
                    return Json(new { success = false, err = "该会员卡不存在" });
                }
                if (model != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                {
                    return Json(new { success = false, err = "消费时间不能大于当前时间" });
                }

                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == model.MallID);
                int day = 7;
                if (mallconfig != null)
                {
                    day = mallconfig.ConsumeDay;
                }

                if (model.ID <= 0)
                {
                    if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < DateTime.Now)
                    {
                        return Json(new { success = false, err = "消费时间超出有效期" + day + "天，操作失败！" });
                    }
                }
                else
                {
                    var csTicketBonus = await csTicketBonusRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                    if (csTicketBonus != null)
                    {
                        if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < csTicketBonus.CreateTime)
                        {
                            return Json(new { success = false, err = "消费时间超出有效期" + day + "天，操作失败！" });
                        }
                    }
                }

                Mc.ClientUser.Service.ContractModel.ConsumeBonusCheckResquest request = new Service.ContractModel.ConsumeBonusCheckResquest()
                {
                    MallID = model.MallID,
                    ShopID = model.ShopID ?? model.ShopID.Value,
                    Amount = model.Amount,
                    TradeSerialNo = model.SerialNo,
                    TradeTime = model.TradeTime.Value,
                    UserID = card.UID,
                    DeviceID = model.DeviceID,
                    Desc = model.Desc,
                    OpreateUserID = Identity.CMSUser.ID,
                    OpreateUserName = Identity.CMSUser.Name,
                    PayType = model.PayType,
                    TotalAmount = model.OrderTotalAmount,
                    PromotionAmount = model.PromotionTotalAmount,
                    ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.ClientUser.Service.ContractModel.ConsumePay>>(model.ConsumePayList),
                    ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.ClientUser.Service.ContractModel.ConsumePromotion>>(model.ConsumePromotionList),
                    ConsumePhotoList = model.CsTicketPhotoList,
                    BusinessSourceID = 204,
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ConsumeBonusCheckAsync(request);
                if (response == null)
                {
                    return Json(new { success = false, err = "积分操作失败，接口返回异常" });
                }
                if (response.Code != 1)
                {
                    return Json(new { success = false, err = "积分操作失败，" + response.Message });
                }
                if (response.Data == null)
                {
                    return Json(new { success = false, err = "积分操作失败，接口返回异常" });
                }

                return Json(new { success = true, Bonus = response.Data.Bonus });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = "系统异常：" + ex.Message });
            }
        }

    }
}
