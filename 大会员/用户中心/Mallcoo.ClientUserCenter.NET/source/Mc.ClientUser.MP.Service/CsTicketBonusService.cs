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
    /// 客服台积分接口
    /// </summary>
    public static class CsTicketBonusService
    {
        #region 仓储
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }

        private static Mc.ClientUser.ESRepository.CsTicketBonusRepo_ES csTicketBonusRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.CsTicketBonusRepo_ES>();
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

        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private static ShopReceiptTemplateRepo shopReceiptTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopReceiptTemplateRepo>();
            }
        }

        private static UserReceiptDiscernRepo userReceiptDiscernRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserReceiptDiscernRepo>();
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

        private static AIReceiptVerifyBusiness _AIReceiptVerifyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
            }
        }
        #endregion

        public static async Task<CsTicketBonusListResponse> List(CsTicketBonusListRequest request)
        {
            CsTicketBonusListResponse res = new CsTicketBonusListResponse() { Data = new CsTicketBonusListCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(request.MallID);
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID, includeFieldExp: t => new { t.IsOpenCsTicketBonusReceiptDiscern });
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern && mallConfig != null && mallConfig.IsOpenCsTicketBonusReceiptDiscern)
            {
                res.Data.IsOpenCsTicketBonusReceiptDiscern = true;
            }

            int pageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            Tuple<List<CsTicketBonus>, long> data = null;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_CsTicketBonus"]);
            //R2024060525262：首页且录入时间7天以内查询需要实时性查库；否则走ES查询
            if (openEs)
            {
                if (pageIndex == 1)
                {
                    if (request.ApplyTimeStart.HasValue && request.ApplyTimeEnd.HasValue && (request.ApplyTimeEnd.Value - request.ApplyTimeStart.Value).TotalDays <= 7)
                    {
                        openEs = false;
                    }
                }
            }

            if (openEs)
            {
                data = await csTicketBonusRepoEs.GetList(request.MallID, request.CardNo, request.Mobile, request.ApplyTimeStart, request.ApplyTimeEnd, request.Status, request.VerifyErrCode, request.IsAIReceiptDiscern, request.PayType, request.ConsumePayList, pageIndex, pageSize);
            }
            else
            {
                data = await csTicketBonusRepo.GetTupleList(request.MallID, request.CardNo, request.Mobile, request.ApplyTimeStart, request.ApplyTimeEnd, request.Status, request.VerifyErrCode, request.IsAIReceiptDiscern, request.PayType, request.ConsumePayList, pageIndex, pageSize);
            }
            var list = data.Item1;
            var count = (int)data.Item2;

            res.Data.List = list;
            res.Data.PageIndex = pageIndex;
            res.Data.PageSize = pageSize;
            res.Data.TotalCount = count;
            return res;
        }

        public static async Task<CsTicketBonusExportResponse> Export(CsTicketBonusExportRequest request, CMSUserSModel currentCMSUser)
        {
            CsTicketBonusExportResponse res = new CsTicketBonusExportResponse() { Data = new CsTicketBonusExportCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_CsTicketBonus"]);
            long count = 0;
            if (openEs)
            {
                var data = await csTicketBonusRepoEs.GetListExport(request.MallID, request.CardNo, request.Mobile, request.ApplyTimeStart, request.ApplyTimeEnd, request.Status, request.VerifyErrCode, request.IsAIReceiptDiscern, request.PayType, request.ConsumePayList, 1, null);
                count = data.Item2;
            }
            else
            {
                count = await csTicketBonusRepo.GetCount(request.MallID, request.CardNo, request.Mobile, request.ApplyTimeStart, request.ApplyTimeEnd, request.Status, request.VerifyErrCode, request.IsAIReceiptDiscern, request.PayType, request.ConsumePayList);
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
            if (count > 0)
            {
                SearchCsTicketBonusViewModel vm = new SearchCsTicketBonusViewModel
                {
                    MallID = request.MallID,
                    CardNo = request.CardNo,
                    Mobile = request.Mobile,
                    ApplyTimeStart = request.ApplyTimeStart,
                    ApplyTimeEnd = request.ApplyTimeEnd,
                    Status = request.Status,
                    ConsumePayList = request.ConsumePayList,
                    IsAIReceiptDiscern = request.IsAIReceiptDiscern,
                    IsOpenCsTicketBonusReceiptDiscern = request.IsOpenCsTicketBonusReceiptDiscern,
                    PayType = request.PayType,
                    VerifyErrCode = request.VerifyErrCode,
                    Count = count
                };
                var searchModelJson = JsonConvert.SerializeObject(vm);
                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = currentCMSUser.ID;
                exportexcel.MallID = request.MallID;
                exportexcel.ExportExcelType = ExportExcelType.CsTicketBonusList;
                exportexcel.FilterExp = searchModelJson;
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                var taskEntuty = new Mc.ClientUser.Entity.Task.MpExportBusTask()
                {
                    MallID = request.MallID,
                    BusinessType = 6,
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
            else
            {
                res.Code = -1;
                res.Message = "没有可以导出的数据";
                return res;
            }
        }

        public static async Task<CsTicketBonusEditResponse> Edit(CsTicketBonusEditRequest request, CMSUserSModel currentCMSUser)
        {
            CsTicketBonusEditResponse res = new CsTicketBonusEditResponse() { Data = new CsTicketBonusEditCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var advanceConfig = await AdvanceConfigCache.GetAsync(request.MallID);
            res.Data.PosSalesVerifyEnabled = AdvanceConfigCache.IsPosSalesVerifyEnabled(advanceConfig);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                res.Data.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                res.Data.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            var currentuser = "";
            if (request.ID > 0)
            {
                var model = await csTicketBonusRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID);
                res.Data.Model = model;
                if (model != null)
                {
                    currentuser = model.Approver;

                    if (model.ExchangeRateItems != null && model.ExchangeRateItems.Count() > 0)
                    {
                        res.Data.ExchangeRateItems = model.ExchangeRateItems;
                    }
                }
            }
            res.Data.CurrentUser = !string.IsNullOrEmpty(currentuser) ? currentuser : currentCMSUser.Name;

            var rvConfig = await _AIReceiptVerifyBusiness.GetReceiptVerifyConfig(request.MallID);
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID, includeFieldExp: t => new { t.IsOpenCsTicketBonusReceiptDiscern, t.IsOpenGetUserBonusHistory, t.IsCsTicketBonusAboveAmountUploadImage, t.CsTicketBonusAboveAmount, t.ConsumeAmountRemind });
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern && mallConfig != null && mallConfig.IsOpenCsTicketBonusReceiptDiscern)
            {
                res.Data.IsOpenCsTicketBonusReceiptDiscern = true;
            }

            if (mallConfig != null && mallConfig.IsOpenGetUserBonusHistory)
            {
                res.Data.IsGetUserBonusHistory = true;
            }

            if (mallConfig != null && mallConfig.IsCsTicketBonusAboveAmountUploadImage)
            {
                res.Data.IsCsTicketBonusAboveAmountUploadImage = mallConfig.IsCsTicketBonusAboveAmountUploadImage;
                res.Data.CsTicketBonusAboveAmount = mallConfig.CsTicketBonusAboveAmount;
            }

            res.Data.ConsumeAmountRemind = mallConfig == null ? 0 : mallConfig.ConsumeAmountRemind;
            return res;
        }

        public static async Task<CsTicketBonusDetailResponse> Detail(CsTicketBonusDetailRequest request, CMSUserSModel currentCMSUser)
        {
            CsTicketBonusDetailResponse res = new CsTicketBonusDetailResponse() { Data = new CsTicketBonusDetailCModel() };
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

            var advanceConfig = await AdvanceConfigCache.GetAsync(request.MallID);
            res.Data.PosSalesVerifyEnabled = AdvanceConfigCache.IsPosSalesVerifyEnabled(advanceConfig);
            if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
            {
                res.Data.AmountSupportForeign = advanceConfig.AmountSupportForeign;
                res.Data.ExchangeRateItems = advanceConfig.ExchangeRateItems;
            }

            var model = await csTicketBonusRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID);
            if (model == null)
            {
                res.Code = -1;
                res.Message = "该记录不存在";
                return res;
            }
            res.Data.Model = model;

            var currentuser = model.Approver;

            if (model.ExchangeRateItems != null && model.ExchangeRateItems.Count() > 0)
            {
                res.Data.ExchangeRateItems = model.ExchangeRateItems;
            }
            res.Data.CurrentUser = !string.IsNullOrEmpty(currentuser) ? currentuser : currentCMSUser.Name;
            return res;
        }

        public static async Task<CsTicketBonusDoEditResponse> DoEdit(CsTicketBonusDoEditRequest request, CMSUserSModel currentCMSUser)
        {
            CsTicketBonusDoEditResponse res = new CsTicketBonusDoEditResponse() { Data = new CsTicketBonusDoEditCModel() };
            bool flag = false;
            try
            {
                if (request == null || request.MallID == 0)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }
                if (!request.ShopID.HasValue || request.ShopID.Value <= 0)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "请选择消费店铺";
                    return res;
                }
                if (!request.Amount.HasValue)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "请填写消费金额";
                    return res;
                }

                var model = new CsTicketBonus
                {
                    ID = request.ID,
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    ShopName = request.ShopName,
                    Amount = request.Amount.Value,
                    TradeTime = request.TradeTime,
                    SerialNo = request.SerialNo,
                    DeviceID = request.DeviceID,
                    Desc = request.Desc,
                    OpDesc = request.OpDesc,
                    PayType = request.PayType,
                    OrderTotalAmount = request.OrderTotalAmount,
                    PromotionTotalAmount = request.PromotionTotalAmount,
                    ConsumePayList = request.ConsumePayList,
                    ConsumePromotionList = request.ConsumePromotionList,
                    CsTicketPhoto = request.CsTicketPhoto,
                    CsTicketPhotoList = request.CsTicketPhotoList,
                    Currency = request.Currency,
                    CurrencyAmount = request.CurrencyAmount
                };

                var mallCard = await mallCardRepo.GetByCardNoMobile(model.MallID, request.CardNoMobile);
                if (mallCard == null)
                {
                    res.Code = -1;
                    res.Message = "该会员卡号/手机号不存在";
                    return res;
                }

                IUser userAgent = await ThirdPartContext.GetUserHelper(model.MallID);
                var card = await userAgent.GetMallCard(mallID: model.MallID, userID: mallCard.UID);

                if (card == null)
                {
                    res.Code = -1;
                    res.Message = "该会员卡不存在";
                    return res;
                }
                if (model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                {
                    res.Code = -1;
                    res.Message = "消费时间不能大于当前时间";
                    return res;
                }

                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == model.MallID);
                int day = 7;
                if (mallconfig != null)
                {
                    day = mallconfig.ConsumeDay;
                }

                var advanceConfig = await AdvanceConfigCache.GetAsync(request.MallID);
                var posSalesVerifyEnabled = AdvanceConfigCache.IsPosSalesVerifyEnabled(advanceConfig);
                List<ExchangeRateItem> exchangeRateItems = new List<ExchangeRateItem>();
                if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
                {
                    exchangeRateItems = advanceConfig.ExchangeRateItems;
                }

                CsTicketBonus csTicketBonus = null;
                if (model.ID <= 0)
                {
                    if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < DateTime.Now)
                    {
                        res.Code = -1;
                        res.Message = "消费时间超出有效期" + day + "天，操作失败！";
                        return res;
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
                            res.Code = -1;
                            res.Message = "消费时间超出有效期" + day + "天，操作失败！";
                            return res;
                        }

                        model.CsTicketBonusIncNo = csTicketBonus.CsTicketBonusIncNo;
                    }
                }

                if (csTicketBonus != null && csTicketBonus.ExchangeRateItems != null && csTicketBonus.ExchangeRateItems.Count() > 0)
                {
                    exchangeRateItems = csTicketBonus.ExchangeRateItems;
                }

                // 方案 β：总开关 PosSalesVerifyEnabled ∧ 店铺 IsMallReceipt 才预检+验真；总开关 OFF 不读模板门控、不写快照、忽略 Force
                var forceSubmit = posSalesVerifyEnabled && request.ForceSubmit;
                var verifySnap = PosVerifyPersistSnapshot.None();
                var writeVerifySnap = false;
                if (posSalesVerifyEnabled)
                {
                    ShopReceiptTemplate tpl = null;
                    try
                    {
                        tpl = await shopReceiptTemplateRepo.GetAsync(t => t.MallID == request.MallID && t.ShopID == model.ShopID && t.Status == Status.Normal);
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
                        if (vr.Result == PosSalesVerifyResult.Fail && !forceSubmit)
                        {
                            res.Code = -1;
                            res.Message = vr.Message ?? "POS验真未通过，请核对流水号、机号、金额与消费时间";
                            return res;
                        }
                        verifySnap = PosVerifyPersistSnapshot.FromOutcome(shopCode, vr);
                        writeVerifySnap = true;
                    }
                }
                if (writeVerifySnap)
                {
                    model.IsForceSubmit = forceSubmit && verifySnap.PosVerifyResult == PosVerifyPersistResult.Fail;
                    model.PosVerifyResult = verifySnap.PosVerifyResult;
                    model.PosVerifyMessage = verifySnap.PosVerifyMessage;
                    model.PosVerifyShopCode = verifySnap.PosVerifyShopCode;
                    model.IsMallReceiptSnapshot = verifySnap.IsMallReceiptSnapshot;
                }

                Mc.Consume.Service.ContractModel.ConsumeRequestV2 consumeRequest = new Mc.Consume.Service.ContractModel.ConsumeRequestV2()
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
                    OpreateUserID = currentCMSUser.ID,
                    OpreateUserName = currentCMSUser.Name,
                    RefID = model.CsTicketBonusIncNo.ToString(),
                    Desc = model.Desc,
                    PayType = model.PayType,
                    TotalAmount = model.OrderTotalAmount,
                    PromotionAmount = model.PromotionTotalAmount,
                    ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(model.ConsumePayList),
                    ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(model.ConsumePromotionList),
                    ConsumePhotoList = model.CsTicketPhotoList,
                    BusinessSourceID = 204,

                    Currency = model.Currency,
                    CurrencyAmount = model.CurrencyAmount,
                    ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.Consume.Service.ContractModel.ExchangeRateItem>>(exchangeRateItems),
                };

                Mc.Consume.Service.ContractModel.ConsumeResponse response = null;
                bool isTimeoutErr = false;
                try
                {
                    response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(consumeRequest);
                }
                catch (Exception)
                {
                    isTimeoutErr = true;
                }
                if (isTimeoutErr || (response != null && response.Code == 1))
                {
                    if (model.ID > 0)
                    {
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
                                .Set(t => t.ApproverID, currentCMSUser.ID)
                                .Set(t => t.Approver, currentCMSUser.Name)

                                .Set(t => t.Currency, model.Currency)
                                .Set(t => t.CurrencyAmount, model.CurrencyAmount)
                                .Set(t => t.ExchangeRateItems, exchangeRateItems)
                                ;
                            }
                            else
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
                                    .Set(t => t.ApprovedTime, DateTime.Now)
                                    .Set(t => t.ApproverID, currentCMSUser.ID)
                                    .Set(t => t.Approver, currentCMSUser.Name)
                                    .Set(t => t.Currency, model.Currency)
                                    .Set(t => t.CurrencyAmount, model.CurrencyAmount)
                                    .Set(t => t.ExchangeRateItems, csTicketBonus.ExchangeRateItems != null && csTicketBonus.ExchangeRateItems.Count() > 0 ? csTicketBonus.ExchangeRateItems : exchangeRateItems)
                                    ;
                            }
                            if (writeVerifySnap)
                            {
                                csUpdate = csUpdate
                                    .Set(t => t.IsForceSubmit, model.IsForceSubmit)
                                    .Set(t => t.PosVerifyResult, model.PosVerifyResult)
                                    .Set(t => t.PosVerifyMessage, model.PosVerifyMessage)
                                    .Set(t => t.PosVerifyShopCode, model.PosVerifyShopCode)
                                    .Set(t => t.IsMallReceiptSnapshot, model.IsMallReceiptSnapshot);
                            }

                            await csTicketBonusRepo.UpdateOneAsync(t => t.ID == csTicketBonus.ID, csUpdate);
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

                        model.ApprovedTime = DateTime.Now;
                        model.ApproverID = currentCMSUser.ID;
                        model.Approver = currentCMSUser.Name;
                        if (isTimeoutErr)
                        {
                            model.Status = PosTicketBonusStatus.Fail;
                            model.VerifyErrCode = 7;
                        }

                        model.ExchangeRateItems = exchangeRateItems;

                        await csTicketBonusRepo.InsertAsync(model);

                        if (!string.IsNullOrWhiteSpace(request.CheckCode))
                        {
                            var userRD = await userReceiptDiscernRepo.GetAsync(t => t.MallID == model.MallID && t.CheckCode == request.CheckCode && t.ReceiptOrigin == 1 && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                            if (userRD != null)
                            {
                                ReceiptDiscernResult rdrEntity = ModelConverter.ConvertObject<UserReceiptDiscern, ReceiptDiscernResult>(userRD);
                                rdrEntity.RefID = model.ID;
                                await receiptDiscernResultRepo.InsertAsync(rdrEntity);
                                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == model.ID, CsTicketBonusRepo.Update.Set(t => t.IsReceiptDiscern, true));
                            }
                        }
                        flag = true;
                    }
                }
                else
                {
                    if (response != null)
                    {
                        if (response.Code == 1001)
                        {
                            res.Code = -1;
                            res.Message = "已积分，不能重复积分";
                            res.Data.ConsumeCode = response.Code;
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
                res.Data.ConsumeCode = response == null ? 0 : response.Code;
                return res;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
        }

        public static async Task<CsTicketBonusReSubmitResponse> ReSubmit(CsTicketBonusReSubmitRequest request, CMSUserSModel currentCMSUser)
        {
            CsTicketBonusReSubmitResponse res = new CsTicketBonusReSubmitResponse() { Data = new CsTicketBonusDoEditCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            try
            {
                var csTicketBonus = await csTicketBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID);

                if (csTicketBonus != null)
                {
                    if (csTicketBonus.TradeTime.HasValue && DateTime.Now < csTicketBonus.TradeTime.Value)
                    {
                        res.Code = -1;
                        res.Message = "消费时间不能大于当前时间";
                        return res;
                    }

                    var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == csTicketBonus.MallID);
                    int day = 7;
                    if (mallconfig != null)
                    {
                        day = mallconfig.ConsumeDay;
                    }
                    if (csTicketBonus.TradeTime.HasValue && csTicketBonus.TradeTime.Value.AddDays(day) < csTicketBonus.CreateTime)
                    {
                        res.Code = -1;
                        res.Message = "消费时间超出有效期" + day + "天，操作失败！";
                        return res;
                    }

                    Mc.Consume.Service.ContractModel.ConsumeRequestV2 consumeRequest = new Mc.Consume.Service.ContractModel.ConsumeRequestV2()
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
                        OpreateUserID = currentCMSUser.ID,
                        OpreateUserName = currentCMSUser.Name,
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

                    var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(consumeRequest);

                    if (response.Code == 1)
                    {
                        await csTicketBonusRepo.UpdateOneAsync(t => t.ID == csTicketBonus.ID, CsTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.Approver, currentCMSUser.Name).Set(t => t.ApproverID, currentCMSUser.ID));
                    }
                    else
                    {
                        res.Code = -1;
                        res.Message = "积分操作失败，" + response.Message;
                        res.Data.ConsumeCode = response.Code;
                        res.Data.Reason = response.Message;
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

            res.Data.Approver = currentCMSUser.Name;
            res.Data.ApproverTime = DateTime.Now;
            return res;
        }

        public static async Task<CsTicketBonusBatchReSubmitResponse> BatchReSubmit(CsTicketBonusBatchReSubmitRequest request, CMSUserSModel currentCMSUser)
        {
            CsTicketBonusBatchReSubmitResponse res = new CsTicketBonusBatchReSubmitResponse() { Data = new BatchResultCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            int isSuccessNumber = 0;
            int isErrNumber = 0;
            try
            {
                if (request.IDList != null && request.IDList.Count > 0)
                {
                    foreach (var item in request.IDList)
                    {
                        var csTicketBonus = await csTicketBonusRepo.GetAsync(x => x.ID == item && x.MallID == request.MallID);

                        if (csTicketBonus != null)
                        {
                            if (csTicketBonus.TradeTime.HasValue && DateTime.Now < csTicketBonus.TradeTime.Value)
                            {
                                isErrNumber = isErrNumber + 1;
                                continue;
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
                            }

                            Mc.Consume.Service.ContractModel.ConsumeRequestV2 consumeRequest = new Mc.Consume.Service.ContractModel.ConsumeRequestV2()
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
                                OpreateUserID = currentCMSUser.ID,
                                OpreateUserName = currentCMSUser.Name,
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

                            var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(consumeRequest);

                            if (response.Code == 1)
                            {
                                isSuccessNumber = isSuccessNumber + 1;
                                await csTicketBonusRepo.UpdateOneAsync(t => t.ID == csTicketBonus.ID, CsTicketBonusRepo.Update.Set(t => t.ApprovedTime, DateTime.Now).Set(t => t.Approver, currentCMSUser.Name).Set(t => t.ApproverID, currentCMSUser.ID));
                            }
                            else
                            {
                                isErrNumber = isErrNumber + 1;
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
                if (isSuccessNumber == request.IDList.Count)
                {
                    res.Data.Type = 1;
                }
                else if (isErrNumber == request.IDList.Count)
                {
                    res.Data.Type = 2;
                }
                else
                {
                    res.Data.Type = 3;
                    res.Data.SuccessCount = isSuccessNumber;
                    res.Data.ErrCount = isErrNumber;
                }
                return res;
            }
            res.Data.Type = 1;
            return res;
        }

        public static async Task<ResponseModel<string>> ExtSave(CsTicketBonusExtSaveRequest request)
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

                var entity = await csTicketBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID);
                if (entity == null)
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

                var posUpdate = CsTicketBonusRepo.Update
                                .Set(t => t.OpDesc, request.OpDesc);

                var csTicketBonus = await csTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == request.ID, posUpdate);
                if (csTicketBonus == null)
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

        public static async Task<CsConsumeBonusCheckResponse> ConsumeBonusCheck(CsConsumeBonusCheckRequest request, CMSUserSModel currentCMSUser)
        {
            CsConsumeBonusCheckResponse res = new CsConsumeBonusCheckResponse() { Data = new CsConsumeBonusCheckCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            try
            {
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

                var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == request.MallID);
                int day = 7;
                if (mallconfig != null)
                {
                    day = mallconfig.ConsumeDay;
                }

                if (request.ID <= 0)
                {
                    if (request.TradeTime.HasValue && request.TradeTime.Value.AddDays(day) < DateTime.Now)
                    {
                        res.Code = -1;
                        res.Message = "消费时间超出有效期" + day + "天，操作失败！";
                        return res;
                    }
                }
                else
                {
                    var csTicketBonus = await csTicketBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID);
                    if (csTicketBonus != null)
                    {
                        if (request.TradeTime.HasValue && request.TradeTime.Value.AddDays(day) < csTicketBonus.CreateTime)
                        {
                            res.Code = -1;
                            res.Message = "消费时间超出有效期" + day + "天，操作失败！";
                            return res;
                        }
                    }
                }

                Mc.ClientUser.Service.ContractModel.ConsumeBonusCheckResquest checkRequest = new Mc.ClientUser.Service.ContractModel.ConsumeBonusCheckResquest()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID ?? request.ShopID.Value,
                    Amount = request.Amount,
                    TradeSerialNo = request.SerialNo,
                    TradeTime = request.TradeTime.Value,
                    UserID = card.UID,
                    DeviceID = request.DeviceID,
                    Desc = request.Desc,
                    OpreateUserID = currentCMSUser.ID,
                    OpreateUserName = currentCMSUser.Name,
                    PayType = request.PayType,
                    TotalAmount = request.OrderTotalAmount,
                    PromotionAmount = request.PromotionTotalAmount,
                    ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayModel>, List<Mc.ClientUser.Service.ContractModel.ConsumePay>>(request.ConsumePayList),
                    ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionModel>, List<Mc.ClientUser.Service.ContractModel.ConsumePromotion>>(request.ConsumePromotionList),
                    ConsumePhotoList = request.CsTicketPhotoList,
                    BusinessSourceID = 204,
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ConsumeBonusCheckAsync(checkRequest);
                if (response == null)
                {
                    res.Code = -1;
                    res.Message = "积分操作失败，接口返回异常";
                    return res;
                }
                if (response.Code != 1)
                {
                    res.Code = -1;
                    res.Message = "积分操作失败，" + response.Message;
                    res.Data.CheckCode = response.Code;
                    res.Data.CheckMsg = response.Message;
                    return res;
                }
                if (response.Data == null)
                {
                    res.Code = -1;
                    res.Message = "积分操作失败，接口返回异常";
                    return res;
                }

                res.Data.CheckCode = 1;
                res.Data.Bonus = response.Data.Bonus;
                return res;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "系统异常：" + ex.Message;
                return res;
            }
        }

        public static async Task<ShopSearchResponse> ShopSearch(ShopSearchRequest request)
        {
            ShopSearchResponse res = new ShopSearchResponse() { Data = new ShopSearchCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (string.IsNullOrEmpty(request.Name))
            {
                res.Data.List = new List<ShopSearchItemCModel>();
                res.Data.Total = 0;
                return res;
            }

            var shopList = await shopRepo.GetShopListByCondition(request.MallID, null, null, request.Name);
            // 商场配置：不参与积分商户/强单号商户标记（与标准后台 GetShopList 一致）
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            var dataList = new List<ShopSearchItemCModel>();
            if (shopList != null && shopList.Count > 0)
            {
                foreach (var shop in shopList)
                {
                    var isBonusShop = true;
                    if (mallConfig != null && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Count > 0 && mallConfig.NotPosTicketBonusShopList.Contains(shop.ID))
                    {
                        isBonusShop = false;
                    }
                    var isStrongSerialNumberShop = false;
                    if (mallConfig != null && mallConfig.StrongSerialNumberShopList != null && mallConfig.StrongSerialNumberShopList.Count > 0 && mallConfig.StrongSerialNumberShopList.Contains(shop.ID))
                    {
                        isStrongSerialNumberShop = true;
                    }
                    dataList.Add(new ShopSearchItemCModel
                    {
                        ID = shop.ID,
                        Name = shop.Name,
                        ShopCode = shop.ShopCode,
                        Logo = shop.Logo ?? "",
                        IsBonusShop = isBonusShop,
                        IsStrongSerialNumberShop = isStrongSerialNumberShop
                    });
                }
            }
            res.Data.List = dataList;
            res.Data.Total = shopList == null ? 0 : shopList.Count;
            return res;
        }

        /// <summary>
        /// 同小票积分历史查询（店铺+流水号，录入页防重复提示用）
        /// </summary>
        public static async Task<SameReceiptHistoryResponse> GetSameReceiptHistory(SameReceiptHistoryRequest request)
        {
            SameReceiptHistoryResponse res = new SameReceiptHistoryResponse() { Data = new SameReceiptHistoryCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.ShopID <= 0 || string.IsNullOrWhiteSpace(request.SerialNo))
            {
                res.Data.HasHistory = false;
                return res;
            }
            var latest = await csTicketBonusRepo.GetSameReceiptAsync(request.MallID, request.ShopID, request.SerialNo);
            if (latest == null)
            {
                res.Data.HasHistory = false;
                return res;
            }
            res.Data.HasHistory = true;
            res.Data.CreateTime = latest.CreateTime;
            res.Data.Approver = latest.Approver;
            res.Data.PhotoList = latest.CsTicketPhotoList ?? (string.IsNullOrEmpty(latest.CsTicketPhoto) ? null : new List<string> { latest.CsTicketPhoto });
            return res;
        }
    }
}
