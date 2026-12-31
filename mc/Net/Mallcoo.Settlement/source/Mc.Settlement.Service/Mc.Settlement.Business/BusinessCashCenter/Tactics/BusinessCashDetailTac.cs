using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mc.Settlement.Cache;
using Mc.Settlement.Code;
using Mc.Settlement.Entity;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Service.ContractModel;
using MongoDB.Driver;

namespace Mc.Settlement.Business.BusinessCashCenter.Tactics
{
    /// <summary>
    /// 资金占用
    /// </summary>
    public class BusinessCashDetailTac : BusinessCashSuper
    {
        private readonly BusinessCashDetailRepository _businessCashDetailRepository;
        private readonly CashPoolingRepository _cashPoolingRepository;
        private readonly AutoIncrementedRepository _autoIncrementedRepository;
        private readonly UniqueIndexCache _uniqueIndexCache;
        private readonly Occupy_ONSRepository _occupy_ONSRepository;
        private readonly CashBusinessRepository _cashBusinessRepository;

        public BusinessCashDetailTac(UniqueIndexCache uniqueIndexCache, Occupy_ONSRepository occupy_ONSRepository, CashBusinessRepository cashBusinessRepository, BusinessCashDetailRepository businessCashDetailRepository, CashPoolingRepository cashPoolingRepository, AutoIncrementedRepository autoIncrementedRepository)
        {
            _businessCashDetailRepository = businessCashDetailRepository;
            _cashPoolingRepository = cashPoolingRepository;
            _autoIncrementedRepository = autoIncrementedRepository;
            _occupy_ONSRepository = occupy_ONSRepository;
            _uniqueIndexCache = uniqueIndexCache;
            _cashBusinessRepository = cashBusinessRepository;
        }



