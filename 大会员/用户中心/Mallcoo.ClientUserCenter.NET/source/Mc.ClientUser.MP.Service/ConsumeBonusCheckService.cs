using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using CMSUserSModel = Mc.MPUserIdentity.ContractModel.CMSUserSModel;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// 消费积分核查接口
    /// </summary>
    public static class ConsumeBonusCheckService
    {
        #region 仓储
        private static ConsumeBonusCheckRecordRepo consumeBonusCheckRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBonusCheckRecordRepo>();
            }
        }

        private static BonusDiscardReasonRepo bonusDiscardReasonRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusDiscardReasonRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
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

        private static Mc.ClientUser.ESRepository.ConsumeBonusCheckRecordRepo_ES consumeBonusCheckRecordRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.ConsumeBonusCheckRecordRepo_ES>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        #endregion

        public static async Task<ConsumeBonusCheckListResponse> List(ConsumeBonusCheckListRequest request)
        {
            ConsumeBonusCheckListResponse res = new ConsumeBonusCheckListResponse() { Data = new ConsumeBonusCheckListCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            int pageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            Tuple<List<ConsumeBonusCheckRecord>, long> data = null;
            //核查记录由 MQ 异步落库，无审核队列实时性要求，ES 通道不设首页降级例外
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_ConsumeBonusCheck"]);
            if (openEs)
            {
                data = await consumeBonusCheckRecordRepoEs.GetList(request.MallID, request.CheckStatus, request.ConsBonusOrigin, request.CardNo, request.Mobile, request.TradeSerialNo, request.ShopName, request.TradeTimeStart, request.TradeTimeEnd, request.CreateTimeStart, request.CreateTimeEnd, pageIndex, pageSize, request.UserID, request.ShopID, request.ProcessingOnly);
            }
            else
            {
                var filter = consumeBonusCheckRecordRepo.GetFilter(request.MallID, request.CheckStatus, request.ConsBonusOrigin, request.CardNo, request.Mobile, request.TradeSerialNo, request.ShopName, request.TradeTimeStart, request.TradeTimeEnd, request.CreateTimeStart, request.CreateTimeEnd, request.UserID, request.ShopID, request.ProcessingOnly);
                var list = await consumeBonusCheckRecordRepo.GetListByFilterAsync(filter, pageIndex, pageSize);
                long count = await consumeBonusCheckRecordRepo.CountAsync(filter);
                data = new Tuple<List<ConsumeBonusCheckRecord>, long>(list.ToList(), count);
            }

            res.Data.List = data.Item1;
            res.Data.PageIndex = pageIndex;
            res.Data.PageSize = pageSize;
            res.Data.TotalCount = data.Item2;
            res.Data.ProcessingCount = await consumeBonusCheckRecordRepo.CountAsync(consumeBonusCheckRecordRepo.GetProcessingFilter(request.MallID));
            return res;
        }

        public static async Task<ConsumeBonusCheckDetailResponse> Detail(ConsumeBonusCheckDetailRequest request)
        {
            ConsumeBonusCheckDetailResponse res = new ConsumeBonusCheckDetailResponse() { Data = new ConsumeBonusCheckDetailCModel() };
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

            var record = await consumeBonusCheckRecordRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID);
            if (record == null)
            {
                res.Code = -1;
                res.Message = "该记录不存在";
                return res;
            }

            res.Data.Record = record;
            if (record.ConsBonusHistoryID > 0)
            {
                var history = await consBonusHistoryRepo.GetAsync(t => t.ID == record.ConsBonusHistoryID && t.MallID == request.MallID, includeFieldExp: t => new { t.DeviceID });
                res.Data.DeviceID = history?.DeviceID;
            }

            var next = await consumeBonusCheckRecordRepo.GetNextWaitCheckAsync(
                request.MallID,
                record.CreateTime,
                record.ID,
                request.ConsBonusOrigin,
                request.CardNo,
                request.Mobile,
                request.TradeSerialNo,
                request.ShopName,
                request.TradeTimeStart,
                request.TradeTimeEnd,
                request.CreateTimeStart,
                request.CreateTimeEnd,
                request.UserID,
                request.ShopID,
                request.ProcessingOnly);
            res.Data.NextID = next != null ? next.ID : 0;

            if (record.UserID > 0)
            {
                var card = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == record.UserID && t.IsBindUser == true && t.Status == Status.Normal);
                if (card != null)
                {
                    res.Data.CurrentBonus = card.Bonus;
                }
            }
            return res;
        }

        public static async Task<ResponseModel<string>> Pass(ConsumeBonusCheckPassRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var now = DateTime.Now;
            // 处理中不可通过，避免预标记残留导致 MQ 回写失配
            var record = await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                t => t.ID == request.ID && t.MallID == request.MallID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck
                    && !t.ReturnProcessing && !t.DiscardProcessing,
                ConsumeBonusCheckRecordRepo.Update
                    .Set(t => t.CheckStatus, ConsumeBonusCheckStatus.Passed)
                    .Set(t => t.CheckUserID, currentCMSUser.ID)
                    .Set(t => t.CheckUserName, currentCMSUser.Name)
                    .Set(t => t.CheckTime, now)
                    .Set(t => t.UpdatorID, currentCMSUser.ID)
                    .Set(t => t.Updator, currentCMSUser.Name)
                    .Set(t => t.UpdateTime, now));
            if (record == null)
            {
                res.Code = -1;
                res.Message = "该记录已被处理、处理中或不存在";
                return res;
            }
            return res;
        }

        public static async Task<ResponseModel<string>> StartReturn(ConsumeBonusCheckStartReturnRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var now = DateTime.Now;
            // 与作废预标记互斥，且不可重复进入退货处理中
            var record = await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                t => t.ID == request.ID && t.MallID == request.MallID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck
                    && !t.ReturnProcessing && !t.DiscardProcessing,
                ConsumeBonusCheckRecordRepo.Update
                    .Set(t => t.ReturnProcessing, true)
                    .Set(t => t.CheckUserID, currentCMSUser.ID)
                    .Set(t => t.CheckUserName, currentCMSUser.Name)
                    .Set(t => t.CheckTime, now)
                    .Set(t => t.UpdatorID, currentCMSUser.ID)
                    .Set(t => t.Updator, currentCMSUser.Name)
                    .Set(t => t.UpdateTime, now));
            if (record == null)
            {
                res.Code = -1;
                res.Message = "该记录已被处理、处理中或不存在";
                return res;
            }
            return res;
        }

        public static async Task<ResponseModel<string>> ResetReturn(ConsumeBonusCheckResetReturnRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var now = DateTime.Now;
            // 重置退货/作废处理中预标记（悬挂兜底：跳转后未完成操作时可退回待核查）
            var record = await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                t => t.ID == request.ID && t.MallID == request.MallID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck && (t.ReturnProcessing || t.DiscardProcessing),
                ConsumeBonusCheckRecordRepo.Update
                    .Set(t => t.ReturnProcessing, false)
                    .Set(t => t.DiscardProcessing, false)
                    .Set(t => t.DiscardReasonID, 0)
                    .Set(t => t.DiscardReasonName, null)
                    .Set(t => t.UpdatorID, currentCMSUser.ID)
                    .Set(t => t.Updator, currentCMSUser.Name)
                    .Set(t => t.UpdateTime, now));
            if (record == null)
            {
                res.Code = -1;
                res.Message = "该记录不在处理中";
                return res;
            }
            return res;
        }

        public static async Task<ResponseModel<string>> Discard(ConsumeBonusCheckDiscardRequest request, CMSUserSModel currentCMSUser)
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
                var reasonConfig = await bonusDiscardReasonRepo.GetAsync(t => t.MallID == request.MallID);
                var reasonItem = reasonConfig?.ReasonList?.FirstOrDefault(x => x.ID == request.DiscardReasonID && x.IsEnable);
                if (reasonItem == null)
                {
                    res.Code = -1;
                    res.Message = "请选择有效的作废原因";
                    return res;
                }

                // 预标记（原子）：待核查 → 作废处理中；与退货预标记互斥
                var now = DateTime.Now;
                var marked = await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                    t => t.ID == request.ID && t.MallID == request.MallID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck
                        && !t.ReturnProcessing && !t.DiscardProcessing,
                    ConsumeBonusCheckRecordRepo.Update
                        .Set(t => t.DiscardProcessing, true)
                        .Set(t => t.DiscardReasonID, request.DiscardReasonID)
                        .Set(t => t.DiscardReasonName, reasonItem.ReasonName)
                        .Set(t => t.CheckUserID, currentCMSUser.ID)
                        .Set(t => t.CheckUserName, currentCMSUser.Name)
                        .Set(t => t.CheckTime, now)
                        .Set(t => t.UpdatorID, currentCMSUser.ID)
                        .Set(t => t.Updator, currentCMSUser.Name)
                        .Set(t => t.UpdateTime, now));
                if (marked == null)
                {
                    res.Code = -1;
                    res.Message = "该记录已被处理、处理中或不存在";
                    return res;
                }

                // 调仅作废接口（CRMType 5/6）：有 TradeNo 强单号，否则弱单号（对齐发放/CRM3ReturnConsumeTac）
                var req = new ConsumeDiscardRequest
                {
                    UID = marked.UserID,
                    UpdatorID = currentCMSUser.ID,
                    Updator = currentCMSUser.Name,
                    Remark = reasonItem.ReasonName
                };
                if (!string.IsNullOrWhiteSpace(marked.TradeNo))
                {
                    req.SerialNumberStrong = new SerialNumberStrong
                    {
                        MallID = marked.MallID,
                        ShopID = marked.ShopID ?? 0,
                        ShopCode = marked.ShopCode,
                        TradeNo = marked.TradeNo
                    };
                }
                else
                {
                    if (!marked.TradeTime.HasValue)
                    {
                        await ResetDiscardProcessingAsync(request.ID, request.MallID);
                        res.Code = -1;
                        res.Message = "消费时间为空，无法按弱单号作废";
                        return res;
                    }
                    var cbh = await consBonusHistoryRepo.GetAsync(t => t.ID == marked.ConsBonusHistoryID);
                    req.SerialNumberWeak = new SerialNumberWeak
                    {
                        MallID = marked.MallID,
                        ShopID = marked.ShopID ?? 0,
                        ShopCode = marked.ShopCode,
                        Amount = marked.Amount,
                        TradeTime = marked.TradeTime.Value,
                        DeviceID = cbh?.DeviceID ?? "",
                        TradeSerialNo = marked.TradeSerialNo ?? ""
                    };
                }
                var rpcRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ConsumeDiscardAsync(req);
                if (rpcRes == null || rpcRes.Code != CodeEnum.Success.GetValue())
                {
                    // 失败重置预标记，退回待核查保持可操作
                    await ResetDiscardProcessingAsync(request.ID, request.MallID);
                    res.Code = -1;
                    res.Message = rpcRes == null ? "作废服务调用失败" : rpcRes.Message;
                    return res;
                }

                res.Message = "作废已提交，处理中，请稍后刷新查看结果";
                return res;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
        }

        public static async Task<ConsumeBonusCheckExportResponse> Export(ConsumeBonusCheckExportRequest request, CMSUserSModel currentCMSUser)
        {
            ConsumeBonusCheckExportResponse res = new ConsumeBonusCheckExportResponse() { Data = new ConsumeBonusCheckExportCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_ConsumeBonusCheck"]);
            long count = 0;
            if (openEs)
            {
                var data = await consumeBonusCheckRecordRepoEs.GetListExport(request.MallID, request.CheckStatus, request.ConsBonusOrigin, request.CardNo, request.Mobile, request.TradeSerialNo, request.ShopName, request.TradeTimeStart, request.TradeTimeEnd, request.CreateTimeStart, request.CreateTimeEnd, 1, null, request.UserID, request.ShopID, request.ProcessingOnly);
                count = data.Item2;
            }
            else
            {
                var filter = consumeBonusCheckRecordRepo.GetFilter(request.MallID, request.CheckStatus, request.ConsBonusOrigin, request.CardNo, request.Mobile, request.TradeSerialNo, request.ShopName, request.TradeTimeStart, request.TradeTimeEnd, request.CreateTimeStart, request.CreateTimeEnd, request.UserID, request.ShopID, request.ProcessingOnly);
                count = await consumeBonusCheckRecordRepo.CountAsync(filter);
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

            var vm = new SearchConsumeBonusCheckViewModel
            {
                MallID = request.MallID,
                CheckStatus = request.CheckStatus,
                ConsBonusOrigin = request.ConsBonusOrigin,
                CardNo = request.CardNo,
                Mobile = request.Mobile,
                UserID = request.UserID,
                TradeSerialNo = request.TradeSerialNo,
                ShopName = request.ShopName,
                ShopID = request.ShopID,
                TradeTimeStart = request.TradeTimeStart,
                TradeTimeEnd = request.TradeTimeEnd,
                CreateTimeStart = request.CreateTimeStart,
                CreateTimeEnd = request.CreateTimeEnd,
                ProcessingOnly = request.ProcessingOnly,
                Count = count
            };
            var searchModelJson = JsonConvert.SerializeObject(vm);

            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = currentCMSUser.ID;
            exportexcel.MallID = request.MallID;
            exportexcel.ExportType = 130;
            exportexcel.FilterExp = searchModelJson;
            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);

            var taskEntuty = new MpExportBusTask()
            {
                MallID = request.MallID,
                BusinessType = 7,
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

        private static async Task ResetDiscardProcessingAsync(long id, long mallID)
        {
            await consumeBonusCheckRecordRepo.FindOneAndUpdateAsync(
                t => t.ID == id && t.MallID == mallID && t.CheckStatus == ConsumeBonusCheckStatus.WaitCheck && t.DiscardProcessing,
                ConsumeBonusCheckRecordRepo.Update
                    .Set(t => t.DiscardProcessing, false)
                    .Set(t => t.DiscardReasonID, 0)
                    .Set(t => t.DiscardReasonName, null)
                    .Set(t => t.UpdateTime, DateTime.Now));
        }
    }
}
