using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class AiReceiptSaaSController : BaseController
    {
        #region 仓储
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

        private ReceiptVerifyQuickReplyRepo receiptVerifyQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyQuickReplyRepo>();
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

        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private ReceiptVerifyRecordRepo receiptVerifyRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRecordRepo>();
            }
        }

        private ReceiptVerifyRuleConfigRepo receiptVerifyRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRuleConfigRepo>();
            }
        }

        private QuickReplyRepo quickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<QuickReplyRepo>();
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
        private RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private RVShopRuleConfigRepo rvShopRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVShopRuleConfigRepo>();
            }
        }
        private ReceiptPersonnelRepo receiptPersonnelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptPersonnelRepo>();
            }
        }
        private RVMallGroupingRepo rVMallGroupingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallGroupingRepo>();
            }
        }
        private static RVApproveActionLogRepo rvApproveActionLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVApproveActionLogRepo>();
            }
        }
        private static OcrBasicRepo selfDevelopDiscernBasicRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrBasicRepo>();
            }
        }
        private static OCRShopTemplateRepo _OCRShopTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OCRShopTemplateRepo>();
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

        AIReceiptVerifyBusiness _AIReceiptVerifyBusiness = RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
        #endregion

        /// <summary>
        /// 小票审核用量统计
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public ActionResult ReceiptDosageStatistic(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 小票审核用量统计列表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <returns></returns>
        public async Task<ActionResult> ReceiptDosageStatisticListView(long mallID, DateTime? startTime, DateTime? endTime, string jsFunc)
        {
            //结束时间处理
            if (endTime.HasValue)
            {
                //加一天减一秒 23:59:59
                endTime = endTime.Value.AddDays(1).AddSeconds(-1);
            }
            //AI调用量
            var aiDiscernCount = await selfDevelopDiscernBasicRepo.CountAsync(t => t.MallID == mallID && t.CreatedOn >= startTime && t.CreatedOn <= endTime);
            ViewBag.AiDiscernCount = aiDiscernCount;
            //拍照单总量
            var posTicketBonusSumCount = await posTicketBonusRepo.CountAsync(t => t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= endTime);
            ViewBag.PosTicketBonusSumCount = posTicketBonusSumCount;
            //拍照单提交量
            //var posTicketBonusSubmitCount = await posTicketBonusRepo.CountAsync(t => t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.Status != PosTicketBonusStatus.WaitApprove);
            // 拍照单提交率
            var submitRatio = aiDiscernCount == 0 ? 0 : Math.Floor(((decimal)posTicketBonusSumCount / (decimal)aiDiscernCount) * 100);
            ViewBag.SubmitRatio = submitRatio;
            //审核通过量
            var posTicketBonusApprovedCount = await posTicketBonusRepo.CountAsync(t => t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.Status == PosTicketBonusStatus.Approved);
            ViewBag.PosTicketBonusApprovedCount = posTicketBonusApprovedCount;
            // 审核通过率
            var ApprovedRatio = posTicketBonusSumCount == 0 ? 0 : Math.Floor(((decimal)posTicketBonusApprovedCount / (decimal)posTicketBonusSumCount) * 100);
            ViewBag.ApprovedRatio = ApprovedRatio;
            //自动审核量
            var passCount = await posTicketBonusRepo.CountAsync(t => t.MallID == mallID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.IsInvoiceAutomaticPass);
            ViewBag.PassCount = passCount;
            // 自动审核率
            var passRatio = posTicketBonusSumCount == 0 ? 0 : Math.Floor(((decimal)passCount / (decimal)posTicketBonusSumCount) * 100);
            ViewBag.PassRatio = passRatio;
            return View();
        }

        /// <summary>
        ///小票规则配置-商场规则
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ReceiptMallRuleConfig)]
        public async Task<ActionResult> ReceiptMallRuleConfig(long mallID)
        {
            //平台快捷回复
            List<RVMallQuickReply> baseQuickReplyList = null;

            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
            if (mall == null)
            {
                return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
            }

            ViewBag.Mall = mall;

            //商场规则配置
            var config = await rvMallRuleConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal);
            if (config != null)
            {
                //商场快捷回复
                var quickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == config.MallID && t.Status == Status.Normal);
                if (quickReplyList != null && quickReplyList.Count > 0)
                {
                    //平台快捷回复
                    baseQuickReplyList = quickReplyList.Where(t => t.IsBase).ToList();

                    //商场自定义快捷回复
                    var rvMallQuickReplyList = quickReplyList.Where(t => !t.IsBase).ToList();
                    ViewBag.RVMallQuickReplyList = rvMallQuickReplyList;
                }
                ViewBag.RVMallRuleConfig = config;
            }

            //平台快捷回复
            var baseQRList = await rvBaseQuickReplyRepo.GetListAsync();
            if (baseQRList != null && baseQRList.Count > 0)
            {
                if (baseQuickReplyList == null || baseQuickReplyList.Count == 0)
                {
                    baseQuickReplyList = new List<RVMallQuickReply>();
                    baseQRList.ForEach(t => baseQuickReplyList.Add(new RVMallQuickReply()
                    {
                        ReplyType = t.ReplyType,
                        ReplyMaxType = t.ReplyMaxType,
                        ReplyContent = t.ReplyContent
                    }));
                }
                else
                {
                    var replyTypeList = baseQuickReplyList.Select(t => t.ReplyType).ToList();
                    var notExistQRList = baseQRList.Where(t => !replyTypeList.Contains(t.ReplyType)).ToList();
                    if (notExistQRList != null && notExistQRList.Count > 0)
                    {
                        notExistQRList.ForEach(t => baseQuickReplyList.Add(new RVMallQuickReply()
                        {
                            ReplyType = t.ReplyType,
                            ReplyMaxType = t.ReplyMaxType,
                            ReplyContent = t.ReplyContent
                        }));
                    }
                }
            }

            ViewBag.BaseQuickReplyList = baseQuickReplyList;

            return View();
        }

        /// <summary>
        /// 小票商户层规则列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ReceiptShopRuleConfigList)]
        public ActionResult ReceiptShopRuleConfigList(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        /// <summary>
        /// 小票规则配置-商户层
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ReceiptShopRuleConfig)]
        public async Task<ActionResult> ReceiptShopRuleConfig(long? id)
        {
            var mall = await mallRepo.GetAsync(t => t.ID == Identity.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                return Util.CommonBLL.GotoError(1, "登录超时或没有此权限！");
            }

            ViewBag.Mall = mall;

            if ((id.HasValue && id.Value > 0))
            {
                //商场规则配置
                var config = await rvShopRuleConfigRepo.GetAsync(t => t.ID == id.Value && t.Status == Status.Normal);

                if (config != null)
                {
                    config.MallName = mall.Name;
                    var shop = await shopRepo.GetAsync(t => t.ID == config.ShopID && t.Status == Status.Normal);
                    if (shop != null)
                    {
                        config.ShopName = shop.Name;
                    }
                    var templateList = await _OCRShopTemplateRepo.GetListAsync(x => x.MallID == config.MallID && x.ShopID == config.ShopID && x.Status != Status.Deleted, sortExp: s => s.TemplateCode, sortType: SortType.Ascending);
                    if (templateList == null)
                        templateList = new List<Entity.OCRTemplate.OcrShopTemplate>();
                    ViewBag.TemplateList = templateList;
                }
                ViewBag.RVShopRuleConfig = config;
            }

            return View();
        }

        /// <summary>
        /// 猫酷众包-小票商户层规则列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.ReceiptShopRuleConfigList)]
        public async Task<ActionResult> ReceiptShopRuleConfigListView(long? mallID, long? shopID, string shopName, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var rvShopRuleConfigList = await rvShopRuleConfigRepo.GetList(mallID, shopID, shopName, pageIndex, pageSize);
            long count = await rvShopRuleConfigRepo.GetCount(mallID, shopID, shopName);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.RVShopRuleConfigList = rvShopRuleConfigList;
            ViewBag.pager = pager;

            return View();
        }

        #region 抽样复审
        /// <summary>
        /// 小票抽样复审
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ReceiptSampleReVerifyEdit)]
        public async Task<ActionResult> ReceiptSampleReVerifyEdit(long mallID)
        {
            ViewBag.currentuser = Identity.CMSUser.Name;

            //解锁当前所以锁定超时的记录数据(10分钟)
            await mallReceiptSampleReVerifyTaskRepo.UpdateManyAsync(t =>
            t.IsLock
            && t.LockTime <= DateTime.Now.AddMinutes(-10), MallReceiptSampleReVerifyTaskRepo.Update
            .Set(t => t.IsLock, false)
            .Set(t => t.LockPeopleID, 0)
            .Set(t => t.LockPeopleor, "")
            .Set(t => t.LockTime, null)
            .Set(t => t.UpdatorID, Identity.CMSUser.ID)
            .Set(t => t.Updator, Identity.CMSUser.Name)
            .Set(t => t.UpdateTime, DateTime.Now));

            //查询锁定的抽样复审任务
            var mRSRTask = await mallReceiptSampleReVerifyTaskRepo.GetAsync(t => t.MallID == mallID
            && t.IsLock
            && t.LockPeopleID == Identity.CMSUser.ID);

            if (mRSRTask == null)
            {
                //分配抽样复审任务单
                mRSRTask = await mallReceiptSampleReVerifyTaskRepo.FindOneAndUpdateAsync(t => t.MallID == mallID
                && !t.IsLock,
              MallReceiptSampleReVerifyTaskRepo.Update
              .Set(t => t.IsLock, true)
              .Set(t => t.LockPeopleID, Identity.CMSUser.ID)
              .Set(t => t.LockPeopleor, Identity.CMSUser.Name)
              .Set(t => t.LockTime, DateTime.Now)
              .Set(t => t.UpdatorID, Identity.CMSUser.ID)
              .Set(t => t.Updator, Identity.CMSUser.Name)
              .Set(t => t.UpdateTime, DateTime.Now), sortExp: t => t.ID, sortType: SortType.Ascending, writeConcern: WriteConcern.Acknowledged);
            }

            if (mRSRTask == null)
            {
                //TODO 跳转到无单据页面
                //Util.CommonBLL.GotoError(1, "没有需要抽样复审的记录数据");
                return Redirect(WebConfig.SiteDomain_Current + "/Pos/PosTicketBonusList?mallID=" + mallID);
            }

            var posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == mRSRTask.RefID, readPreference: ReadPreference.PrimaryPreferred);

            if (posTicketBonus == null)
            {
                return View();
            }
            ///获取商场配置
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == posTicketBonus.MallID);
            ///是否显示AI小票识别结果
            bool isShowResult = true;
            if (mallConfig != null && mallConfig.IsNotShowReceiptDiscernResult)
            {
                isShowResult = false;
            }

            if (isShowResult)
            {
                ///小票AI识别结果记录
                var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.RefID == posTicketBonus.ID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (rdResult != null && rdResult.ID > 0 && rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
                {
                    var tradeObj = rdResult.OcrDataList.FirstOrDefault(t => t.Key == "shop");
                    if (tradeObj != null && (!string.IsNullOrWhiteSpace(tradeObj.Value) || !string.IsNullOrWhiteSpace(tradeObj.RefID) || !string.IsNullOrWhiteSpace(tradeObj.Code)))
                    {
                        var shopList = await shopRepo.GetShopListByCondition(posTicketBonus.MallID, tradeObj.RefID, tradeObj.Code, tradeObj.Value);
                        if (shopList != null && shopList.Count > 0)
                        {
                            ViewBag.orcShop = shopList[0];
                            ViewBag.ocrShopID = shopList[0].ID;
                        }
                    }
                }
                ViewBag.ReceiptDiscernResult = rdResult;
                ViewBag.IsShowResult = 1;
            }

            //快捷回复
            var rvMallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == posTicketBonus.MallID && t.Status == Status.Normal);
            if (rvMallQuickReplyList == null || rvMallQuickReplyList.Count == 0)
            {
                var rvBaseQuickReplyList = await rvBaseQuickReplyRepo.GetListAsync();
                if (rvBaseQuickReplyList != null && rvBaseQuickReplyList.Count > 0)
                {
                    rvMallQuickReplyList = new List<RVMallQuickReply>();
                    foreach (var item in rvBaseQuickReplyList)
                    {
                        rvMallQuickReplyList.Add(new RVMallQuickReply()
                        {
                            ReplyType = item.ReplyType,
                            ReplyContent = item.ReplyContent,
                            ReplyMaxType = item.ReplyMaxType
                        });
                    }
                }
            }

            ViewBag.MallReceiptSampleReVerifyTask = mRSRTask;
            ViewBag.RVMallQuickReplyList = rvMallQuickReplyList;
            ViewBag.PosTicketBonus = posTicketBonus;
            return View();
        }
        #endregion

        #region 小票审核
        /// <summary>
        /// 猫酷众包-小票拍照积分编辑
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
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
                    posTicketBonusNext = await posTicketBonusRepo.GetDefaultOne(mallID, posTicketBonus.CreateTime, posTicketBonus.ID, isMCOutSource);
                    if (posTicketBonusNext == null)
                    {
                        hasNext = false;
                    }
                    else
                    {
                        nextID = posTicketBonusNext.ID;
                    }
                }
                else
                {
                    hasNext = false;
                }

                ///是否显示AI小票识别结果
                bool isShowResult = true;
                if (mallConfig != null && mallConfig.IsNotShowReceiptDiscernResult)
                {
                    isShowResult = false;
                }

                if (isShowResult)
                {
                    ///小票AI识别结果记录
                    var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.MallID == mallID && t.RefID == posTicketBonus.ID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (rdResult != null && rdResult.ID > 0 && rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
                    {
                        var tradeObj = rdResult.OcrDataList.FirstOrDefault(t => t.Key == "shop");
                        if (tradeObj != null && (!string.IsNullOrWhiteSpace(tradeObj.Value) || !string.IsNullOrWhiteSpace(tradeObj.RefID) || !string.IsNullOrWhiteSpace(tradeObj.Code)))
                        {
                            var shopList = await shopRepo.GetShopListByCondition(posTicketBonus.MallID, tradeObj.RefID, tradeObj.Code, tradeObj.Value);
                            if (shopList != null && shopList.Count > 0)
                            {
                                ViewBag.orcShop = shopList[0];
                                ViewBag.ocrShopID = shopList[0].ID;
                            }
                        }
                    }
                    ViewBag.ReceiptDiscernResult = rdResult;
                    ViewBag.IsShowResult = 1;
                }
            }

            ViewBag.PosTicketBonus = posTicketBonus;
            ViewBag.HasNext = hasNext;
            ViewBag.NextID = nextID;

            //快捷回复
            var rvMallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.MallID == posTicketBonus.MallID && t.Status == Status.Normal);
            if (rvMallQuickReplyList == null || rvMallQuickReplyList.Count == 0)
            {
                var rvBaseQuickReplyList = await rvBaseQuickReplyRepo.GetListAsync();
                if (rvBaseQuickReplyList != null && rvBaseQuickReplyList.Count > 0)
                {
                    rvMallQuickReplyList = new List<RVMallQuickReply>();
                    foreach (var item in rvBaseQuickReplyList)
                    {
                        rvMallQuickReplyList.Add(new RVMallQuickReply()
                        {
                            ReplyType = item.ReplyType,
                            ReplyContent = item.ReplyContent,
                            ReplyMaxType = item.ReplyMaxType
                        });
                    }
                }
            }

            ViewBag.RVMallQuickReplyList = rvMallQuickReplyList;
            ViewBag.currentuser = Identity.CMSUser.Name;
            return View();
        }
        #endregion
    }
}