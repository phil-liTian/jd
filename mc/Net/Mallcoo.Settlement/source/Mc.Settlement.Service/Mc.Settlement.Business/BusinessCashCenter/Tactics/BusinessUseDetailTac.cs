using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mc.Settlement.Business.MQPub;
using Mc.Settlement.Cache;
using Mc.Settlement.Code;
using Mc.Settlement.Entity;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Service.ContractModel;
using MongoDB.Driver;

namespace Mc.Settlement.Business.BusinessCashCenter.Tactics
{
    /// <summary>
    /// 资金使用
    /// </summary>
    public class BusinessUseDetailTac : BusinessCashSuper
    {
        private readonly BusinessUseDetailRepository _businessUseDetailRepository;
        private readonly CashPoolingRepository _cashPoolingRepository;
        private readonly AutoIncrementedRepository _autoIncrementedRepository;
        private readonly UniqueIndexCache _uniqueIndexCache;
        private readonly Occupy_ONSRepository _occupy_ONSRepository;
        private readonly CashBusinessRepository _cashBusinessRepository;
        private readonly BusinessUsePub _businessUsePub;

        public BusinessUseDetailTac(UniqueIndexCache uniqueIndexCache, Occupy_ONSRepository occupy_ONSRepository, CashBusinessRepository cashBusinessRepository, BusinessUseDetailRepository businessUseDetailRepository, CashPoolingRepository cashPoolingRepository, AutoIncrementedRepository autoIncrementedRepository, BusinessUsePub businessUsePub)
        {
            _businessUseDetailRepository = businessUseDetailRepository;
            _cashPoolingRepository = cashPoolingRepository;
            _autoIncrementedRepository = autoIncrementedRepository;
            _occupy_ONSRepository = occupy_ONSRepository;
            _uniqueIndexCache = uniqueIndexCache;
            _cashBusinessRepository = cashBusinessRepository;
            _businessUsePub = businessUsePub;
        }
        public override async Task<PreUseResponse> Pre(PreUseRequest request)
        {
            PreUseResponse res = new PreUseResponse();
            res.Data = new PreUseModel();
            var cp = await _cashPoolingRepository.GetAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.Status == Enum.Status.Normal && t.MchNo == request.ISPNO);
            if (cp == null)
            {
                res.Code = SettlementCode.CashPoolingNotExsit.GetValue();
                res.Message = SettlementCode.CashPoolingNotExsit.GetDesc();
            }
            //幂等判断
            var bcd = await _businessUseDetailRepository.GetAsync(t => t.MallID == request.MallID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID);
            if (bcd != null)
            {
                res.Data.No = bcd.No;
                res.Data.AvailableMoney = cp.AvailableMoney;
                return res;
            }
            //商场资金池是否够用
            CashPooling checkcp = null;
            //资金使用
            if (request.PreType == Enum.PreType.Use)
            {
                if (request.IsNotLimitAvailableMoney)
                {
                    checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == cp.ID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), -request.Amount)
              .Inc(nameof(CashPooling.UseLockMoney), request.Amount));
                }
                else
                {
                    checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == cp.ID && t.Status == Enum.Status.Normal && t.AvailableMoney >= request.Amount, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), -request.Amount)
              .Inc(nameof(CashPooling.UseLockMoney), request.Amount));
                }

                if (checkcp == null)
                {
                    var cashpooling = await _cashPoolingRepository.GetAsync(t => t.ID == cp.ID && t.Status == Enum.Status.Normal);
                    res.Data.AvailableMoney = cashpooling.AvailableMoney;
                    //todo 扣减失败返回逻辑,done
                    res.Code = SettlementCode.CashPoolingEmpty.GetValue();
                    res.Message = SettlementCode.CashPoolingEmpty.GetDesc();
                    return res;
                }
                else
                {
                    res.Data.AvailableMoney = checkcp.AvailableMoney;
                }
            }
            //资金使用退还
            else if (request.PreType == Enum.PreType.UseReturn)
            {
                checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == cp.ID && t.Status == Enum.Status.Normal && t.UseMoney >= request.Amount, CashPoolingRepository.Update.Inc(nameof(CashPooling.UseMoney), -request.Amount));
                if (checkcp == null)
                {
                    //todo 再查询一次资金账户判断是否存在useramout不足导致的失败, done
                    var cashPool = await _cashPoolingRepository.GetAsync(t => t.ID == cp.ID && t.Status == Enum.Status.Normal);
                    //todo 应该返回资金账户不存在异常 done
                    if (cashPool == null)
                    {
                        res.Code = SettlementCode.CashPoolingNotExsit.GetValue();
                        res.Message = SettlementCode.CashPoolingNotExsit.GetDesc();
                        return res;
                    }
                    
                    res.Code = SettlementCode.CashPoolingUseMoneyEmpty.GetValue();
                    res.Message = SettlementCode.CashPoolingUseMoneyEmpty.GetDesc();
                    return res;
                }
                else
                {
                    res.Data.AvailableMoney = checkcp.AvailableMoney;
                }
            }

            var bud = new BusinessUseDetail()
            {
                MallID = request.MallID,
                UseType = request.PreType == Enum.PreType.Use ? Enum.UseType.Use : Enum.UseType.Cancle,
                Amount = request.Amount,
                No = (_autoIncrementedRepository.GetIncValue(request.MallID, "BusinessUseDetail", "NO", 1, 1)).ToString(),
                CashPlatformID = request.CashPlatformID,
                CashPoolingID = cp != null ? cp.ID : 0,
                CashBusinessID = request.CashBusinessID,
                MchNo = cp.MchNo,
                //BusinessCashDetailID=detail.bus
                RefID = request.RefID,
                OneBusRefID = request.OneBusRefID,
                TwoBusRefID = request.TwoBusRefID,
                //Creator = detail.Creator,
                //CreatorID = detail.CreatorID,
                OneBusRefNO = request.OneBusRefNO,
                TwoBusRefNO = request.TwoBusRefNO,
                OptionTime = request.OptionTime,
                CurrentPoolingAvailableMoney = checkcp.AvailableMoney,
                CurrentPoolingUseMoney = checkcp.UseMoney,
                TransactionStatus = Enum.TransactionStatus.Unkonw,
                Count = request.Count,
                DeductSource = request.DeductSource,
            };
            res.Data.No = bud.No;
            _businessUseDetailRepository.Insert(bud, writeConcern: WriteConcern.Acknowledged);
            return res;
        }

        public override async Task<ResponseModel> Ensure(EnsureUseRequest request)
        {
            ResponseModel res = new ResponseModel();
            var bcdOriginal = await _businessUseDetailRepository.GetAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID, readPreference: ReadPreference.PrimaryPreferred);
            if (bcdOriginal != null && bcdOriginal.TransactionStatus != Enum.TransactionStatus.Unkonw)
            {
                return res;
            }
            BusinessUseDetail bcd = null;
            if (request.TransactionStatus == Enum.TransactionStatus.Commit)
            {
                bcd = await _businessUseDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID && t.TransactionStatus != Enum.TransactionStatus.RollBack, BusinessUseDetailRepository.Update.Set(nameof(BusinessUseDetail.TransactionStatus), Enum.TransactionStatus.Commit));
            }
            else if (request.TransactionStatus == Enum.TransactionStatus.RollBack)
            {
                bcd = await _businessUseDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID && t.TransactionStatus != Enum.TransactionStatus.Commit, BusinessUseDetailRepository.Update.Set(nameof(BusinessUseDetail.TransactionStatus), Enum.TransactionStatus.RollBack));
            }
            if (bcd == null)
            {
                res.Code = SettlementCode.BusinessUseDetailNotExsit.GetValue();
                res.Message = SettlementCode.BusinessUseDetailNotExsit.GetDesc();
            }
            return res;
        }
        public override async Task<ResponseModel> CheckTransactionStatus(Occupy_ONS onsmodel)
        {
            ResponseModel response = new ResponseModel();
            var cb = await _cashBusinessRepository.GetAsync(t => t.ID == onsmodel.CashBusinessID);
            if (cb == null)
            {
                response.Code = 1;
                response.Message = "资金业务不存在";
                return response;
            }
            //todo 可以删除,done
            var bcd = await _businessUseDetailRepository.GetAsync(t => t.MallID == onsmodel.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == onsmodel.RefID, readPreference: ReadPreference.PrimaryPreferred);
            if (bcd != null && bcd.TransactionStatus != Enum.TransactionStatus.Unkonw)
            {
                response.Code = 2;
                return response;
            }
            try
            {
                string baseurl = onsmodel.Domain;
                Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(baseurl, timeout: 3000);

                CheckTransactionStatusRequest request = new CheckTransactionStatusRequest()
                {
                    MallID = onsmodel.MallID,
                    RefID = onsmodel.RefID,
                    PreType = onsmodel.PreType
                };

                var res = await client.PostAsync<CheckTransactionStatusRequest, CheckTransactionStatusResponse>("Settlement/Check", request);
                if (res != null && res.Code == 1)
                {
                    if (res.Data == Enum.TransactionStatus.Commit)
                    {
                        await _businessUseDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == request.RefID, BusinessUseDetailRepository.Update.Set(nameof(BusinessUseDetail.TransactionStatus), Enum.TransactionStatus.Commit), writeConcern: WriteConcern.Acknowledged);
                        response.Code = 2;//TransactionStatus.CommitTransaction;
                        return response;
                    }
                    else if (res.Data == Enum.TransactionStatus.RollBack)
                    {
                        await _businessUseDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == request.RefID, BusinessUseDetailRepository.Update.Set(nameof(BusinessUseDetail.TransactionStatus), Enum.TransactionStatus.RollBack), writeConcern: WriteConcern.Acknowledged);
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
                    response.Message = "业务接口返回状态错误,code: " + res.Code + "msg: " + res.Message;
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
            var bcd = await _businessUseDetailRepository.GetAsync(t => t.MallID == onsmodel.MallID && t.CashPoolingID == onsmodel.CashPoolingID && t.CashPlatformID == onsmodel.CashPlatformID && t.CashBusinessID == onsmodel.CashBusinessID && t.RefID == onsmodel.RefID, readPreference: ReadPreference.PrimaryPreferred);
            if (bcd != null)
            {
                //资金池更新
                if (bcd.TransactionStatus == Enum.TransactionStatus.Commit)
                {
                    if (bcd.UseType == Enum.UseType.Use)
                    {
                        checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.UseLockMoney), -bcd.Amount).Inc(nameof(CashPooling.UseMoney), bcd.Amount), writeConcern: WriteConcern.Acknowledged);
                    }
                    else if (bcd.UseType == Enum.UseType.Cancle)
                    {
                        checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), bcd.Amount), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                else if (bcd.TransactionStatus == Enum.TransactionStatus.RollBack)
                {
                    if (bcd.UseType == Enum.UseType.Use)
                    {
                        checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.AvailableMoney), bcd.Amount).Inc(nameof(CashPooling.UseLockMoney), -bcd.Amount), writeConcern: WriteConcern.Acknowledged);
                    }
                    else if (bcd.UseType == Enum.UseType.Cancle)
                    {
                        checkcp = await _cashPoolingRepository.FindOneAndUpdateAsync(t => t.ID == bcd.CashPoolingID && t.Status == Enum.Status.Normal, CashPoolingRepository.Update.Inc(nameof(CashPooling.UseMoney), bcd.Amount), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                //资金使用明细更新
                if (checkcp != null)
                {
                    if (bcd.UseType == Enum.UseType.Use)
                    {
                        //await _businessCashDetailRepository.UpdateOneAsync(t => t.ID == bcd.ID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.CurrentPoolingOccupyMoney), checkcp.UseMoney), writeConcern: WriteConcern.Acknowledged);
                        bcd = await _businessUseDetailRepository.FindOneAndUpdateAsync(t => t.ID == bcd.ID, BusinessUseDetailRepository.Update.Set(nameof(BusinessUseDetail.CurrentPoolingUseMoney), checkcp.UseMoney), writeConcern: WriteConcern.Acknowledged);
                    }
                    else if (bcd.UseType == Enum.UseType.Cancle)
                    {
                        //await _businessCashDetailRepository.UpdateOneAsync(t => t.ID == bcd.ID, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.CurrentPoolingAvailableMoney), checkcp.AvailableMoney), writeConcern: WriteConcern.Acknowledged);
                        await _businessUseDetailRepository.UpdateOneAsync(t => t.ID == bcd.ID, BusinessUseDetailRepository.Update.Set(nameof(BusinessUseDetail.CurrentPoolingAvailableMoney), checkcp.AvailableMoney), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                //资金使用事件发布
                if (bcd.TransactionStatus == Enum.TransactionStatus.Commit)
                {
                    var businessUseDetailPub = _businessUsePub.GetChainOfPub();
                    if (businessUseDetailPub != null)
                    {
                        businessUseDetailPub.Send(onsmodel, bcd);
                    }
                }
            }
        }
    }
}
