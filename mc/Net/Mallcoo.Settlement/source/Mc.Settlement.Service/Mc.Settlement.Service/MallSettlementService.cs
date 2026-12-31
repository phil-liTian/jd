
using Mc.Settlement.Business;
using Mc.Settlement.Business.BusinessCashCenter;
using Mc.Settlement.Cache;
using Mc.Settlement.Code;
using Mc.Settlement.Entity;
using Mc.Settlement.Enum;
using Mc.Settlement.Repository;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Mc.Settlement.Service
{
    public class MallSettlementService
    {
        /// <summary>
        /// 资金池平台_销控ID
        /// </summary>
        private readonly int CashPlatformID_SaleManage = 3;

        private readonly Occupy_ONSRepository _occupy_ONSRepository;
        private readonly BusinessCashPoolingRepository _businessCashPoolingRepository;
        private readonly BusinessCashDetailRepository _businessCashDetailRepository;
        private readonly CashBusinessRepository _cashBusinessRepository;
        private readonly CashPlatformRepository _cashPlatformRepository;
        private readonly CashPoolingRepository _cashPoolingRepository;
        private readonly AutoIncrementedRepository _autoIncrementedRepository;
        //private readonly ONSHelper _oNSHelper;
        private readonly UniqueIndexCache _uniqueIndexCache;
        private readonly BusinessCashContext _businessCashContext;
        private readonly SaleManageProductRepository _saleManageProductRepository;
        private readonly SaleManageProductSubRepository _saleManageProductSubRepository;
        private CashPoolingBusiness _cashPoolingBusiness;

        private readonly BusinessUseDetailRepository _businessUseDetailRepository;

        private CashPoolingDetailRepository _CashPoolingDetailRepository;

        private readonly CreditDurationRecordRepository _creditDurationRecordRep;
        public MallSettlementService(Occupy_ONSRepository occupy_ONSRepository,
            BusinessCashPoolingRepository businessCashPoolingRepository,
            BusinessCashDetailRepository businessCashDetailRepository,
            CashBusinessRepository cashBusinessRepository,
            CashPlatformRepository cashPlatformRepository,
            CashPoolingRepository cashPoolingRepository,
            AutoIncrementedRepository autoIncrementedRepository,
            //ONSHelper oNSHelper,
            UniqueIndexCache uniqueIndexCache,
            SaleManageProductRepository saleManageProductRepository,
            SaleManageProductSubRepository saleManageProductSubRepository,
            BusinessCashContext businessCashContext,
            CashPoolingBusiness cashPoolingBusiness,
            BusinessUseDetailRepository businessUseDetailRepository,
            CashPoolingDetailRepository cashPoolingDetailRepository,
            CreditDurationRecordRepository creditDurationRecordRep)
        {
            _occupy_ONSRepository = occupy_ONSRepository;
            _businessCashPoolingRepository = businessCashPoolingRepository;
            _businessCashDetailRepository = businessCashDetailRepository;
            _cashBusinessRepository = cashBusinessRepository;
            _cashPlatformRepository = cashPlatformRepository;
            _cashPoolingRepository = cashPoolingRepository;
            _autoIncrementedRepository = autoIncrementedRepository;
            _saleManageProductRepository = saleManageProductRepository;
            _saleManageProductSubRepository = saleManageProductSubRepository;
            // _oNSHelper = oNSHelper;
            _uniqueIndexCache = uniqueIndexCache;
            _businessCashContext = businessCashContext;
            _cashPoolingBusiness = cashPoolingBusiness;
            _cashPoolingBusiness = cashPoolingBusiness;
            _businessUseDetailRepository = businessUseDetailRepository;

            _CashPoolingDetailRepository = cashPoolingDetailRepository;

            _creditDurationRecordRep = creditDurationRecordRep;
        }
        /// <summary>
        /// 初始化数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> IniteData()
        {
            ResponseModel res = new ResponseModel();
            //资金平台初始化
            _cashPlatformRepository.Insert(new CashPlatform()
            {
                Name = "微信",
            });
            //业务初始化
            _cashBusinessRepository.Insert(new CashBusiness()
            {
                Name = "微信券",
                Domain = "http://localhost:40026/",
            });

            //
            return res;
        }
        /// <summary>
        /// 业务资金预操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PreUseResponse> Pre(PreUseRequest request)
        {
            PreUseResponse res = new PreUseResponse();
            res.Data = new PreUseModel();
            if (request.MallID == 0 || request.CashPlatformID == 0 || request.CashBusinessID == 0 || string.IsNullOrEmpty(request.RefID) || string.IsNullOrEmpty(request.ISPNO) || request.PreType == 0)
            {
                res.Code = SettlementCode.ParamsError.GetValue();
                res.Message = SettlementCode.ParamsError.GetDesc();
                return res;
            }
            var cp = await _cashPoolingRepository.GetAsync(t => t.MallID == request.MallID && t.Status == Enum.Status.Normal && t.MchNo == request.ISPNO);
            var cpf = await _cashPlatformRepository.GetAsync(t => t.ID == request.CashPlatformID && t.Status == Enum.Status.Normal);
            var cb = await _cashBusinessRepository.GetAsync(t => t.ID == request.CashBusinessID);

            if (cp == null)
            {
                res.Code = SettlementCode.Fail.GetValue();
                res.Message = "商场资金池账号不存在";
                return res;
            }
            if (cpf == null)
            {
                res.Code = SettlementCode.ParamsError.GetValue();
                res.Message = "资金平台不存在";
                return res;
            }
            if (cb == null)
            {
                res.Code = SettlementCode.ParamsError.GetValue();
                res.Message = "资金业务不存在";
                return res;
            }
            if (_uniqueIndexCache.LockTake(2, request.MallID + request.CashBusinessID + request.RefID))
            {
                res.Code = SettlementCode.RepeatSubmit.GetValue();
                res.Message = SettlementCode.RepeatSubmit.GetDesc();
                return res;
            }

            var preresult = await _businessCashContext.PreTactic(request);
            if (preresult.Code != 1)
            {
                return preresult;
            }

            //写入半消息
            Occupy_ONS onsmodel = new Occupy_ONS()
            {
                MallID = request.MallID,
                CashBusinessID = request.CashBusinessID,
                CashPoolingID = cp.ID,
                RefID = request.RefID,
                CashPlatformID = request.CashPlatformID,
                PreType = request.PreType,
                Domain = (!string.IsNullOrEmpty(request.Domain)) ? request.Domain : cb.Domain,
                ProdSubID = request.ProdSubID
            };
            //Console.WriteLine("topic:" + _oNSHelper.topic + "tag:" + _oNSHelper.tag);
            await _occupy_ONSRepository.InsertAsync(onsmodel);
            //var msgid = _oNSHelper.Produce(_oNSHelper.topic, _oNSHelper.tag, onsmodel);

            //if (string.IsNullOrEmpty(msgid))
            //{
            //    res.Code = SettlementCode.Fail.GetValue();
            //    res.Message = "半消息写入失败";
            //    return res;
            //}
            return preresult;
        }
        /// <summary>
        /// 业务资金确认操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Ensure(EnsureUseRequest request)
        {
            //ResponseModel res = new ResponseModel();
            //if (request.TransactionStatus == Enum.TransactionStatus.Commit)
            //{
            //    var bcd = await _businessCashDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID && t.TransactionStatus != Enum.TransactionStatus.Commit && t.TransactionStatus != Enum.TransactionStatus.RollBack, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.TransactionStatus), Enum.TransactionStatus.Commit));
            //}
            //else if (request.TransactionStatus == Enum.TransactionStatus.RollBack)
            //{
            //    var bcd = await _businessCashDetailRepository.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.CashPlatformID == request.CashPlatformID && t.CashBusinessID == request.CashBusinessID && t.RefID == request.RefID && t.TransactionStatus != Enum.TransactionStatus.Commit && t.TransactionStatus != Enum.TransactionStatus.RollBack, BusinessCashDetailRepository.Update.Set(nameof(BusinessCashDetail.TransactionStatus), Enum.TransactionStatus.RollBack));
            //}
            //半消息确认投递
            //变更状态

            ResponseModel res = new ResponseModel();
            var result = await _businessCashContext.EnsureTactic(request);
            if (result.Code == 1)
            {
                //获取半消息
                var occupyONS = await _occupy_ONSRepository.GetByMallIdAndRefId(request.MallID, request.CashPlatformID, request.CashBusinessID, request.RefID);
                if (occupyONS!=null && occupyONS.MsgStatus == 1)
                {
                    await _businessCashContext.MallSettlementEnsure(occupyONS);

                    //变更状态
                    occupyONS.MsgStatus = 2;
                    occupyONS.Remark = "_time:" + DateTime.Now+"资金确认";
                    occupyONS.UpdateTime = DateTime.Now;
                    await _occupy_ONSRepository.UpdateOneAsync(t => t.ID == occupyONS.ID, occupyONS);
                }
            }
            return result;
        }
        /// <summary>
        /// 查询资金池
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CashPoolMoneyResponse> GetCashPoolMoney(CashPoolMoneyRequest request)
        {
            CashPoolMoneyResponse res = new CashPoolMoneyResponse();
            res.Data = new CashPoolMoneyModel();
            var cp = await _cashPoolingRepository.GetAsync(t => t.MallID == request.MallID && t.Status == Enum.Status.Normal && t.MchNo == request.ISPNO);
            if (cp == null)
            {
                res.Code = SettlementCode.Fail.GetValue();
                res.Message = "商场资金池账号不存在";
                return res;
            }
            res.Data.AvailableMoney = cp.AvailableMoney;
            res.Data.LockMoney = cp.LockMoney;
            res.Data.OccupyMoney = cp.OccupyMoney;
            res.Data.UseLockMoney = cp.UseLockMoney;
            res.Data.UseMoney = cp.UseMoney;
            res.Data.MallID = request.MallID;
            return res;
        }
        /// <summary>
        /// 查询资金池
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CashPoolMoneyListResponse> GetCashPoolMoneyList(CashPoolMoneyListRequest request)
        {
            CashPoolMoneyListResponse res = new CashPoolMoneyListResponse();
            res.Data = new List<CashPoolMoneyModel>();
            if (request != null && request.MallIDList != null)
            {
                foreach (var m in request.MallIDList)
                {
                    var cp = await _cashPoolingRepository.GetAsync(t => t.MallID == m && t.Status == Enum.Status.Normal && t.MchNo == request.ISPNO && t.CashPlatformID == request.CashPlatformID);
                    if (cp != null)
                    {
                        res.Data.Add(new CashPoolMoneyModel()
                        {
                            AvailableMoney = cp.AvailableMoney,
                            LockMoney = cp.LockMoney,
                            OccupyMoney = cp.OccupyMoney,
                            UseLockMoney = cp.UseLockMoney,
                            UseMoney = cp.UseMoney,
                            MallID = m,
                        });
                    }
                }
            }
            return res;
        }
        /// <summary>
        /// 调整业务池
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ChangeCashPoolResponse> ChangeCashPool(ChangeCashPoolRequest request)
        {
            ChangeCashPoolResponse response = new ChangeCashPoolResponse();
            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.RefID) || string.IsNullOrEmpty(request.ProdID) || string.IsNullOrEmpty(request.ProdCode))
            {
                response.Code = SettlementCode.ParamsError.GetValue();
                response.Message = SettlementCode.ParamsError.GetDesc();
                return response;
            }
            var saleManageProduct = await _saleManageProductRepository.GetAsync(t => t.ProdID == request.ProdID.ToString() && t.ProdCode == request.ProdCode && t.Status == Enum.Status.Normal);

            if (saleManageProduct != null)
            {
                CashPoolingDetail cashPoolingDetail = new CashPoolingDetail();
                try
                {
                    string cache_Key = "UniqueIndexCacche:ChangeCashPool:" + request.MallID + saleManageProduct.CashBusinessID.ToString() + request.RefID;
                    //资金充值订单幂等判断
                    if (_uniqueIndexCache.RedisLockTake(cache_Key, 10))
                    {
                        response.Code = SettlementCode.ResourceBusy.GetValue();
                        response.Message = SettlementCode.ResourceBusy.GetDesc();
                        return response;
                    }
                    var isExistDetail = await _CashPoolingDetailRepository.ExistsAsync(t => t.MallID == request.MallID && t.Status == Enum.Status.Normal
                    && t.RefID == request.RefID && t.CashPlatformID == saleManageProduct.CashPlatformID && t.MchNo == saleManageProduct.ProdCode);
                    if (isExistDetail)
                    {
                        response.Code = SettlementCode.RepeatSubmit.GetValue();
                        response.Message = SettlementCode.RepeatSubmit.GetDesc();
                        return response;
                    }

                    cashPoolingDetail.MallID = request.MallID;
                    cashPoolingDetail.MchNo = saleManageProduct.ProdCode;
                    cashPoolingDetail.CashPlatformID = saleManageProduct.CashPlatformID;
                    cashPoolingDetail.CashPoolingID = saleManageProduct.CashBusinessID;
                    cashPoolingDetail.OperationType = request.ChangeType == 1 ? CashPoolingOperationType.Recharge : CashPoolingOperationType.Cashout;

                    cashPoolingDetail.Creator = request.ProdName;
                    //cashPoolingDetail.CreatorID = request.ProdID;
                    cashPoolingDetail.Amount = Convert.ToDouble(request.ChangeCount);
                    cashPoolingDetail.RefID = request.RefID;

                    //todo 缺少资金充值订单幂等判断  done
                    await _cashPoolingBusiness.CreateCashPoolingDetail(cashPoolingDetail);
                }
                catch (Exception e)
                {
                    response.Code = SettlementCode.Fail.GetValue();
                    response.Message = SettlementCode.Fail.GetDesc();
                }
            }
            else
            {
                response.Code = SettlementCode.SaleManageProductNotExsit.GetValue();
                response.Message = SettlementCode.SaleManageProductNotExsit.GetDesc();
            }
            //todo  项目缺少全局异常处理  done
            return response;
        }
        /// <summary>
        /// 创建销控计费产品子项资金池配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CreateSaleManageProduce(CreateSaleManageProduceRequest request)
        {
            ResponseModel res = new ResponseModel();
            //todo 参数判null，必填检查，已在controler层检查,done
            var saleManageProduct = await _saleManageProductRepository.GetAsync(t => t.ProdID == request.ProdID.ToString() && t.ProdCode == request.ProdCode && t.Status == Enum.Status.Normal);

            if (saleManageProduct != null)
            {
                saleManageProduct.ProdWeight = request.ProdWeight;
                await _saleManageProductRepository.UpdateOneAsync(t => t.ID == saleManageProduct.ID, SaleManageProductRepository.Update.Set(nameof(SaleManageProduct.ProdWeight), saleManageProduct.ProdWeight));
            }
            else
            {
                var cashBusiness = new CashBusiness()
                {
                    Name = request.ProdName + "_销控产品",
                    Creator = "销控自动创建"
                };
                await _cashBusinessRepository.InsertAsync(cashBusiness);

                saleManageProduct = new SaleManageProduct()
                {
                    ProdID = request.ProdID,
                    ProdCode = request.ProdCode,
                    ProdName = request.ProdName,
                    ProdWeight = request.ProdWeight,
                    Status = Status.Normal,
                    CashPlatformID = CashPlatformID_SaleManage,
                    CashBusinessID = cashBusiness.ID
                };
                await _saleManageProductRepository.InsertAsync(saleManageProduct);
            }
            var saleManageProductSub = await _saleManageProductSubRepository.GetAsync(t => t.ProdID == request.ProdID && t.ProdCode == request.ProdCode && t.Status == Enum.Status.Normal && t.ProdSubID == request.ProdSubID);
            if (saleManageProductSub == null)
            {
                saleManageProductSub = new SaleManageProductSub()
                {
                    ProdID = request.ProdID,
                    ProdCode = request.ProdCode,
                    ProdName = request.ProdName,
                    ProdSubID = request.ProdSubID,
                    ProdSubName = request.ProdSubName
                };
                await _saleManageProductSubRepository.InsertAsync(saleManageProductSub);
            }
            return res;
        }
    }
}
