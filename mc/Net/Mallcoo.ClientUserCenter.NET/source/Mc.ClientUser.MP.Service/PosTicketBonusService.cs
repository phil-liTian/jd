using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity.Receipt;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.Service.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using CMSUserSModel = Mc.MPUserIdentity.ContractModel.CMSUserSModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.Util;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExchangeRateItem = Mc.ClientUser.Entity.Bonus.ExchangeRateItem;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// 拍照积分接口
    /// </summary>
    public static class PosTicketBonusService
    {
        #region 仓储
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }

        private static Mc.ClientUser.ESRepository.PosTicketBonusRepo_ES posTicketBonusRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.PosTicketBonusRepo_ES>();
            }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private static AdvanceConfigRepo advanceConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdvanceConfigRepo>();
            }
        }

        private static ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }

        private static MpExportBusTaskRepo mpExportBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MpExportBusTaskRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static QuickReplyRepo quickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<QuickReplyRepo>();
            }
        }

        private static ReceiptDiscernResultRepo receiptDiscernResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptDiscernResultRepo>();
            }
        }

        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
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

        private static ShopReceiptTemplateRepo shopReceiptTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopReceiptTemplateRepo>();
            }
        }

        private static AIReceiptVerifyBusiness _AIReceiptVerifyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
            }
        }

        private static OCRTemplateBusiness _OCRTemplateBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<OCRTemplateBusiness>();
            }
        }
        #endregion

        public static async Task<PosTicketBonusListResponse> List(PosTicketBonusListRequest request)
        {
            PosTicketBonusListResponse res = new PosTicketBonusListResponse() { Data = new PosTicketBonusListCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            int pageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            Tuple<List<PosTicketBonus>, long> data = null;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_PosTicketBonus"]);
            //首页 待审核 且默认参数(录入时间在31天以内) 查询时，需要实时性查库；否则走ES查询
            if (openEs)
            {
                if (pageIndex == 1)
                {
                    if (request.ApplyTimeStart.HasValue && request.ApplyTimeEnd.HasValue && (request.ApplyTimeEnd.Value - request.ApplyTimeStart.Value).TotalDays <= 31 && request.Status.HasValue && request.Status.Value == PosTicketBonusStatus.WaitApprove)
                    {
                        openEs = false;
                    }
                }
            }

            if (openEs)
            {
                data = await posTicketBonusRepoEs.GetList(request.MallID, request.CardNo, request.Mobile, request.ApplyTimeStart, request.ApplyTimeEnd, request.TradeTimeStart, request.TradeTimeEnd, request.ApprovedTimeStart, request.ApprovedTimeEnd, request.Status, request.VerifyErrCode, request.Approver, request.IsInvoiceAutomaticPass, null, null, pageIndex, pageSize);
            }
            else
            {
                data = await posTicketBonusRepo.GetTupleList(request.MallID, request.CardNo, request.Mobile, request.ApplyTimeStart, request.ApplyTimeEnd, request.TradeTimeStart, request.TradeTimeEnd, request.ApprovedTimeStart, request.ApprovedTimeEnd, request.Status, request.VerifyErrCode, request.Approver, null, request.IsInvoiceAutomaticPass, null, null, pageIndex, pageSize);
            }
            var posTicketBonusList = data.Item1;
            var count = (int)data.Item2;

            res.Data.List = posTicketBonusList;
            res.Data.PageIndex = pageIndex;
            res.Data.PageSize = pageSize;
            res.Data.TotalCount = count;

            var qrlist = await quickReplyRepo.GetListAsync(x => x.MallID == request.MallID && x.IsDel == false);
            res.Data.QuickReplyList = qrlist.OrderByDescending(t => t.ID).ToList();
            return res;
        }

        public static async Task<PosTicketBonusExportResponse> Export(PosTicketBonusExportRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusExportResponse res = new PosTicketBonusExportResponse() { Data = new PosTicketBonusExportCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_PosTicketBonus"]);
            long count = 0;
            if (openEs)
            {
                var data = await posTicketBonusRepoEs.GetListExport(request.MallID, request.CardNo, request.Mobile, request.ApplyTimeStart, request.ApplyTimeEnd, request.TradeTimeStart, request.TradeTimeEnd, request.ApprovedTimeStart, request.ApprovedTimeEnd, request.Status, request.VerifyErrCode, request.Approver, request.IsInvoiceAutomaticPass, null, null, 1, null);
                count = data.Item2;
            }
            else
            {
                count = await posTicketBonusRepo.GetCount(request.MallID, request.CardNo, request.Mobile, request.ApplyTimeStart, request.ApplyTimeEnd, request.TradeTimeStart, request.TradeTimeEnd, request.ApprovedTimeStart, request.ApprovedTimeEnd, request.Status, request.VerifyErrCode, request.Approver, null, request.IsInvoiceAutomaticPass, null, null);
            }
            if (count == 0)
            {
                res.Code = -1;
                res.Message = "没有可以导出的数据";
                return res;
            }
            if (count > 5000000)
            {
                res.Code = -1;
                res.Message = "当前导出数据量过大，请联系客户经理协助导出。";
                return res;
            }
            SearchPosTicketBonusViewModel vm = new SearchPosTicketBonusViewModel
            {
                MallID = request.MallID,
                CardNo = request.CardNo,
                Mobile = request.Mobile,
                ApplyTimeStart = request.ApplyTimeStart,
                ApplyTimeEnd = request.ApplyTimeEnd,
                TradeTimeStart = request.TradeTimeStart,
                TradeTimeEnd = request.TradeTimeEnd,
                ApprovedTimeStart = request.ApprovedTimeStart,
                ApprovedTimeEnd = request.ApprovedTimeEnd,
                Status = request.Status,
                Approver = request.Approver,
                IsAssignOrIntervene = null,
                IsInvoiceAutomaticPass = request.IsInvoiceAutomaticPass,
                ReceiptActionStatus = null,
                ReceiptSampleReVerifyStatus = null,
                VerifyErrCode = request.VerifyErrCode,
                Count = count
            };
            var searchModelJson = JsonConvert.SerializeObject(vm);
            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = currentCMSUser.ID;
            exportexcel.MallID = request.MallID;
            exportexcel.ExportExcelType = ExportExcelType.PosTicketBonusList;
            exportexcel.FilterExp = searchModelJson;
            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);

            //异步导出任务表
            var taskEntuty = new Mc.ClientUser.Entity.Task.MpExportBusTask()
            {
                MallID = request.MallID,
                BusinessType = 5,
                FilterExp = searchModelJson,
                MpUserID = currentCMSUser.ID,
                ExportExcelID = exportexcel.ID,
                ExportCount = request.ExportCount
            };

            await mpExportBusTaskRepo.InsertAsync(taskEntuty);
            res.Data.ExportExcelID = exportexcel.ID;
            res.Message = "请等待一段时间后去下载中心下载";
            return res;
        }

        public static async Task<PosTicketBonusEditResponse> Edit(PosTicketBonusEditRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusEditResponse res = new PosTicketBonusEditResponse() { Data = new PosTicketBonusEditCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            PosTicketBonus posTicketBonus = null;
            PosTicketBonus posTicketBonusNext = null;
            bool hasNext = true;
            long nextID = 0;
            bool isMCOutSource = false;
            //获取AI小票审核配置
            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(request.MallID);
            if (rvConfig != null && rvConfig.IsMallcooOutSource)
            {
                isMCOutSource = true;
            }
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                res.Data.IsOpenInvoiceDiscern = true;
            }
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            //获取高级配置
            var advanceConfig = await AdvanceConfigCache.GetAsync(request.MallID);
            res.Data.PosSalesVerifyEnabled = AdvanceConfigCache.IsPosSalesVerifyEnabled(advanceConfig);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                res.Data.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                res.Data.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            var currentuser = "";
            long selfUserId = currentCMSUser == null ? 0 : currentCMSUser.ID;
            if (!request.ID.HasValue)//选取一条
            {
                posTicketBonus = await posTicketBonusRepo.GetDefaultOne(request.MallID, isMCOutSource: false, excludeSelfMlgUserId: selfUserId);
                if (posTicketBonus == null)
                {
                    hasNext = false;
                }
                else
                {
                    nextID = posTicketBonus.ID;
                    res.Data.DefaultID = posTicketBonus.ID;
                }
            }
            else//编辑
            {
                posTicketBonus = await posTicketBonusRepo.GetAsync(x => x.ID == request.ID.Value && x.MallID == request.MallID);
                if (IsSelfMlg(posTicketBonus, selfUserId))
                {
                    res.Data.SkippedSelfMlg = true;
                    posTicketBonus = await posTicketBonusRepo.GetDefaultOne(request.MallID, posTicketBonus.CreateTime, posTicketBonus.ID, false, selfUserId);
                }
                //拍照积分单为众包审核&&审核动作为空时(无审核条件)
                if (isMCOutSource && posTicketBonus != null && posTicketBonus.IsMcOutSource && posTicketBonus.RVApprovedActionRole == 0)
                {
                    //重定向到拍照积分详情页面。跳过本人猫管家单据后，详情指向实际选中的下一条
                    res.Data.IsRedirectDetail = true;
                    res.Data.PosTicketBonus = posTicketBonus;
                    return res;
                }

                if (posTicketBonus != null)
                {
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(posTicketBonus.MallID))
                    {
                        res.Code = -1;
                        res.Message = "没有权限";
                        return res;
                    }
                    currentuser = posTicketBonus.Approver;
                    posTicketBonusNext = await posTicketBonusRepo.GetDefaultOne(request.MallID, posTicketBonus.CreateTime, posTicketBonus.ID, false, selfUserId);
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
                        res.Data.ExchangeRateItems = posTicketBonus.ExchangeRateItems;
                    }
                }
                else
                {
                    hasNext = false;
                }

                var discernRefId = posTicketBonus != null ? posTicketBonus.ID : request.ID.Value;
                var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == discernRefId && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (rdResult != null && rdResult.ID > 0 && rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
                {
                    var tradeObj = rdResult.OcrDataList.FirstOrDefault(t => t.Key == "shop");
                    if (tradeObj != null && (!string.IsNullOrWhiteSpace(tradeObj.Value) || !string.IsNullOrWhiteSpace(tradeObj.RefID) || !string.IsNullOrWhiteSpace(tradeObj.Code)))
                    {
                        var shopList = await shopRepo.GetShopListByCondition(request.MallID, tradeObj.RefID, tradeObj.Code, tradeObj.Value);
                        if (shopList != null && shopList.Count > 0)
                        {
                            res.Data.OrcShop = new ShopSearchItemCModel
                            {
                                ID = shopList[0].ID,
                                Name = shopList[0].Name,
                                ShopCode = shopList[0].ShopCode,
                                Logo = shopList[0].Logo ?? ""
                            };
                        }
                    }
                }
                res.Data.ReceiptDiscernResult = rdResult;
            }

            if (posTicketBonus == null)
            {
                res.Code = -1;
                res.Message = res.Data.SkippedSelfMlg ? "没有其它可审核的单据" : "该记录不存在";
                return res;
            }

            //获取会员信息
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == posTicketBonus.MallID && t.UID == posTicketBonus.UID && t.IsBindUser == true && t.Status == Status.Normal);

            if (mallcard != null)
            {
                posTicketBonus.CardNo = mallcard.CardNo;
                posTicketBonus.Mobile = mallcard.Mobile;
            }
            res.Data.PosTicketBonus = posTicketBonus;
            res.Data.HasNext = hasNext;
            res.Data.NextID = nextID;
            res.Data.MallCard = mallcard;

            if (mallConfig != null && mallConfig.PosTicketBonusDataList != null && mallConfig.PosTicketBonusDataList.Count > 0)
            {
                var Additional1 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加1");
                var Additional2 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加2");
                if (Additional1 != null && Additional1.IsShow)
                {
                    res.Data.Additional1IsShow = true;
                    res.Data.ShowName1 = Additional1.ShowName;
                }
                if (Additional2 != null && Additional2.IsShow)
                {
                    res.Data.Additional2IsShow = true;
                    res.Data.ShowName2 = Additional2.ShowName;
                }
            }

            var qrlist = await quickReplyRepo.GetListAsync(x => x.MallID == request.MallID && x.IsDel == false);
            res.Data.QuickReplyList = qrlist.OrderByDescending(t => t.ID).ToList();

            res.Data.CurrentUser = !string.IsNullOrEmpty(currentuser) ? currentuser : currentCMSUser.Name;

            if (mallConfig != null && posTicketBonus != null && posTicketBonus.ShopID.HasValue && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Contains(posTicketBonus.ShopID.Value))
            {
                res.Data.IsNotBonusShop = true;
            }
            //强单号商户判断
            if (mallConfig != null && posTicketBonus != null && posTicketBonus.ShopID.HasValue && mallConfig.StrongSerialNumberShopList != null && mallConfig.StrongSerialNumberShopList.Contains(posTicketBonus.ShopID.Value))
            {
                res.Data.IsStrongSerialNumberShop = true;
            }

            //消费金额提醒值
            res.Data.ConsumeAmountRemind = mallConfig == null ? 0 : mallConfig.ConsumeAmountRemind;
            return res;
        }

        public static async Task<PosTicketBonusDetailResponse> Detail(PosTicketBonusDetailRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusDetailResponse res = new PosTicketBonusDetailResponse() { Data = new PosTicketBonusDetailCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.ID <= 0)
            {
                res.Code = -1;
                res.Message = "该记录不存在";
                return res;
            }

            //获取高级配置
            var advanceConfig = await AdvanceConfigCache.GetAsync(request.MallID);
            res.Data.PosSalesVerifyEnabled = AdvanceConfigCache.IsPosSalesVerifyEnabled(advanceConfig);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                res.Data.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                res.Data.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            PosTicketBonus posTicketBonus = null;
            posTicketBonus = await posTicketBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID);
            var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.ID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            res.Data.ReceiptDiscernResult = rdResult;

            //如果拍照积分已经录入了外币汇率，则以此为准
            if (posTicketBonus != null && posTicketBonus.ExchangeRateItems != null && posTicketBonus.ExchangeRateItems.Count() > 0)
            {
                res.Data.ExchangeRateItems = posTicketBonus.ExchangeRateItems;
            }

            if (posTicketBonus == null)
            {
                res.Code = -1;
                res.Message = "该记录不存在";
                return res;
            }

            //获取会员信息
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == posTicketBonus.MallID && t.UID == posTicketBonus.UID && t.IsBindUser == true && t.Status == Status.Normal);

            if (mallcard != null)
            {
                posTicketBonus.CardNo = mallcard.CardNo;
                posTicketBonus.Mobile = mallcard.Mobile;
            }

            res.Data.PosTicketBonus = posTicketBonus;
            res.Data.MallCard = mallcard;

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == posTicketBonus.MallID);

            if (mallConfig != null && mallConfig.PosTicketBonusDataList != null && mallConfig.PosTicketBonusDataList.Count > 0)
            {
                var Additional1 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加1");

                var Additional2 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加2");

                if (Additional1 != null && Additional1.IsShow)
                {
                    res.Data.Additional1IsShow = true;
                    res.Data.ShowName1 = Additional1.ShowName;
                }

                if (Additional2 != null && Additional2.IsShow)
                {
                    res.Data.Additional2IsShow = true;
                    res.Data.ShowName2 = Additional2.ShowName;
                }
            }

            //获取AI小票审核配置
            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(request.MallID);
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                res.Data.IsOpenInvoiceDiscern = true;
            }

            res.Data.CurrentUser = !string.IsNullOrEmpty(posTicketBonus.Approver) ? posTicketBonus.Approver : currentCMSUser.Name;
            return res;
        }

        public static async Task<PosTicketBonusDoEditResponse> DoEdit(PosTicketBonusDoEditRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusDoEditResponse res = new PosTicketBonusDoEditResponse() { Data = new PosTicketBonusDoEditCModel() };
            bool flag = false;
            try
            {
                if (request == null || request.MallID == 0)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }
                var op = request.Op;

                var model = new PosTicketBonus
                {
                    ID = request.ID,
                    MallID = request.MallID,
                    UID = request.UID,
                    TradeTime = request.TradeTime,
                    Amount = request.Amount,
                    ShopID = request.ShopID,
                    ShopName = request.ShopName,
                    SerialNo = request.SerialNo,
                    DeviceID = request.DeviceID,
                    Desc = request.Desc,
                    OpDesc = request.OpDesc,
                    Reason = request.Reason,
                    PayType = request.PayType,
                    OrderTotalAmount = request.OrderTotalAmount,
                    PromotionTotalAmount = request.PromotionTotalAmount,
                    ConsumePayList = request.ConsumePayList,
                    ConsumePromotionList = request.ConsumePromotionList,
                    Currency = request.Currency,
                    CurrencyAmount = request.CurrencyAmount
                };

                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID))
                {
                    res.Code = -1;
                    res.Message = "没有权限";
                    return res;
                }
                //调用代理
                var entity = await posTicketBonusRepo.GetAsync(x => x.ID == model.ID);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID))
                {
                    res.Code = -1;
                    res.Message = "没有权限";
                    return res;
                }
                if (entity != null && entity.DelStatus == Status.Deleted)
                {
                    res.Code = -1;
                    res.Message = "已被用户撤销，请审核下一个";
                    return res;
                }
                if (IsSelfMlg(entity, currentCMSUser == null ? 0 : currentCMSUser.ID))
                {
                    res.Code = -1;
                    res.Message = "不能审核自己在猫管家录入的拍照积分";
                    return res;
                }
                if (op == "1" && entity != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                {
                    res.Code = -1;
                    res.Message = "消费时间不能大于当前时间";
                    return res;
                }

                entity.BonusAction = BonusAction.Cost;

                if (op != "0")
                {
                    IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                    var card = await userAgent.GetMallCard(mallID: model.MallID, userID: model.UID);

                    if (card == null)
                    {
                        res.Code = -1;
                        res.Message = "该会员卡不存在(调用代理)";
                        return res;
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

                        var advanceConfig = await AdvanceConfigCache.GetAsync(model.MallID);
                        var posSalesVerifyEnabled = AdvanceConfigCache.IsPosSalesVerifyEnabled(advanceConfig);
                        List<ExchangeRateItem> exchangeRateItems = new List<ExchangeRateItem>();
                        if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
                        {
                            exchangeRateItems = advanceConfig.ExchangeRateItems;
                        }

                        entity.Currency = model.Currency;
                        entity.CurrencyAmount = model.CurrencyAmount;
                        entity.ExchangeRateItems = entity.ExchangeRateItems != null && entity.ExchangeRateItems.Count() > 0 ? entity.ExchangeRateItems : exchangeRateItems;

                        if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < entity.CreateTime)
                        {
                            res.Code = -1;
                            res.Message = "提交时间超出消费时间" + day + "天，审核失败！";
                            return res;
                        }

                        var verifySnap = PosVerifyPersistSnapshot.None();
                        var writeVerifySnap = false;
                        if (posSalesVerifyEnabled)
                        {
                            ShopReceiptTemplate tpl = null;
                            try
                            {
                                tpl = await shopReceiptTemplateRepo.GetAsync(t => t.MallID == model.MallID && t.ShopID == model.ShopID && t.Status == Status.Normal);
                            }
                            catch
                            {
                                res.Code = -1;
                                res.Message = "模板读取失败，请重新加载后重试";
                                return res;
                            }
                            if (tpl != null && tpl.IsMallReceipt)
                            {
                                if (!model.TradeTime.HasValue)
                                {
                                    res.Code = -1;
                                    res.Message = "请选择消费时间";
                                    return res;
                                }
                                if (string.IsNullOrWhiteSpace(model.SerialNo))
                                {
                                    res.Code = -1;
                                    res.Message = "商场小票须填写交易流水号";
                                    return res;
                                }
                                if (string.IsNullOrWhiteSpace(model.DeviceID))
                                {
                                    res.Code = -1;
                                    res.Message = "商场小票须填写Pos机号";
                                    return res;
                                }
                                if (model.Amount <= 0)
                                {
                                    res.Code = -1;
                                    res.Message = "商场小票须填写消费金额";
                                    return res;
                                }
                                var shopId = model.ShopID ?? 0;
                                Shop shop = null;
                                try
                                {
                                    shop = await shopRepo.GetAsync(t => t.ID == shopId && t.MallID == model.MallID);
                                }
                                catch
                                {
                                    res.Code = -1;
                                    res.Message = "店铺信息读取失败，请重试";
                                    return res;
                                }
                                var shopCode = shop != null ? shop.ShopCode : null;
                                if (string.IsNullOrWhiteSpace(shopCode))
                                {
                                    res.Code = -1;
                                    res.Message = "商户编号缺失，无法进行POS验真";
                                    return res;
                                }
                                var vr = PosSalesVerifyService.Verify(
                                    model.MallID,
                                    shopCode,
                                    model.TradeTime.Value,
                                    model.Amount,
                                    model.SerialNo,
                                    model.DeviceID);
                                if (vr.Result == PosSalesVerifyResult.Exception)
                                {
                                    res.Code = -1;
                                    res.Message = vr.Message ?? "POS验真服务异常，暂不能积分，请稍后重试";
                                    return res;
                                }
                                if (vr.Result == PosSalesVerifyResult.Fail)
                                {
                                    res.Code = -1;
                                    res.Message = vr.Message ?? "POS验真未通过，请核对流水号、机号、金额与消费时间";
                                    return res;
                                }
                                verifySnap = PosVerifyPersistSnapshot.FromOutcome(shopCode, vr);
                                writeVerifySnap = true;
                            }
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
                                .Set(t => t.ApproverID, currentCMSUser.ID)
                                .Set(t => t.Approver, currentCMSUser.Name)
                                .Set(t => t.UpdateTime, DateTime.Now)
                                .Set(t => t.Currency, entity.Currency)
                                .Set(t => t.CurrencyAmount, entity.CurrencyAmount)
                                .Set(t => t.ExchangeRateItems, entity.ExchangeRateItems)
                                ;
                        if (writeVerifySnap)
                        {
                            posUpdate = posUpdate
                                .Set(t => t.PosVerifyResult, verifySnap.PosVerifyResult)
                                .Set(t => t.PosVerifyMessage, verifySnap.PosVerifyMessage)
                                .Set(t => t.PosVerifyShopCode, verifySnap.PosVerifyShopCode)
                                .Set(t => t.IsMallReceiptSnapshot, verifySnap.IsMallReceiptSnapshot);
                        }

                        var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == model.ID && (x.Status == PosTicketBonusStatus.WaitApprove || x.Status == PosTicketBonusStatus.Fail), posUpdate);
                        if (posTicketBonus == null)
                        {
                            res.Code = -1;
                            res.Message = "该小票已被审核！";
                            return res;
                        }

                        Mc.Consume.Service.ContractModel.ConsumeRequestV2 request2 = new Mc.Consume.Service.ContractModel.ConsumeRequestV2()
                        {
                            MallID = model.MallID,
                            ShopID = model.ShopID ?? 0,
                            PayAmount = model.Amount,
                            TradeSerialNo = model.SerialNo,
                            TradeTime = model.TradeTime.Value,
                            UserID = entity.UID,
                            DeviceID = model.DeviceID,
                            Channel = 4,
                            BonusChannel = ConsBonusOrigin.PhotoBonus,
                            IsComplate = true,
                            OpreateUserID = currentCMSUser.ID,
                            OpreateUserName = currentCMSUser.Name,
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
                            request2.ConsumePhotoList = new List<string>();
                            foreach (var posPhoto in entity.PosTicketPhotoList)
                            {
                                request2.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                            }
                        }
                        Mc.Consume.Service.ContractModel.ConsumeResponse response = null;
                        bool isTimeoutErr = false;
                        try
                        {
                            response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request2);

                            if (mallconfig != null && mallconfig.IsOpenInvoiceDiscern && !posTicketBonus.IsBackInterface && !string.IsNullOrWhiteSpace(posTicketBonus.ReceiptSerialNo))
                            {
                                var eventbt = await eventBusTaskRepo.GetAsync(t => t.MallID == posTicketBonus.MallID && t.RefID == posTicketBonus.ID && t.BusinessType == 5);
                                if (eventbt == null)
                                {
                                    var mallRule = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == posTicketBonus.MallID);
                                    if (mallRule == null || (mallRule != null && mallRule.DiscernServiceType != DiscernServiceType.SelfDevelopAI))
                                    {
                                        //写入异步任务 (小票识别人工审核结果回传任务)
                                        await eventBusTaskRepo.InsertAsync(new Mc.ClientUser.Entity.Task.EventBusTask()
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
                            res.Data.ConsumeCode = response == null ? 0 : response.Code;
                            return res;
                        }
                        else
                        {
                            if (response != null)
                            {
                                if (response.Code == 1001)
                                {
                                    res.Code = -1;
                                    res.Message = "该小票已积过分，不能重复积分";
                                    res.Data.ConsumeCode = 1001;
                                    return res;
                                }
                                else
                                {
                                    res.Code = -1;
                                    res.Message = "积分操作失败，" + response.Message;
                                    res.Data.ConsumeCode = response.Code;
                                    return res;
                                }
                            }
                        }
                    }
                    else if (op == "0")//驳回
                    {
                        flag = true;
                        entity.ApprovedTime = DateTime.Now;
                        entity.ApproverID = currentCMSUser.ID;
                        entity.Approver = currentCMSUser.Name;
                        entity.Status = PosTicketBonusStatus.Reject;
                        entity.VerifyTime = null;
                        entity.VerifyMsg = "";
                        entity.UpdateTime = DateTime.Now;

                        var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == model.ID && (x.Status == PosTicketBonusStatus.WaitApprove || x.Status == PosTicketBonusStatus.Fail), entity);
                        if (posTicketBonus == null)
                        {
                            res.Code = -1;
                            res.Message = "该小票已被审核！";
                            return res;
                        }

                        var mallRule = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == posTicketBonus.MallID);
                        //写入自研小票识别明细任务
                        if (mallRule != null && (mallRule.DiscernServiceType == DiscernServiceType.SelfDevelopAI || mallRule.DiscernServiceType == DiscernServiceType.ThirdPartAndSelfDevelopAI))
                        {
                            await _OCRTemplateBusiness.InsertOcrDiscernResultDetail(posTicketBonus.ID);
                        }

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
                        return res;
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
            if (!flag)
            {
                res.Code = -1;
            }
            return res;
        }

        public static async Task<PosTicketBonusReSubmitResponse> ReSubmit(PosTicketBonusReSubmitRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusReSubmitResponse res = new PosTicketBonusReSubmitResponse() { Data = new PosTicketBonusReSubmitCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            try
            {
                //调用代理
                var entity = await posTicketBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID);
                if (entity != null)
                {
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID))
                    {
                        res.Code = -1;
                        res.Message = "没有权限";
                        return res;
                    }

                    if (entity.DelStatus == Status.Deleted)
                    {
                        res.Code = -1;
                        res.Message = "已被用户撤销，请审核下一个";
                        return res;
                    }
                    if (IsSelfMlg(entity, currentCMSUser == null ? 0 : currentCMSUser.ID))
                    {
                        res.Code = -1;
                        res.Message = "不能审核自己在猫管家录入的拍照积分";
                        return res;
                    }

                    if (entity.TradeTime.HasValue && DateTime.Now < entity.TradeTime.Value)
                    {
                        res.Code = -1;
                        res.Message = "消费时间不能大于当前时间";
                        return res;
                    }

                    var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == entity.MallID);
                    int day = 7;
                    if (mallconfig != null)
                    {
                        day = mallconfig.ConsumeDay;
                    }

                    if (entity.TradeTime.HasValue && entity.TradeTime.Value.AddDays(day) < entity.CreateTime)
                    {
                        res.Code = -1;
                        res.Message = "提交时间超出消费时间" + day + "天，审核失败！";
                        return res;
                    }

                    Mc.Consume.Service.ContractModel.ConsumeRequestV2 request2 = new Mc.Consume.Service.ContractModel.ConsumeRequestV2()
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
                        OpreateUserID = currentCMSUser.ID,
                        OpreateUserName = currentCMSUser.Name,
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
                        request2.ConsumePhotoList = new List<string>();
                        foreach (var posPhoto in entity.PosTicketPhotoList)
                        {
                            request2.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                        }
                    }

                    var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request2);
                    if (response.Code == 1)
                    {
                        await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, currentCMSUser.ID).Set(t => t.Approver, currentCMSUser.Name));
                    }
                    else
                    {
                        if (response.Code == 1001)
                        {
                            res.Code = -1;
                            res.Message = "该小票已积过分，不能重复积分";
                            return res;
                        }
                        else if (response.Code == 3 || response.Code == 8)
                        {
                            await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject).Set(t => t.Reason, response.Message).Set(t => t.VerifyErrCode, 0).Set(t => t.VerifyMsg, "").Set(t => t.VerifyTime, null).Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, currentCMSUser.ID).Set(t => t.Approver, currentCMSUser.Name));
                            res.Data.Type = 2;
                            res.Data.Reason = response.Message;
                            res.Data.Approver = currentCMSUser.Name;
                            res.Data.ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                            return res;
                        }
                        else
                        {
                            res.Code = -1;
                            res.Message = "积分操作失败，" + response.Message;
                            return res;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
            res.Data.Type = 1;
            res.Data.Approver = currentCMSUser.Name;
            res.Data.ApproverTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
            return res;
        }

        public static async Task<PosTicketBonusBatchReSubmitResponse> BatchReSubmit(PosTicketBonusBatchReSubmitRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusBatchReSubmitResponse res = new PosTicketBonusBatchReSubmitResponse() { Data = new BatchResultCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            int isSuccessNumber = 0;
            int skippedSelfMlg = 0;
            int isErrNumber = 0;
            try
            {
                if (request.IDList != null && request.IDList.Count > 0)
                {
                    foreach (var item in request.IDList)
                    {
                        //调用代理
                        var entity = await posTicketBonusRepo.GetAsync(x => x.ID == item && x.MallID == request.MallID);
                        if (entity != null)
                        {
                            if (entity.DelStatus == Status.Deleted)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                            }
                            if (IsSelfMlg(entity, currentCMSUser == null ? 0 : currentCMSUser.ID))
                            {
                                skippedSelfMlg = skippedSelfMlg + 1;
                                continue;
                            }

                            if (entity.TradeTime.HasValue && DateTime.Now < entity.TradeTime.Value)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                            }

                            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == entity.MallID);
                            int day = 7;
                            if (mallconfig != null)
                            {
                                day = mallconfig.ConsumeDay;
                            }

                            if (entity.TradeTime.HasValue && entity.TradeTime.Value.AddDays(day) < entity.CreateTime)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                            }

                            Mc.Consume.Service.ContractModel.ConsumeRequestV2 request2 = new Mc.Consume.Service.ContractModel.ConsumeRequestV2()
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
                                OpreateUserID = currentCMSUser.ID,
                                OpreateUserName = currentCMSUser.Name,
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
                                request2.ConsumePhotoList = new List<string>();
                                foreach (var posPhoto in entity.PosTicketPhotoList)
                                {
                                    request2.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                                }
                            }

                            var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request2);
                            if (response.Code == 1)
                            {
                                isSuccessNumber = isSuccessNumber + 1;
                                await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, currentCMSUser.ID).Set(t => t.Approver, currentCMSUser.Name));
                            }
                            else
                            {
                                if (response.Code == 1001)
                                {
                                    isErrNumber = isErrNumber + 1;
                                }
                                else if (response.Code == 3 || response.Code == 8)
                                {
                                    await posTicketBonusRepo.UpdateOneAsync(t => t.ID == entity.ID, PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject).Set(t => t.Reason, response.Message).Set(t => t.VerifyErrCode, 0).Set(t => t.VerifyMsg, "").Set(t => t.VerifyTime, null).Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.ApproverID, currentCMSUser.ID).Set(t => t.Approver, currentCMSUser.Name));
                                    isErrNumber = isErrNumber + 1;
                                }
                                else
                                {
                                    isErrNumber = isErrNumber + 1;
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }

            if (request.IDList != null && request.IDList.Count > 0)
            {
                FillBatchResult(res.Data, request.IDList.Count, isSuccessNumber, isErrNumber, skippedSelfMlg);
                return res;
            }
            res.Data.Type = 1;
            return res;
        }

        public static async Task<PosTicketBonusBatchRejectResponse> BatchRejectSubmit(PosTicketBonusBatchRejectRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusBatchRejectResponse res = new PosTicketBonusBatchRejectResponse() { Data = new BatchResultCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            DateTime curTime = DateTime.Now;
            int isSuccessNumber = 0;
            int skippedSelfMlg = 0;
            int isErrNumber = 0;
            try
            {
                if (request.IDList?.Count > 0)
                {
                    foreach (var item in request.IDList)
                    {
                        //调用代理
                        var entity = await posTicketBonusRepo.GetAsync(x => x.ID == item && x.MallID == request.MallID);
                        if (entity != null)
                        {
                            if (entity.DelStatus == Status.Deleted)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                            }
                            if (IsSelfMlg(entity, currentCMSUser == null ? 0 : currentCMSUser.ID))
                            {
                                skippedSelfMlg = skippedSelfMlg + 1;
                                continue;
                            }

                            if (entity.Status != PosTicketBonusStatus.Fail)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                            }

                            var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == item,
                                 PosTicketBonusRepo.Update.Set(t => t.Status, PosTicketBonusStatus.Reject)
                                 .Set(t => t.Reason, request.Reason)
                                 .Set(t => t.VerifyTime, null)
                                 .Set(t => t.VerifyMsg, "")
                                 .Set(t => t.ApprovedTime, curTime)
                                 .Set(t => t.ApproverID, currentCMSUser.ID)
                                 .Set(t => t.Approver, currentCMSUser.Name));

                            if (posTicketBonus == null)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
                            }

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
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }

            if (request.IDList != null && request.IDList.Count > 0)
            {
                FillBatchResult(res.Data, request.IDList.Count, isSuccessNumber, isErrNumber, skippedSelfMlg);
                return res;
            }
            res.Data.Type = 1;
            return res;
        }

        public static async Task<ResponseModel<string>> ExtSave(PosTicketBonusExtSaveRequest request)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            try
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(request.MallID))
                {
                    res.Code = -1;
                    res.Message = "没有权限";
                    return res;
                }

                var entity = await posTicketBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID);
                if (entity == null || entity.DelStatus == Status.Deleted)
                {
                    res.Code = -1;
                    res.Message = "数据不存在或已被删除，无法操作";
                    return res;
                }
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID))
                {
                    res.Code = -1;
                    res.Message = "没有权限";
                    return res;
                }

                var posUpdate = PosTicketBonusRepo.Update
                                .Set(t => t.OpDesc, request.OpDesc)
                                .Set(t => t.UpdateTime, DateTime.Now);

                var posTicketBonus = await posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == request.ID, posUpdate);
                if (posTicketBonus == null)
                {
                    res.Code = -1;
                    res.Message = "该小票不存在！";
                    return res;
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
            return res;
        }

        public static async Task<Mc.ClientUser.Service.ContractModel.MPAPI.ReceiptDiscernResponse> DoReceiptDiscern(Mc.ClientUser.Service.ContractModel.MPAPI.ReceiptDiscernRequest request)
        {
            Mc.ClientUser.Service.ContractModel.MPAPI.ReceiptDiscernResponse res = new Mc.ClientUser.Service.ContractModel.MPAPI.ReceiptDiscernResponse() { Data = new Mc.ClientUser.Service.ContractModel.MPAPI.ReceiptDiscernCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            List<Mc.ClientUser.Service.ContractModel.OcrDataCModel> ocrDataList = null;
            var checkCode = "";
            Mc.ClientUser.Service.ContractModel.ReceiptDiscernResponse receiptDiscernRes = null;
            try
            {
                receiptDiscernRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReceiptDiscernAsync(new Mc.ClientUser.Service.ContractModel.ReceiptDiscernRequest()
                {
                    MallID = request.MallID,
                    ImageUrl = request.Photo,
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

            res.Data.OcrDataList = ocrDataList;
            res.Data.CheckCode = checkCode;
            return res;
        }

        /// <summary>
        /// 拍照积分登记页装配（附加1/2、外币、金额提醒），照 PosController.RegisterPosTicketBonus
        /// </summary>
        public static async Task<PosTicketBonusRegisterConfigResponse> RegisterConfig(PosTicketBonusRegisterConfigRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusRegisterConfigResponse res = new PosTicketBonusRegisterConfigResponse() { Data = new PosTicketBonusRegisterConfigCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallConfig != null && mallConfig.PosTicketBonusDataList != null && mallConfig.PosTicketBonusDataList.Count > 0)
            {
                var additional1 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加1");
                var additional2 = mallConfig.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "附加2");
                if (additional1 != null && additional1.IsShow)
                {
                    res.Data.Additional1IsShow = true;
                    res.Data.ShowName1 = additional1.ShowName;
                }
                if (additional2 != null && additional2.IsShow)
                {
                    res.Data.Additional2IsShow = true;
                    res.Data.ShowName2 = additional2.ShowName;
                }
            }

            var advanceConfig = await AdvanceConfigCache.GetAsync(request.MallID);
            res.Data.PosSalesVerifyEnabled = AdvanceConfigCache.IsPosSalesVerifyEnabled(advanceConfig);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                res.Data.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                res.Data.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            res.Data.ConsumeAmountRemind = mallConfig == null ? 0 : mallConfig.ConsumeAmountRemind;
            res.Data.CurrentUser = currentCMSUser != null ? currentCMSUser.Name : string.Empty;
            return res;
        }

        /// <summary>
        /// 拍照积分登记提交（入库待审核，不直接积分），照 PosController.DoRegisterPosTicketBonus
        /// </summary>
        private static bool IsSelfMlg(PosTicketBonus entity, long userId)
        {
            return entity != null && userId > 0
                && entity.DataSource == PosTicketDataSource.MLG
                && entity.CreatorID == userId;
        }

        /// <summary>
        /// 跳过的本人猫管家单据不计入成功或失败。全部跳过时 Type 取 3，避免被当成全部成功或全部失败。
        /// </summary>
        private static void FillBatchResult(BatchResultCModel data, int listCount, int success, int err, int skipped)
        {
            data.SuccessCount = success;
            data.ErrCount = err;
            data.SkipCount = skipped;
            int actionable = listCount - skipped;
            if (actionable <= 0)
            {
                data.Type = 3;
                return;
            }
            if (success == actionable)
            {
                data.Type = 1;
                return;
            }
            if (err == actionable)
            {
                data.Type = 2;
                return;
            }
            data.Type = 3;
        }

        public static async Task<PosTicketBonusRegisterResponse> Register(PosTicketBonusRegisterRequest request, CMSUserSModel currentCMSUser)
        {
            PosTicketBonusRegisterResponse res = new PosTicketBonusRegisterResponse() { Data = new PosTicketBonusRegisterCModel() };
            // 照源站 DoRegisterPosTicketBonus 整体 try 包裹：任何未预期异常按失败返回而非 500
            try
            {
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(request.MallID))
            {
                res.Code = -1;
                res.Message = "没有权限";
                return res;
            }

            var mallCard = await mallCardRepo.GetByCardNoMobile(request.MallID, request.CardNoMobile);
            if (mallCard == null)
            {
                res.Code = -1;
                res.Message = "该会员卡号/手机号不存在";
                return res;
            }
            IUser userAgent = await ThirdPartContext.GetUserHelper(request.MallID);
            var card = await userAgent.GetMallCard(mallID: request.MallID, userID: mallCard.UID);
            if (card == null)
            {
                res.Code = -1;
                res.Message = "该会员卡不存在";
                return res;
            }
            if (request.TradeTime.HasValue && DateTime.Now < request.TradeTime.Value)
            {
                res.Code = -1;
                res.Message = "消费时间不能大于当前时间";
                return res;
            }
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            var day = mallconfig == null ? 7 : mallconfig.ConsumeDay;
            if (request.TradeTime.HasValue && request.TradeTime.Value.AddDays(day) < DateTime.Now)
            {
                res.Code = -1;
                res.Message = "消费时间超出有效期" + day + "天，操作失败！";
                return res;
            }
            if (request.ShopID.HasValue && request.Amount > 0 && request.TradeTime.HasValue)
            {
                var existBonus = await posTicketBonusRepo.CheckIsExist(request.MallID, card.UID, request.ShopID.Value, request.Amount, request.TradeTime.Value, request.DeviceID, request.SerialNo, request.Additional1, request.Additional2, request.PayType);
                if (existBonus != null)
                {
                    res.Code = -1;
                    res.Message = "拍照积分记录已存在，不能重复提交";
                    return res;
                }
            }

            var advanceConfig = await AdvanceConfigCache.GetAsync(request.MallID);
            // 猫管家代传（DataSource=MLG）只进待审：会员/判重等已在上方校验；POS 验真由后台审核通过时执行。
            // 后台自建登记（非 MLG）仍走 PreCheck。
            var registerVerifySnap = PosVerifyPersistSnapshot.None();
            var writeRegisterVerifySnap = false;
            if (request.DataSource != PosTicketDataSource.MLG)
            {
                var registerPreCheck = await PosSalesVerifyService.PreCheck(request.MallID, request.ShopID, request.TradeTime, request.Amount, request.SerialNo, request.DeviceID);
                if (!registerPreCheck.Ok)
                {
                    res.Code = -1;
                    res.Message = registerPreCheck.Message;
                    return res;
                }
                registerVerifySnap = registerPreCheck.Snapshot;
                writeRegisterVerifySnap = registerPreCheck.WriteSnapshot;
            }

            var exchangeRateItems = new List<ExchangeRateItem>();
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                exchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            Mc.ClientUser.Service.ContractModel.RegisterPosTicketBonusRequest sdkRequest = new Mc.ClientUser.Service.ContractModel.RegisterPosTicketBonusRequest()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                ShopName = request.ShopName,
                Amount = request.Amount,
                SerialNo = request.SerialNo,
                TradeTime = request.TradeTime,
                UID = card.UID,
                DeviceID = request.DeviceID,
                PayType = request.PayType,
                Additional1 = request.Additional1,
                Additional2 = request.Additional2,
                PosTicketPhoto = request.PosTicketPhotoList != null && request.PosTicketPhotoList.Count > 0 ? request.PosTicketPhotoList[0] : string.Empty,
                PosTicketPhotoList = request.PosTicketPhotoList,
                Desc = request.Desc,
                OpDesc = request.OpDesc,
                OrderTotalAmount = request.OrderTotalAmount,
                PromotionTotalAmount = request.PromotionTotalAmount,
                ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.ClientUser.Service.ContractModel.ConsumePayDModel>>(request.ConsumePayList),
                ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.ClientUser.Service.ContractModel.ConsumePromotionDModel>>(request.ConsumePromotionList),
                Currency = request.Currency,
                CurrencyAmount = request.CurrencyAmount,
                ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.ClientUser.Service.ContractModel.ExchangeRateItem>>(exchangeRateItems),
                DataSource = request.DataSource == PosTicketDataSource.MLG ? PosTicketDataSource.MLG : PosTicketDataSource.Other,
                CreatorID = currentCMSUser == null ? 0 : currentCMSUser.ID,
                Creator = currentCMSUser == null ? "" : currentCMSUser.Name
            };

            Mc.ClientUser.Service.ContractModel.RegisterPosTicketBonusResponse response = null;
            try
            {
                response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.RegisterPosTicketBonusAsync(sdkRequest);
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "操作失败，调用超时";
                return res;
            }
            if (response != null && response.Code == 1)
            {
                res.Data.ID = response.Data != null ? response.Data.ID : 0;
                // SDK 登记成功后回写 POS 验真快照（仅总开关开且走过验真时）
                if (writeRegisterVerifySnap && res.Data.ID > 0)
                {
                    try
                    {
                        await posTicketBonusRepo.UpdateOneAsync(
                            t => t.ID == res.Data.ID && t.MallID == request.MallID,
                            PosTicketBonusRepo.Update
                                .Set(t => t.PosVerifyResult, registerVerifySnap.PosVerifyResult)
                                .Set(t => t.PosVerifyMessage, registerVerifySnap.PosVerifyMessage)
                                .Set(t => t.PosVerifyShopCode, registerVerifySnap.PosVerifyShopCode)
                                .Set(t => t.IsMallReceiptSnapshot, registerVerifySnap.IsMallReceiptSnapshot));
                    }
                    catch
                    {
                        // 登记已成功；快照回写失败不回滚，避免误报失败
                    }
                }
                return res;
            }
            if (response != null)
            {
                res.Code = -1;
                res.Message = "操作失败，" + response.Message;
                return res;
            }
            // SDK 返回 null：不可误报成功（ResponseModel 默认 Code=1），照源站语义按失败返回
            res.Code = -1;
            res.Message = "操作失败，调用超时";
            return res;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
        }
    }
}