        public override async Task<ResponseModel> Ensure(EnsureUseRequest request)
        {
            ResponseModel res = new ResponseModel();
            var bcdOriginal = await _businessCashDetailRepository.GetAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID, readPreference: ReadPreference.PrimaryPreferred);
            if (bcdOriginal != null && bcdOriginal.TransactionStatus != Enum.TransactionStatus.Unkonw)
            {
                return res;
            }
            if (request.TransactionStatus == Enum.TransactionStatus.Commit)
            {
                var bcd = await _businessCashDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID && t.TransactionStatus != Enum.TransactionStatus.Commit && t.TransactionStatus != Enum.TransactionStatus.RollBack, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.TransactionStatus), Enum.TransactionStatus.Commit));
            }
            else if (request.TransactionStatus == Enum.TransactionStatus.RollBack)
            {
                var bcd = await _businessCashDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID && t.TransactionStatus != Enum.TransactionStatus.Commit && t.TransactionStatus != Enum.TransactionStatus.RollBack, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.TransactionStatus), Enum.TransactionStatus.RollBack));
            }
            return res;
        }

        public override async Task<PreUseResponse> Pre(PreUseRequest request)
        {
            PreUseResponse res = new PreUseResponse();
            res.Data = new PreUseModel();
            var cp = await _cashPoolingRepository.GetAsync(t => t.MallID == request.MallID && t.Status == Enum.Status.Normal && t.CashPlatformID == request.CashPlatformID && t.MchNo == request.ISPNO);
            if (cp == null)
            {
                res.Code = SettlementCode.CashPoolingNotExsit.GetValue();
                res.Message = SettlementCode.CashPoolingNotExsit.GetDesc();
            }
            //幂等判断
            var bcd = await _businessCashDetailRepository.GetAsync(t => t.MallID == request.MallID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID);
            if (bcd != null)
            {
                res.Data.No = bcd.No;
                res.Data.AvailableMoney = cp.AvailableMoney;
                return res;
            }
            //商场资金池是否够用
            CashPooling checkcp = null;
            //资金占用
            if (request.PreType == Enum.PreType.Occupy)
            {
                checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == cp.ID && t.Status == Enum.Status.Normal && t.AvailableMoney >= request.Amount, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), -request.Amount)
               .Inc(nameof(CashPooling.LockMoney), request.Amount));

                if (checkcp == null)
                {
                    var cashpooling = await _cashPoolingRepository.GetAsync(t => t.ID == cp.ID && t.Status == Enum.Status.Normal);
                    res.Data.AvailableMoney = cashpooling.AvailableMoney;
                }
                else
                {
                    res.Data.AvailableMoney = checkcp.AvailableMoney;
                }
                if (checkcp == null)
                {
                    res.Code = SettlementCode.CashPoolingEmpty.GetValue();
                    res.Message = SettlementCode.CashPoolingEmpty.GetDesc();
                    return res;
                }
            }
            //资金占用返还
            else if (request.PreType == Enum.PreType.Return)
            {
                checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == cp.ID && t.Status == Enum.Status.Normal && t.OccupyMoney >= request.Amount, CashPoolingRepository.Update.Inc(nameof(CashPooling.OccupyMoney), -request.Amount));
                if (checkcp == null)
                {
                    res.Code = SettlementCode.CashPoolingOccupyMoneyEmpty.GetValue();
                    res.Message = SettlementCode.CashPoolingOccupyMoneyEmpty.GetDesc();
                    return res;
                }
            }
            //生成内部流水号
            var no = await _autoIncrementedRepository.GetIncValueAsync(0, "BusinessCashDetail", "NO");
            bcd = new Entity.BusinessCashDetail()
            {
                Amount = request.Amount,
                CashBusinessID = request.CashBusinessID,
                CashPlatformID = request.CashPlatformID,
                CashPoolingID = cp.ID,
                MchNo = cp.MchNo,
                MallID = request.MallID,
                OneBusRefNO = request.OneBusRefNO,
                TwoBusRefNO = request.TwoBusRefNO,
                OneBusRefID = request.OneBusRefID,

                OptionTime = request.OptionTime,
                RefID = request.RefID,
                Creator = request.Creator,
                CreatorID = request.CreatorID,
                No = no.ToString(),
                TransactionStatus = Enum.TransactionStatus.Unkonw,
                CurrentPoolingAvailableMoney = checkcp.AvailableMoney,
                CurrentPoolingOccupyMoney = checkcp.OccupyMoney,
            };
            if (request.PreType == Enum.PreType.Occupy)
            {
                bcd.OprationType = Enum.OprationType.Occupy;
            }
            else if (request.PreType == Enum.PreType.Return)
            {
                bcd.OprationType = Enum.OprationType.Return;
            }
            await _businessCashDetailRepository.InsertAsync(bcd, writeConcern: WriteConcern.Acknowledged);
            res.Data.No = bcd.No;
            return res;
        }
        public override async Task<ResponseModel> CheckTransactionStatus(Occupy_ONS onsmodel)
        {
            ResponseModel response=new ResponseModel ();
            var cb = await _cashBusinessRepository.GetAsync(t => t.ID == onsmodel.CashBusinessID);
            if (cb == null)
            {
                response.Code = 1;
                response.Message = "资金业务不存在";
                return response;
            }
            if (onsmodel.PreType == Enum.PreType.Occupy || onsmodel.PreType == Enum.PreType.Return)
            {

            }
            else if (onsmodel.PreType == Enum.PreType.Use || onsmodel.PreType == Enum.PreType.UseReturn)
            {

            }
            var bcd = await _businessCashDetailRepository.GetAsync(t => t.MallID == onsmodel.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == onsmodel.RefID, readPreference: ReadPreference.PrimaryPreferred);
            if (bcd != null && bcd.TransactionStatus != Enum.TransactionStatus.Unkonw)
            {
                response.Code = 2;
                return response;
            }
            try
            {
                string baseurl = onsmodel.Domain;// cb.Domain;
                Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(baseurl, timeout: 3000);

                CheckTransactionStatusRequest request = new CheckTransactionStatusRequest()
                {
                    MallID = onsmodel.MallID,
                    RefID = onsmodel.RefID
                };

                var res = await client.PostAsync<CheckTransactionStatusRequest, CheckTransactionStatusResponse>("Settlement/Check", request);
                if (res != null && res.Code == 1)
                {
                    if (res.Data == Enum.TransactionStatus.Commit)
                    {
                        await _businessCashDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == request.RefID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.TransactionStatus), Enum.TransactionStatus.Commit), writeConcern: WriteConcern.Acknowledged);
                        response.Code = 2;//TransactionStatus.CommitTransaction;
                        return response;
                    }
                    else if (res.Data == Enum.TransactionStatus.RollBack)
                    {
                        await _businessCashDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == request.RefID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.TransactionStatus), Enum.TransactionStatus.RollBack), writeConcern: WriteConcern.Acknowledged);
                        response.Code = 2;//TransactionStatus.CommitTransaction;
                        return response;
                    }
                    
                    response.Code = 1;//TransactionStatus.Unknow;
                    response.Message = "业务返回不存在的状态码，Code：" + res.Code + "Data:" + res.Data;

                    return response;
                }
                else
                {
                    response.Code = 1;
                    response.Message= "业务接口返回状态错误,code: " + res.Code + "msg: " + res.Message;
                    return response;
                    //_logger.LogError("业务接口返回状态错误,code:" + res.Code + "msg:" + res.Message);
                }

            }
            catch (Exception ex)
            {
                response.Code = 1;
                response.Message = ex.Message;
                return response;
                // _logger.LogError(ex.Message);
            }
            response.Code = 1;//TransactionStatus.Unknow;
            return response;
        }

        public override async Task MallSettlementEnsure(Occupy_ONS onsmodel)
        {
            if (_uniqueIndexCache.LockTake(2, onsmodel.MallID + onsmodel.CashBusinessID + onsmodel.RefID + "check"))
            {
                return;
            }
            CashPooling checkcp = null;
            var bcd = await _businessCashDetailRepository.GetAsync(t => t.MallID == onsmodel.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == onsmodel.RefID, readPreference: ReadPreference.PrimaryPreferred);
            if (bcd != null && string.IsNullOrEmpty(bcd.ConsumeRefID))
            {
                if (bcd.TransactionStatus == Enum.TransactionStatus.Commit)
                {
                    if (bcd.OprationType == Enum.OprationType.Occupy)
                    {
                        checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.LockMoney), -bcd.Amount).Inc(nameof(CashPooling.OccupyMoney), bcd.Amount), writeConcern: WriteConcern.Acknowledged);
                    }
                    else if (bcd.OprationType == Enum.OprationType.Return)
                    {
                        checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), bcd.Amount), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                else if (bcd.TransactionStatus == Enum.TransactionStatus.RollBack)
                {
                    if (bcd.OprationType == Enum.OprationType.Occupy)
                    {
                        checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), bcd.Amount).Inc(nameof(CashPooling.LockMoney), -bcd.Amount), writeConcern: WriteConcern.Acknowledged);
                    }
                    else if (bcd.OprationType == Enum.OprationType.Return)
                    {
                        checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.OccupyMoney), bcd.Amount), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                if (checkcp != null)
                {
                    bcd.ConsumeRefID = bcd.CashPoolingID + bcd.CashBusinessID + bcd.RefID;
                    if (bcd.OprationType == Enum.OprationType.Occupy)
                    {
                        await _businessCashDetailRepository.UpdateOneAsync(t => t.ID == bcd.ID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.ConsumeRefID), bcd.ConsumeRefID).Set(nameof(BusinessCashDetail.CurrentPoolingOccupyMoney), checkcp.OccupyMoney), writeConcern: WriteConcern.Acknowledged);
                    }
                    else if (bcd.OprationType == Enum.OprationType.Return)
                    {
                        await _businessCashDetailRepository.UpdateOneAsync(t => t.ID == bcd.ID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.ConsumeRefID), bcd.ConsumeRefID).Set(nameof(BusinessCashDetail.CurrentPoolingAvailableMoney), checkcp.AvailableMoney), writeConcern: WriteConcern.Acknowledged);
                    }

                }
            }
        }

    }
}
