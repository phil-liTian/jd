using Mc.PayCenter.Enum.Std;
using Mc.Settlement.Code;
using Mc.Settlement.Entity;
using Mc.Settlement.Repository;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Service.ContractModel;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Settlement.Service
{

    public class SaleManegeProduceService
    {
        private readonly SaleManageProductRepository _saleManageProductRepository;
        private readonly SaleManageProductSubRepository _saleManageProductSubRepository;
        private MallSettlementService _mallSettlementService;
        private readonly CreditDurationRecordRepository _creditDurationRecordRep;



        private readonly IConfiguration _configuration;
        public SaleManegeProduceService(SaleManageProductRepository saleManageProductRepository, SaleManageProductSubRepository saleManageProductSubRepository
            , MallSettlementService mallSettlementService, IConfiguration configuration, CreditDurationRecordRepository creditDurationRecordRep)
        {
            _saleManageProductRepository = saleManageProductRepository;
            _saleManageProductSubRepository = saleManageProductSubRepository;
            _mallSettlementService = mallSettlementService;
            _configuration = configuration;
            _creditDurationRecordRep = creditDurationRecordRep;
        }
        /// <summary>
        /// 创建销控计费产品子项资金池配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CreateSaleManageProduce(CreateSaleManageProduceRequest request)
        {
            return await _mallSettlementService.CreateSaleManageProduce(request);
        }
        //todo 资金账户充值走tcc模式
        /// <summary>
        /// 资金池变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ChangeCashPoolResponse> ChangeCashPool(ChangeCashPoolRequest request)
        {
            return await _mallSettlementService.ChangeCashPool(request);
        }
        /// <summary>
        /// 业务资金锁定操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SaleManage_PreUseResponse> Pre(SaleManage_PreUseRequest request)
        {
            SaleManage_PreUseResponse res = new SaleManage_PreUseResponse();
            if (request == null || request.SaleManageProds == null || request.SaleManageProds.Count == 0 || request.MallID <= 0 || string.IsNullOrEmpty(request.RefID))
            {
                res.Code = SettlementCode.ParamsError.GetValue();
                res.Message = SettlementCode.ParamsError.GetDesc();
                return res;
            }

            //判断商场是否禁用，判断产品权重，优先扣点未禁用权重高的产品,高权重产品点数不足时扣点低权重产品点数

            var saleManegeProdsCodeList = request.SaleManageProds.Select(t => t.ProdCode).ToList();
            var saleManegeProdsList = await _saleManageProductRepository.GetListAsync(t => saleManegeProdsCodeList.Contains(t.ProdCode) && t.Status == Enum.Status.Normal);
            if (saleManegeProdsList != null)
            {
                foreach (var saleManageProd in saleManegeProdsList.OrderByDescending(t => t.ProdWeight))
                {
                    //判断商场是否禁用
                    //禁用项目配置：key ：产品Code_0，value：禁用商场列表（1,2,3）
                    string disableConfigStr = String.Format("{0}_0", saleManageProd.ProdCode);
                    string disableMallStr = _configuration.GetValue<string>(disableConfigStr);
                    if (!string.IsNullOrEmpty(disableMallStr) && disableMallStr.Contains(request.MallID.ToString()))
                    {
                        continue;
                    }
                    else
                    {
                        //todo foreach循环选定产品后跳出循环，执行后续扣减逻辑
                        #region todo 此块代码应该封装成方法
                        PreUseRequest requestPre = new PreUseRequest();
                        requestPre.CashPlatformID = saleManageProd.CashPlatformID;
                        requestPre.CashBusinessID = saleManageProd.CashBusinessID;
                        requestPre.MallID = request.MallID;
                        requestPre.ISPNO = saleManageProd.ProdCode;
                        requestPre.PreType = request.PreType;
                        requestPre.OneBusRefNO = request.OneBusRefNO;
                        requestPre.OneBusRefID = request.OneBusRefID;
                        requestPre.RefID = request.RefID;
                        requestPre.TwoBusRefID = request.TwoBusRefID;
                        requestPre.TwoBusRefNO = request.TwoBusRefNO;
                        requestPre.OptionTime = request.OptionTime;
                        requestPre.Amount = request.Amount;
                        requestPre.Count = 1;
                        requestPre.Unit = 0;
                        var proSub = request.SaleManageProds.Where(t => t.ProdCode == saleManageProd.ProdCode).ToList().FirstOrDefault();
                        //获取销控配置，系数走销控配置还是业务自定义
                        string deductSourceConfigStr = String.Format("{0}_deductSource", saleManageProd.ProdCode);
                        string deductSourceConfig = _configuration.GetValue<string>(deductSourceConfigStr);
                        int deductSource = 2;
                        requestPre.DeductSource = Enum.DeductSourceType.PmsConfig;
                        if (!string.IsNullOrEmpty(deductSourceConfig))
                        {
                            int.TryParse(deductSourceConfig, out deductSource);
                        }
                        if (deductSource == 2)
                        {
                            requestPre.IsNotLimitAvailableMoney = false;

                            //获取销控配置系数  产品点数配置：key ：产品Code_子项ID，value：系数（点数）
                            string scoreConfigStr = String.Format("{0}_{1}", saleManageProd.ProdCode, proSub.ProdSubID);
                            string scoreConfig = _configuration.GetValue<string>(scoreConfigStr);
                            double score = 0;
                            if (double.TryParse(scoreConfig, out score))
                            {
                                if (request.Count > 0)
                                {
                                    requestPre.Amount = score * request.Count;
                                    requestPre.Count = request.Count;
                                    requestPre.Unit = score;
                                }
                                else
                                {
                                    requestPre.Amount = score;
                                }
                            }
                            else
                            {
                                continue;
                            }
                        }
                        else if (deductSource == 1)
                        {
                            requestPre.IsNotLimitAvailableMoney = false;
                            requestPre.DeductSource = Enum.DeductSourceType.Custom;
                        }
                        //3：销控后计费'
                        else if (deductSource == 3)
                        {
                            requestPre.IsNotLimitAvailableMoney = true;
                            requestPre.DeductSource = Enum.DeductSourceType.PmsPostBill;

                            //获取销控配置系数  信用时长配置：key ：产品Code_MallID，value：信用时长（秒数）
                            string creditDurationConfigStr = String.Format("{0}_{1}", saleManageProd.ProdCode, request.MallID);
                            string creditDurationConfig = _configuration.GetValue<string>(creditDurationConfigStr);
                            //信用过期时间戳
                            long creditExpiredTimeStamp = 0;
                            if (long.TryParse(creditDurationConfig, out creditExpiredTimeStamp))
                            {
                                // 存在过期时间
                                if (creditExpiredTimeStamp > 0)
                                {
                                    DateTimeOffset localNowTime = DateTimeOffset.Now;
                                    long unixTimeSeconds = localNowTime.ToUniversalTime().ToUnixTimeSeconds();
                                    if (unixTimeSeconds > creditExpiredTimeStamp)
                                    {
                                        continue;
                                    }
                                    requestPre.Amount = 1;
                                }
                                else if (creditExpiredTimeStamp == -1)
                                {
                                    //无上限，可以一直使用
                                    requestPre.Amount = 1;
                                }
                                else
                                {
                                    continue;
                                }
                                //插入信用时长记录
                                await InsertCreditDurationRecord(saleManageProd, request.MallID, creditExpiredTimeStamp);
                            }
                            else
                            {
                                continue;
                            }
                        }
                        var saleManeProductSub = await _saleManageProductSubRepository.GetAsync(t => t.ProdSubID == proSub.ProdSubID && t.Status == Enum.Status.Normal);
                        if (saleManeProductSub != null)
                        {
                            requestPre.Domain = saleManeProductSub.Domain;
                            requestPre.ProdSubID = saleManeProductSub.ProdSubID;
                        }
                        var preRes = await _mallSettlementService.Pre(requestPre);
                        if (preRes.Code == 1)
                        {
                            res.Data = new SaleManage_PreUseModel();
                            res.Data.Prod_Code = saleManageProd.ProdCode;
                            res.Data.ProdSub_ID = proSub.ProdSubID;
                            res.Data.AvailableMoney = preRes.Data.AvailableMoney;
                            res.Data.No = preRes.Data.No;
                            return res;
                        }
                        #endregion
                    }
                }

                res.Code = SettlementCode.CashPoolingUseMoneyEmpty.GetValue();
                res.Message = SettlementCode.CashPoolingUseMoneyEmpty.GetDesc();
                return res;

            }
            else
            {
                res.Code = SettlementCode.SaleManageProductNotExsit.GetValue();
                res.Message = SettlementCode.SaleManageProductNotExsit.GetDesc();
                return res;
            }
        }


        /// <summary>
        /// 插入信用时长记录
        /// </summary>
        /// <param name="saleManageProd"></param>
        /// <param name="mallId"></param>
        /// <param name="creditExpiredTimeStamp"></param>
        /// <returns></returns>
        private async Task InsertCreditDurationRecord(SaleManageProduct saleManageProd, long mallId, long creditExpiredTimeStamp)
        {
            try
            {
                var record = new CreditDurationRecord
                {
                    SaleManageProductID = saleManageProd.ID,
                    MallID = mallId,
                    Type = Enum.CreditDurationOperationType.Arrears,
                    ProdCode = saleManageProd.ProdCode.ToString(),
                    CreditExpiredTimeStamp = creditExpiredTimeStamp,
                };
                if (creditExpiredTimeStamp > 0)
                {
                    DateTimeOffset dateTime = DateTimeOffset.FromUnixTimeSeconds(creditExpiredTimeStamp);
                    record.CreditExpiredTime = dateTime.DateTime;
                }
                //插入信用时长记录
                await _creditDurationRecordRep.InsertAsync(record);
            }
            catch { }
        }



        /// <summary>
        /// 业务资金确认操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Ensure(SaleManage_EnsureUseRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || string.IsNullOrEmpty(request.ProdSubID) || string.IsNullOrEmpty(request.ProdCode) || request.MallID <= 0 || string.IsNullOrEmpty(request.RefID))
            {
                res.Code = SettlementCode.ParamsError.GetValue();
                res.Message = SettlementCode.ParamsError.GetDesc();
                return res;
            }
            var saleManegeProd = await _saleManageProductRepository.GetAsync(t => t.ProdCode == request.ProdCode && t.Status == Enum.Status.Normal);
            if (saleManegeProd == null)
            {
                res.Code = SettlementCode.SaleManageProductNotExsit.GetValue();
                res.Message = SettlementCode.SaleManageProductNotExsit.GetDesc();
                return res;
            }
            EnsureUseRequest requestEns = new EnsureUseRequest();
            requestEns.CashPlatformID = saleManegeProd.CashPlatformID;
            requestEns.CashBusinessID = saleManegeProd.CashBusinessID;
            requestEns.MallID = request.MallID;
            requestEns.RefID = request.RefID;
            requestEns.TransactionStatus = request.TransactionStatus;
            requestEns.PreType = request.PreType;

            return await _mallSettlementService.Ensure(requestEns);
        }


        /// <summary>
        /// 获取资金池资金
        /// </summary>
        /// <returns></returns>
        public async Task<CashPoolMoneyResponse> GetCashPoolMoney(SaleManage_CashPoolMoneyRequest request)
        {
            CashPoolMoneyResponse res = new CashPoolMoneyResponse();
            if (request == null || string.IsNullOrEmpty(request.ProdCode) || request.MallID <= 0)
            {
                res.Code = SettlementCode.ParamsError.GetValue();
                res.Message = SettlementCode.ParamsError.GetDesc();
                return res;
            }
            var saleManegeProd = await _saleManageProductRepository.GetAsync(t => t.ProdCode == request.ProdCode && t.Status == Enum.Status.Normal);
            if (saleManegeProd == null)
            {
                res.Code = SettlementCode.SaleManageProductNotExsit.GetValue();
                res.Message = SettlementCode.SaleManageProductNotExsit.GetDesc();
                return res;
            }
            //判断商场是否禁用
            //禁用项目配置：key ：产品Code_0，value：禁用商场列表（1,2,3）
            string disableConfigStr = String.Format("{0}_0", saleManegeProd.ProdCode);
            string disableMallStr = _configuration.GetValue<string>(disableConfigStr);


            CashPoolMoneyRequest requestGet = new CashPoolMoneyRequest();
            requestGet.MallID = request.MallID;
            requestGet.ISPNO = saleManegeProd.ProdCode;
            requestGet.CashPlatformID = saleManegeProd.CashPlatformID;
            res = await _mallSettlementService.GetCashPoolMoney(requestGet);

            if (!string.IsNullOrEmpty(disableMallStr) && disableMallStr.Contains(request.MallID.ToString()))
            {
                res.Data.AvailableMoney = 0;
            }
            return res;
        }


        /// <summary>
        /// 校验商场销控产品可用性
        /// </summary>
        /// <returns></returns>
        public async Task<CheckMallSaleProductResponse> CheckMallSaleProduct(SaleManage_CashPoolMoneyRequest request)
        {
            CheckMallSaleProductResponse res = new CheckMallSaleProductResponse();
            if (request == null || string.IsNullOrEmpty(request.ProdCode) || request.MallID <= 0)
            {
                res.Code = SettlementCode.ParamsError.GetValue();
                res.Message = SettlementCode.ParamsError.GetDesc();
                return res;
            }
            res.Data = new CheckMallSaleProductModel()
            {
                CanUse = false,
            };
            var saleManageProd = await _saleManageProductRepository.GetAsync(t => t.ProdCode == request.ProdCode && t.Status == Enum.Status.Normal);
            if (saleManageProd == null)
            {
                res.Code = SettlementCode.SaleManageProductNotExsit.GetValue();
                res.Message = SettlementCode.SaleManageProductNotExsit.GetDesc();
                return res;
            }
            //判断商场是否禁用
            //禁用项目配置：key ：产品Code_0，value：禁用商场列表（1,2,3）
            string disableConfigStr = String.Format("{0}_0", saleManageProd.ProdCode);
            string disableMallStr = _configuration.GetValue<string>(disableConfigStr);
            if (!string.IsNullOrEmpty(disableMallStr) && disableMallStr.Contains(request.MallID.ToString()))
            {
                return res;
            }
            //获取销控配置，系数走销控配置还是业务自定义
            string deductSourceConfigStr = String.Format("{0}_deductSource", saleManageProd.ProdCode);
            string deductSourceConfig = _configuration.GetValue<string>(deductSourceConfigStr);
            int deductSource = 3;
            if (!string.IsNullOrEmpty(deductSourceConfig) && int.TryParse(deductSourceConfig, out deductSource))
            {
                //3：销控后计费'
                if (deductSource == 3)
                {
                    //获取销控配置系数  信用时长配置：key ：产品Code_MallID，value：信用时长（秒数）
                    string creditDurationConfigStr = String.Format("{0}_{1}", saleManageProd.ProdCode, request.MallID);
                    string creditDurationConfig = _configuration.GetValue<string>(creditDurationConfigStr);
                    //信用过期时间戳
                    long creditExpiredTimeStamp = 0;
                    if (long.TryParse(creditDurationConfig, out creditExpiredTimeStamp))
                    {
                        // 存在过期时间
                        if (creditExpiredTimeStamp > 0)
                        {
                            DateTimeOffset localNowTime = DateTimeOffset.Now;
                            long unixTimeSeconds = localNowTime.ToUniversalTime().ToUnixTimeSeconds();
                            if (creditExpiredTimeStamp > unixTimeSeconds)
                            {
                                res.Data.CanUse = true;
                            }
                        }
                        else if (creditExpiredTimeStamp == -1)
                        {
                            //无上限，可以一直使用
                            res.Data.CanUse = true;
                        }
                    }
                    else
                    {
                        res.Code = SettlementCode.SaleManageScoreConfigFailed.GetValue();
                        res.Message = SettlementCode.SaleManageScoreConfigFailed.GetDesc();
                        return res;
                    }
                }
                else
                {
                    CashPoolMoneyRequest requestGet = new CashPoolMoneyRequest();
                    requestGet.MallID = request.MallID;
                    requestGet.ISPNO = saleManageProd.ProdCode;
                    requestGet.CashPlatformID = saleManageProd.CashPlatformID;
                    var cashPoolRes = await _mallSettlementService.GetCashPoolMoney(requestGet);

                    if (cashPoolRes != null && cashPoolRes.Code == SettlementCode.Success.GetValue() && cashPoolRes.Data != null && cashPoolRes.Data.AvailableMoney > 0)
                    {
                        res.Data.CanUse = true;
                    }
                }
            }
            else
            {
                res.Code = SettlementCode.SaleManageScoreConfigFailed.GetValue();
                res.Message = SettlementCode.SaleManageScoreConfigFailed.GetDesc();
                return res;
            }
            return res;
        }
    }
}
