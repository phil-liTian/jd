using Mc.MessageCenter.Protocol.Std;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.OffLine;
using Mc.PayCenter.IService;
using Mc.PayCenter.OffLineContract;
using Mc.PayCenter.OffLineContract.LaKaLa;
using Mc.PayCenter.OffLineContract.Request;
using Mc.PayCenter.OffLineContract.Response;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IOffLineTradeService))]
    public class OffLineTradeService : IOffLineTradeService
    {
        readonly IAliOffLineRepository _repository;
        readonly IConsumeBonusTaskRepository _taskRepository;
        readonly IThirdPartyShopCodeRepository _shopCodeRepository;
        readonly IOffLineOrderRepository _offLineOrderRep;
        readonly IOffLineRefundRepository _offLineRefundRep;
        readonly ICacheService _cacheService;
        readonly IWxOffLineRepository _wxRepository;
        readonly IAppAccountRepository _appAccountRepository;
        readonly IPayAccountConfigRepository _payAccountConfigRep;
        Log _log = new Log("OffLineTradeService");

        readonly IOffLineConsumeOrderRepository _offLineConsumeOrderRep;
        readonly IOffLineConsumeRefundOrderRepository _offLineConsumeRefundOrderRep;
        readonly IOffLineConsumeBonusTaskRepository _offLineConsumeBonusTaskRep;


        readonly IOfflineAccountService _offlineAccountService;

        readonly IUserCenterClientWrap _userCenterClientWrap;


        //签约流水
        protected static IOfflineChannelSignFlowRepository _offlineChannelSignFlowRep;
        //开卡流水
        protected static IOfflineChannelCardFlowRepository _offlineChannelCardFlowRep;

        public OffLineTradeService(IServiceCollection _services)
        {
            _repository = Util.ObjectFactory.GetInstance<IAliOffLineRepository>(_services);
            _taskRepository = Util.ObjectFactory.GetInstance<IConsumeBonusTaskRepository>(_services);
            _shopCodeRepository = Util.ObjectFactory.GetInstance<IThirdPartyShopCodeRepository>(_services);
            _offLineRefundRep = Util.ObjectFactory.GetInstance<IOffLineRefundRepository>(_services);
            _offLineOrderRep = Util.ObjectFactory.GetInstance<IOffLineOrderRepository>(_services);
            _cacheService = Util.ObjectFactory.GetInstance<ICacheService>(_services);

            _wxRepository = Util.ObjectFactory.GetInstance<IWxOffLineRepository>(_services);
            _appAccountRepository = Util.ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _payAccountConfigRep = Util.ObjectFactory.GetInstance<IPayAccountConfigRepository>(_services);
            _offLineConsumeOrderRep = Util.ObjectFactory.GetInstance<IOffLineConsumeOrderRepository>(_services);
            _offLineConsumeOrderRep = Util.ObjectFactory.GetInstance<IOffLineConsumeOrderRepository>(_services);
            _offLineConsumeBonusTaskRep = Util.ObjectFactory.GetInstance<IOffLineConsumeBonusTaskRepository>(_services);
            _offLineConsumeRefundOrderRep = Util.ObjectFactory.GetInstance<IOffLineConsumeRefundOrderRepository>(_services);
            _offlineAccountService = Util.ObjectFactory.GetInstance<IOfflineAccountService>(_services);
            _userCenterClientWrap = Util.ObjectFactory.GetInstance<IUserCenterClientWrap>(_services);
            _offlineChannelSignFlowRep = Util.ObjectFactory.GetInstance<IOfflineChannelSignFlowRepository>(_services);
            _offlineChannelCardFlowRep = Util.ObjectFactory.GetInstance<IOfflineChannelCardFlowRepository>(_services);
        }



        #region 支付宝通知
        /// <summary>
        /// 支付宝口碑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OffLineResponse> AliOrder(AliOffLineOrderRequest request)
        {
            try
            {
                //用户Id
                long userId = 0;
                //校验shopId
                var shopId = await GetMallcooShopId(request.MallId, "koubei", request.ShopId, false);
                if (request.TradeType != 2)
                {
                    //所有线下订单
                    var orderList = await _offLineConsumeOrderRep.GetOffLineOrderList(request.TradeNo);
                    var successOrder = orderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                    if (successOrder != null)
                    {
                        return new OffLineResponse();
                    }
                    //口碑订单
                    var aliKouBeiWaitOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.AliKouBei && x.Status == OffLineSyncStatus.WaitSync).FirstOrDefault();
                    if (orderList.Count > 0 && aliKouBeiWaitOrder != null)
                    {
                        return new OffLineResponse();
                    }

                    OffLineConsumeOrder consumeOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.AliKouBei).FirstOrDefault();

                    if (consumeOrder == null)
                    {
                        consumeOrder = new OffLineConsumeOrder();
                        consumeOrder.TradeNo = request.TradeNo;
                        consumeOrder.FailReason = "";
                        consumeOrder.CreateTime = DateTime.Now;
                        consumeOrder.Status = OffLineSyncStatus.WaitSync;
                    }
                    consumeOrder.TradeTime = request.GmtPayment;
                    consumeOrder.UpdateTime = DateTime.Now;
                    consumeOrder.PlatformType = OffLinePlatformType.Ali;
                    consumeOrder.ProductType = OffLineProductType.AliKouBei;
                    consumeOrder.CommitType = OffLineCommitType.None;
                    consumeOrder.PayChannel = OffLinePayChannel.AliKouBei;
                    consumeOrder.MallId = request.MallId;
                    consumeOrder.ChannelMallId = request.AliMallId;
                    consumeOrder.ChannelShopId = request.ShopId;
                    consumeOrder.ChannelUserId = request.BuyerUserId;
                    consumeOrder.Amount = Convert.ToInt64(request.TotalAmount * 100);

                    //渠道扩展信息
                    OffLineAliKouBeiExtendInfo aliKouBeiExt = new OffLineAliKouBeiExtendInfo()
                    {
                        StoreName = request.ShopName,
                        CategoryId = request.CategoryId,
                        CategoryName = request.CategoryName,
                        CardTemplateId = request.CardTemplateId,
                        CardNo = request.CardNo,
                        ExternalCardNo = request.ExternalCardNo,
                        BuyerPayAmount = Convert.ToInt64(request.BuyerPayAmount * 100)
                    };
                    consumeOrder.OffLineChannelExt = aliKouBeiExt.ToBsonDocument();

                    consumeOrder.ShopId = shopId;
                    if (shopId <= 0)
                    {
                        consumeOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                        consumeOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                        return new OffLineResponse();
                    }
                    //商户名称
                    consumeOrder.ShopName = await GetShopName(shopId);

                    #region 获取用户Id
                    var uid = await GetUserId(request.MallId, 5, request.BuyerUserId);
                    if (uid < 1)
                    {
                        consumeOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                        consumeOrder.UserId = 0;
                        consumeOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                    }
                    #endregion
                    userId = uid;
                    consumeOrder.UserId = uid;
                    await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);

                    //插入消费积分任务
                    var task = new OffLineConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = shopId,
                        MallID = request.MallId,
                        Channel = 5,
                        TradeSerialNo = request.TradeNo,
                        UserID = userId,
                        IsCompleted = true,
                        TradeNo = request.TradeNo,
                        ShopCode = request.ShopId,
                        PayChannel = OffLinePayChannel.AliKouBei,
                        ConsumeOrderId = consumeOrder.ID,
                    };

                    //消费
                    task.TradeTime = request.GmtPayment;
                    task.Amount = (double)request.TotalAmount;
                    task.TradeType = 1;
                    await _offLineConsumeBonusTaskRep.InsertAsync(task);

                }
                //退货退积分
                else
                {
                    //所有线下订单
                    var consumeRefundOrderList = await _offLineConsumeRefundOrderRep.GetOffLineOrderList(request.OutRefundNo);
                    var successOrder = consumeRefundOrderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                    if (successOrder != null)
                    {
                        return new OffLineResponse();
                    }

                    OffLineConsumeRefundOrder consumeRefundOrder = consumeRefundOrderList.Where(x => x.PayChannel == OffLinePayChannel.AliKouBei).FirstOrDefault();
                    if (consumeRefundOrder == null)
                    {
                        consumeRefundOrder = new OffLineConsumeRefundOrder();
                        consumeRefundOrder.RefundTradeNo = request.OutRefundNo;
                        consumeRefundOrder.FailReason = "";
                        consumeRefundOrder.CreateTime = DateTime.Now;
                    }
                    consumeRefundOrder.TradeNo = request.TradeNo;
                    consumeRefundOrder.PlatformType = OffLinePlatformType.Ali;
                    consumeRefundOrder.ProductType = OffLineProductType.AliKouBei;
                    consumeRefundOrder.CommitType = OffLineCommitType.None;
                    consumeRefundOrder.PayChannel = OffLinePayChannel.AliKouBei;
                    consumeRefundOrder.Status = OffLineSyncStatus.WaitSync;
                    consumeRefundOrder.RefundAmount = Convert.ToInt64(request.BuyerRefundAmount * 100);
                    consumeRefundOrder.MallId = request.MallId;
                    consumeRefundOrder.ChannelMallId = request.AliMallId;
                    consumeRefundOrder.ChannelShopId = request.ShopId;
                    consumeRefundOrder.RefundTime = request.GmtRefund;
                    consumeRefundOrder.UpdateTime = DateTime.Now;

                    //渠道扩展信息
                    OffLineAliKouBeiExtendInfo aliKouBeiExt = new OffLineAliKouBeiExtendInfo()
                    {
                        StoreName = request.ShopName,
                        CategoryId = request.CategoryId,
                        CategoryName = request.CategoryName,
                        CardTemplateId = request.CardTemplateId,
                        CardNo = request.CardNo,
                        ExternalCardNo = request.ExternalCardNo
                    };
                    consumeRefundOrder.OffLineChannelExt = aliKouBeiExt.ToBsonDocument();

                    consumeRefundOrder.ShopId = shopId;
                    if (shopId <= 0)
                    {
                        consumeRefundOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                        consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineShopNotExists, ResponseCode.OffLineShopNotExists.Description());
                    }

                    //商户名称
                    consumeRefundOrder.ShopName = await GetShopName(shopId);

                    #region 获取用户Id

                    var uid = await GetUserId(request.MallId, 5, request.BuyerUserId);
                    if (uid < 1)
                    {
                        consumeRefundOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                        consumeRefundOrder.UserId = 0;
                        consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                    }
                    #endregion
                    userId = uid;
                    consumeRefundOrder.UserId = uid;

                    await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);

                    //插入消费积分任务
                    var task = new OffLineConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = shopId,
                        MallID = request.MallId,
                        Channel = 5,
                        TradeSerialNo = request.TradeNo,
                        UserID = userId,
                        IsCompleted = true,
                        TradeNo = request.TradeNo,
                        ShopCode = request.ShopId,
                        PayChannel = OffLinePayChannel.AliKouBei,
                        RefundConsumeOrderId = consumeRefundOrder.ID
                    };
                    task.RefundAmount = (double)request.BuyerRefundAmount;
                    task.RefundTime = request.GmtRefund;
                    task.ReturnSerialNo = request.OutRefundNo;
                    task.OutTradeNo = request.OutTradeNo;
                    task.TradeType = request.TradeType;
                    await _offLineConsumeBonusTaskRep.InsertAsync(task);
                }
                return new OffLineResponse();
            }
            catch (Exception ex)
            {
                return new OffLineResponse(500, ex.ToString());
            }
        }
        /// <summary>
        /// 天猫云mall商圈交易通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OffLineResponse> AliTmallOrder(AliTmallOffLineOrderRequest request)
        {
            try
            {
                //获取第三方ID类型
                var tpstId = "";
                int channel = 0;
                //商户Id
                long shopId = 0;
                //用户Id
                long userId = 0;
                OffLineProductType productType = OffLineProductType.None;
                //直联商户
                if (request.MallCellType.ToUpper() == "SHOPID")
                {
                    tpstId = "alipay";
                    channel = 8;
                    productType = OffLineProductType.AliDirect;
                }//间联商户
                else if (request.MallCellType.ToUpper() == "SMID")
                {
                    tpstId = "alipay_sm";
                    channel = 80;
                    productType = OffLineProductType.AliIndirect;
                }
                else
                {
                    tpstId = "alipay_sm";
                    channel = 80;
                    productType = OffLineProductType.AliIndirect;
                }
                //获取商户Id
                if (string.IsNullOrEmpty(request.MallStoreId) || !long.TryParse(request.MallStoreId, out shopId))
                {
                    shopId = await GetMallcooShopId(request.MallId, tpstId, request.ShopId, false);
                }
                //正向交易判重
                if (request.TradeType != 2)
                {
                    //所有线下订单
                    var orderList = await _offLineConsumeOrderRep.GetOffLineOrderList(request.TradeNo);
                    var successOrder = orderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                    if (successOrder != null)
                    {
                        return new OffLineResponse();
                    }
                    //天猫云mall订单
                    var aliWaitOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.TMallCloudMall && x.Status == OffLineSyncStatus.WaitSync).FirstOrDefault();
                    if (orderList.Count > 0 && aliWaitOrder != null)
                    {
                        return new OffLineResponse();
                    }

                    OffLineConsumeOrder consumeOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.TMallCloudMall).FirstOrDefault();
                    if (consumeOrder == null)
                    {
                        consumeOrder = new OffLineConsumeOrder();
                        consumeOrder.TradeNo = request.TradeNo;
                        consumeOrder.FailReason = "";
                        consumeOrder.CreateTime = DateTime.Now;
                    }
                    consumeOrder.Status = OffLineSyncStatus.WaitSync;
                    consumeOrder.Amount = Convert.ToInt64(request.TotalAmount * 100);
                    consumeOrder.TradeTime = request.GmtPayment;
                    consumeOrder.ChannelMallId = request.AliMallId;
                    consumeOrder.ChannelShopId = !string.IsNullOrEmpty(request.MallStoreId) ? request.MallStoreId : request.ShopId;
                    consumeOrder.ChannelUserId = request.BuyerUserId;
                    consumeOrder.PlatformType = OffLinePlatformType.Ali;
                    consumeOrder.ProductType = productType;
                    consumeOrder.CommitType = OffLineCommitType.None;
                    consumeOrder.MallId = request.MallId;
                    consumeOrder.PayChannel = OffLinePayChannel.TMallCloudMall;
                    consumeOrder.UpdateTime = DateTime.Now;
                    consumeOrder.ShopId = shopId;
                    consumeOrder.Multiplier = request.PointMultiple;

                    //渠道扩展信息
                    OffLineAliExtendInfo aliTmallExt = new OffLineAliExtendInfo()
                    {
                        MallCellType = request.MallCellType,
                        MallStoreId = request.MallStoreId,
                        OutTradeNo = request.OutTradeNo,
                        ShopId = request.ShopId,
                    };
                    consumeOrder.OffLineChannelExt = aliTmallExt.ToBsonDocument();

                    if (shopId <= 0)
                    {
                        consumeOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                        consumeOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                        return new OffLineResponse();
                    }
                    //商户名称
                    consumeOrder.ShopName = await GetShopName(shopId);
                    #region 获取用户Id
                    //获取用户Id
                    userId = await GetUserId(request.MallId, 5, request.BuyerUserId);
                    if (userId == 0)
                    {
                        consumeOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                        consumeOrder.UserId = 0;
                        consumeOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                    }
                    #endregion
                    consumeOrder.UserId = userId;
                    await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                    //插入消费积分任务
                    var task = new OffLineConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = shopId,
                        MallID = request.MallId,
                        Channel = channel,
                        TradeSerialNo = request.TradeNo,
                        UserID = userId,
                        IsCompleted = true,
                        TradeNo = request.TradeNo,
                        ShopCode = request.ShopId,
                        PayChannel = OffLinePayChannel.TMallCloudMall,
                        ConsumeOrderId = consumeOrder.ID
                    };

                    //消费
                    task.TradeTime = request.GmtPayment;
                    task.Amount = (double)request.TotalAmount;
                    task.TradeType = 1;
                    task.Multiplier = request.PointMultiple;
                    await _offLineConsumeBonusTaskRep.InsertAsync(task);
                }
                else
                {
                    //所有线下订单
                    var consumeRefundOrderList = await _offLineConsumeRefundOrderRep.GetOffLineOrderList(request.OutRefundNo);
                    var successOrder = consumeRefundOrderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                    if (successOrder != null)
                    {
                        return new OffLineResponse();
                    }
                    OffLineConsumeRefundOrder consumeRefundOrder = consumeRefundOrderList.Where(x => x.PayChannel == OffLinePayChannel.TMallCloudMall).FirstOrDefault();
                    if (consumeRefundOrder == null)
                    {
                        consumeRefundOrder = new OffLineConsumeRefundOrder();
                        consumeRefundOrder.RefundTradeNo = request.OutRefundNo;
                        consumeRefundOrder.CreateTime = DateTime.Now;
                        consumeRefundOrder.FailReason = "";
                    }
                    consumeRefundOrder.TradeNo = request.TradeNo;
                    consumeRefundOrder.Status = OffLineSyncStatus.WaitSync;
                    consumeRefundOrder.PlatformType = OffLinePlatformType.Ali;
                    consumeRefundOrder.ProductType = productType;
                    consumeRefundOrder.CommitType = OffLineCommitType.None;
                    consumeRefundOrder.PayChannel = OffLinePayChannel.TMallCloudMall;
                    consumeRefundOrder.UpdateTime = DateTime.Now;
                    consumeRefundOrder.RefundAmount = Convert.ToInt64(request.BuyerRefundAmount * 100);
                    consumeRefundOrder.MallId = request.MallId;
                    consumeRefundOrder.ChannelMallId = request.AliMallId;
                    consumeRefundOrder.RefundTime = request.GmtRefund;
                    consumeRefundOrder.UpdateTime = DateTime.Now;
                    consumeRefundOrder.ChannelShopId = !string.IsNullOrEmpty(request.MallStoreId) ? request.MallStoreId : request.ShopId;
                    consumeRefundOrder.ChannelUserId = request.BuyerUserId;

                    //渠道扩展信息
                    OffLineAliExtendInfo aliTmallExt = new OffLineAliExtendInfo()
                    {
                        MallCellType = request.MallCellType,
                        MallStoreId = request.MallStoreId,
                        OutTradeNo = request.OutTradeNo,
                        ShopId = request.ShopId
                    };
                    consumeRefundOrder.OffLineChannelExt = aliTmallExt.ToBsonDocument();

                    consumeRefundOrder.ShopId = shopId;
                    if (shopId <= 0)
                    {
                        consumeRefundOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                        consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineShopNotExists, ResponseCode.OffLineShopNotExists.Description());
                    }

                    //商户名称
                    consumeRefundOrder.ShopName = await GetShopName(shopId);

                    #region 获取用户Id
                    //获取用户Id
                    var uid = await GetUserId(request.MallId, 5, request.BuyerUserId);
                    if (uid == 0)
                    {
                        consumeRefundOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                        consumeRefundOrder.UserId = 0;
                        consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                    }
                    #endregion

                    userId = uid;
                    consumeRefundOrder.UserId = uid;

                    await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);

                    //插入积分任务
                    var task = new OffLineConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = shopId,
                        MallID = request.MallId,
                        Channel = channel,
                        TradeSerialNo = request.TradeNo,
                        UserID = userId,
                        IsCompleted = true,
                        TradeNo = request.TradeNo,
                        ShopCode = request.ShopId,
                        PayChannel = OffLinePayChannel.TMallCloudMall,
                        RefundConsumeOrderId = consumeRefundOrder.ID
                    };
                    task.RefundAmount = (double)request.BuyerRefundAmount;
                    task.RefundTime = request.GmtRefund;
                    task.ReturnSerialNo = request.OutRefundNo;
                    task.OutTradeNo = request.OutTradeNo;
                    task.TradeType = request.TradeType;
                    await _offLineConsumeBonusTaskRep.InsertAsync(task);
                }
                return new OffLineResponse();
            }
            catch (Exception ex)
            {
                if (ex is Raven.Rpc.HttpProtocol.Exceptions.InvokeTimeoutException)
                {
                    return new OffLineResponse((int)ResponseCode.TimeOut, ResponseCode.TimeOut.Description());
                }
                return new OffLineResponse(500, ex.ToString());
            }
        }


        #endregion


        #region 美团通知

        /// <summary>
        /// 天猫云mall商圈交易通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OffLineResponse> MeiTuanTrade(MeiTuanOffLineOrderRequest request)
        {
            try
            {
                //获取第三方ID类型
                int paraType = 0;
                int channel = 0;
                //商户Id
                long shopId = 0;
                //用户Id
                long userId = 0;
                OffLineProductType productType = OffLineProductType.None;
                //直联商户
                if (request.Source.ToUpper() == "MT")
                {
                    channel = 16;
                    paraType = 11;
                    productType = OffLineProductType.MeiTuanMall;
                }//间联商户
                else if (request.Source.ToUpper() == "DP")
                {
                    channel = 17;
                    paraType = 12;
                    productType = OffLineProductType.MeiTuanDianPing;
                }
                //获取商户Id
                if (string.IsNullOrEmpty(request.EventShopExternalCode) || !long.TryParse(request.EventShopExternalCode, out shopId))
                {
                    shopId = await GetMallcooShopId(request.MallId, "dianping", request.EventShopExternalCode, false);
                }
                string consumeItemId = $"{request.OrderId}_{request.ConsumeItemId ?? "0"}";
                //正向交易判重
                if (request.TradeType == 1)
                {
                    //所有线下订单
                    var orderList = await _offLineConsumeOrderRep.GetOffLineOrderList(request.TransactionId);
                    var successOrder = orderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                    if (successOrder != null)
                    {
                        return new OffLineResponse();
                    }
                    //天猫云mall订单
                    var mTWaitOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.MeiTuanMall && x.Status == OffLineSyncStatus.WaitSync).FirstOrDefault();
                    if (orderList.Count > 0 && mTWaitOrder != null)
                    {
                        return new OffLineResponse();
                    }

                    OffLineConsumeOrder consumeOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.MeiTuanMall).FirstOrDefault();
                    if (consumeOrder == null)
                    {
                        consumeOrder = new OffLineConsumeOrder();
                        consumeOrder.TradeNo = request.TransactionId;
                        consumeOrder.FailReason = "";
                        consumeOrder.CreateTime = DateTime.Now;
                    }
                    consumeOrder.Status = OffLineSyncStatus.WaitSync;
                    consumeOrder.Amount = string.IsNullOrEmpty(request.TradeAmount) ? 0 : Convert.ToInt64(request.TradeAmount);
                    consumeOrder.TradeTime = DateTime.Parse(request.EventTime);
                    consumeOrder.ChannelShopId = !string.IsNullOrEmpty(request.EventShopExternalCode) ? request.EventShopExternalCode : request.PlanShopExternalCode;
                    consumeOrder.ChannelMallId = request.OpPoiId;
                    consumeOrder.ChannelUserId = request.OpUserId;
                    consumeOrder.PlatformType = OffLinePlatformType.MeiTuan;
                    consumeOrder.ProductType = productType;
                    consumeOrder.CommitType = OffLineCommitType.None;
                    consumeOrder.MallId = request.MallId;
                    consumeOrder.PayChannel = OffLinePayChannel.MeiTuanMall;
                    consumeOrder.UpdateTime = DateTime.Now;
                    consumeOrder.ShopId = shopId;
                    consumeOrder.ConsumeItemId = consumeItemId;

                    //渠道扩展信息
                    OffLineMeiTuanExtendInfo mTmallExt = new OffLineMeiTuanExtendInfo()
                    {
                        Source = request.Source,
                        MallStoreId = request.EventShopExternalCode,
                        OutTradeNo = request.OrderId,
                        MemberCard = request.MemberCard,
                        PointsAccountId = request.PointsAccountId,
                        PointsAccountExternalCode = request.PointsAccountExternalCode,
                        PlanShopExternalCode = request.PlanShopExternalCode,
                        ConsumeItemId = request.ConsumeItemId
                    };
                    consumeOrder.OffLineChannelExt = mTmallExt.ToBsonDocument();

                    if (shopId <= 0)
                    {
                        consumeOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                        consumeOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                        return new OffLineResponse();
                    }
                    //商户名称
                    consumeOrder.ShopName = await GetShopName(shopId);
                    #region 获取用户Id
                    //获取用户Id
                    userId = await GetUserId(request.MallId, paraType, request.OpUserId);
                    if (userId == 0)
                    {
                        consumeOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                        consumeOrder.UserId = 0;
                        consumeOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                    }
                    #endregion
                    consumeOrder.UserId = userId;
                    await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                    //插入消费积分任务
                    var task = new OffLineConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = shopId,
                        MallID = request.MallId,
                        Channel = channel,
                        TradeSerialNo = consumeItemId,
                        UserID = userId,
                        IsCompleted = true,
                        TradeNo = request.TransactionId,
                        ShopCode = request.EventShopExternalCode,
                        PayChannel = OffLinePayChannel.MeiTuanMall,
                        ConsumeOrderId = consumeOrder.ID
                    };

                    //消费
                    task.TradeTime = consumeOrder.TradeTime;
                    task.Amount = Convert.ToDouble(request.TradeAmount)/100.00;
                    task.TradeType = 1;
                    await _offLineConsumeBonusTaskRep.InsertAsync(task);
                }
                else
                {
                    //所有线下订单
                    var consumeRefundOrderList = await _offLineConsumeRefundOrderRep.GetOffLineOrderList(request.TransactionId);
                    var successOrder = consumeRefundOrderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                    if (successOrder != null)
                    {
                        return new OffLineResponse();
                    }
                    //获取原消费单 目前存在问题：按照美团撤销核销返回内容无法关联上原单，只能按照订单id+消费项id 找最近的消费单作为原单
                    var consumeOrder = await _offLineConsumeOrderRep.GetOrderByConsumeItemId(consumeItemId, OffLinePayChannel.MeiTuanMall);
                    if (consumeOrder == null)
                    {
                        return new OffLineResponse();
                    }
                    OffLineConsumeRefundOrder consumeRefundOrder = consumeRefundOrderList.Where(x => x.PayChannel == OffLinePayChannel.MeiTuanMall).FirstOrDefault();
                    if (consumeRefundOrder == null)
                    {
                        consumeRefundOrder = new OffLineConsumeRefundOrder();
                        consumeRefundOrder.RefundTradeNo = request.TransactionId;
                        consumeRefundOrder.CreateTime = DateTime.Now;
                        consumeRefundOrder.FailReason = "";
                    }
                    consumeRefundOrder.TradeNo = consumeOrder.TradeNo;
                    consumeRefundOrder.Status = OffLineSyncStatus.WaitSync;
                    consumeRefundOrder.PlatformType = OffLinePlatformType.MeiTuan;
                    consumeRefundOrder.ProductType = productType;
                    consumeRefundOrder.CommitType = OffLineCommitType.None;
                    consumeRefundOrder.PayChannel = OffLinePayChannel.MeiTuanMall;
                    consumeRefundOrder.UpdateTime = DateTime.Now;
                    consumeRefundOrder.RefundAmount = string.IsNullOrEmpty(request.TradeAmount) ? 0 : Convert.ToInt64(request.TradeAmount);
                    consumeRefundOrder.MallId = request.MallId;
                    consumeRefundOrder.RefundTime = DateTime.Parse(request.EventTime);
                    consumeRefundOrder.UpdateTime = DateTime.Now;
                    consumeRefundOrder.ChannelShopId = !string.IsNullOrEmpty(request.EventShopExternalCode) ? request.EventShopExternalCode : request.PlanShopExternalCode;
                    consumeRefundOrder.ChannelMallId = request.OpPoiId;
                    consumeRefundOrder.ChannelUserId = request.OpUserId;

                    //渠道扩展信息
                    OffLineMeiTuanExtendInfo mTmallExt = new OffLineMeiTuanExtendInfo()
                    {
                        Source = request.Source,
                        MallStoreId = request.EventShopExternalCode,
                        OutTradeNo = request.OrderId,
                        MemberCard = request.MemberCard,
                        PointsAccountId = request.PointsAccountId,
                        PointsAccountExternalCode = request.PointsAccountExternalCode,
                        PlanShopExternalCode = request.PlanShopExternalCode,
                        ConsumeItemId = request.ConsumeItemId
                    };
                    consumeRefundOrder.OffLineChannelExt = mTmallExt.ToBsonDocument();

                    consumeRefundOrder.ShopId = shopId;
                    if (shopId <= 0)
                    {
                        consumeRefundOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                        consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineShopNotExists, ResponseCode.OffLineShopNotExists.Description());
                    }

                    //商户名称
                    consumeRefundOrder.ShopName = await GetShopName(shopId);

                    #region 获取用户Id
                    //获取用户Id
                    var uid = await GetUserId(request.MallId, paraType, request.OpUserId);
                    if (uid == 0)
                    {
                        consumeRefundOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                        consumeRefundOrder.UserId = 0;
                        consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                        return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                    }
                    #endregion

                    userId = uid;
                    consumeRefundOrder.UserId = uid;

                    await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);

                    //插入积分任务
                    var task = new OffLineConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = shopId,
                        MallID = request.MallId,
                        Channel = channel,
                        TradeSerialNo = consumeOrder.TradeNo,
                        UserID = userId,
                        IsCompleted = true,
                        TradeNo = consumeOrder.TradeNo,
                        PayChannel = OffLinePayChannel.MeiTuanMall,
                        RefundConsumeOrderId = consumeRefundOrder.ID
                    };
                    task.RefundAmount = Convert.ToDouble(request.TradeAmount)/100.00;
                    task.RefundTime = consumeRefundOrder.RefundTime;
                    task.ReturnSerialNo = request.TransactionId;
                    task.OutTradeNo = request.OrderId;
                    task.TradeType = request.TradeType;
                    await _offLineConsumeBonusTaskRep.InsertAsync(task);
                }
                return new OffLineResponse();
            }
            catch (Exception ex)
            {
                if (ex is Raven.Rpc.HttpProtocol.Exceptions.InvokeTimeoutException)
                {
                    return new OffLineResponse((int)ResponseCode.TimeOut, ResponseCode.TimeOut.Description());
                }
                return new OffLineResponse(500, ex.ToString());
            }
        }

        #endregion

        #region Lakala
        public async Task<LaResponse<CreateOrderResponse>> CreateOrder(CreateOrderRequest request)
        {
            if (await _offLineOrderRep.ExistsOutOrderId(request.PosOrderId))
                return GetErrorResponse<CreateOrderResponse>(ResponseCode.OutOrderExistsed);
            var order = new OffLineOrder
            {
                DevelopShopId = request.DevelopShopid,
                PosOrderId = request.PosOrderId,
                PosId = request.PosId,
                MallCardNo = request.MallCardNo,
                CashierId = request.CashierId,
                Amount = request.Amount,
                CreateTime = DateTime.Now,
                Status = OrderState.Created,
                MallId = request.MallId,
                ID = StringUtils.GenerateId(PayCenterConst.PayOrderPre, "", _cacheService.IncByKey(PayCenterConst.LakalaPayIncKey))
            };
            await _offLineOrderRep.InsertAsync(order);
            var res = new CreateOrderResponse
            {
                CreateTime = order.CreateTime,
                OrderId = order.ID,
            };
            return LaResponse<CreateOrderResponse>.CreateResponse(res);
        }

        public async Task<LaResponse> SyncOrder(SyncOrderRequest request)
        {
            var order = await _offLineOrderRep.GetAsync(request.OrderId);
            if (order == null)
                return GetErrorResponse(ResponseCode.OrderNotExists);
            if (order.Status != OrderState.Created)
                return GetErrorResponse(ResponseCode.OrderStateError);
            order.TotalDiscount = request.TotalDiscount;
            order.Coupons = request.Coupons?.Select(c => new CouponInfo
            {
                VCode = c.VCode,
                DiscountAmount = c.Discount,
            }).ToList();
            order.PayableAmount = request.PayableAmount;
            order.Status = OrderState.WaittingPay;
            await _offLineOrderRep.InsertOrUpdateAsync(order, false);
            return new LaResponse();
        }

        public async Task<LaResponse> SyncPayResult(SyncPayResultRequest request)
        {
            var order = await _offLineOrderRep.GetAsync(request.OrderId);
            if (order == null)
                return GetErrorResponse(ResponseCode.OrderNotExists);
            if (request.PayTime == DateTime.MinValue)
                return GetErrorResponse(ResponseCode.PayTimeNull);
            order.PaymentAmount = request.PaymentAmount;
            order.TradeSerialNo = request.TradeSerialNo;
            order.PayType = request.PayType;
            order.PayMethod = request.PayMethod;
            order.Status = OrderState.Payed;
            order.PayTime = request.PayTime;
            await _offLineOrderRep.InsertOrUpdateAsync(order, false);
            return new LaResponse();
        }

        public async Task<LaResponse<OrderQueryResponse>> OrderQuery(OrderQueryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.DevelopShopId) && string.IsNullOrWhiteSpace(request.PosId))
            {
                return GetErrorResponse<OrderQueryResponse>(ResponseCode.NotAllNull, "商户号", "终端号");
            }
            var list =
                await
                    _offLineOrderRep.GetList(request.OrderId, request.SearcStartTime, request.SearchEndTime,
                        request.PayStartTime, request.PayEndTime, request.PayMethod,
                        request.TradeSerialNo, request.DevelopShopId, request.PosId, request.Statues, request.PageSize,
                        request.MinId, request.PayType);
            var resList = list.Item1.Select(o => new OrderInfo
            {
                OrderId = o.ID,
                Amount = o.Amount,
                CashierId = o.CashierId,
                Coupons = o.Coupons?.Select(c => new Coupon
                {
                    VCode = c.VCode,
                    Discount = c.DiscountAmount
                }).ToList(),
                CreatTime = o.CreateTime,
                DevelopShopId = o.DevelopShopId,
                MallCardNo = o.MallCardNo,
                PayMethod = o.PayMethod,
                PaymentAmount = o.PaymentAmount,
                PayType = o.PayType,
                PayableAmount = o.PayableAmount,
                PayTime = o.PayTime,
                TotalDiscount = o.TotalDiscount,
                PosOrderId = o.PosOrderId,
                PostId = o.PosId,
                TradeSerialNo = o.TradeSerialNo,
                Statues = (int)o.Status,
            }).ToList();
            var res = new OrderQueryResponse
            {
                Count = list.Item2,
                Data = resList,
            };
            return LaResponse<OrderQueryResponse>.CreateResponse(res);
        }

        public async Task<LaResponse<RefundResponse>> Refund(RefundRequest request)
        {
            if (!await _offLineOrderRep.Exists(request.OrderId))
                return LaResponse<RefundResponse>.Error((int)ResponseCode.OfflineOrderNotExists, "未查询到该笔订单");
            if (await _offLineRefundRep.ExistsedOutRefundId(request.OutRefundId))
                return LaResponse<RefundResponse>.Error((int)ResponseCode.OfflineRefundOrderIsExists, "已存在此笔退款单");
            var refund = new OffLineRefundOrder
            {
                OrderId = request.OrderId,
                OutRefundId = request.OutRefundId,
                RefundAmount = request.ReturnAmount,
                PosId = request.PosId,
                CashierId = request.CashierId,
                ReturnMethod = request.ReturnMethod,
                DevelopShopId = request.DevelopShopId,
                CreateTime = DateTime.Now,
                MallId = request.MallId,
                Status = 1,
                ID = StringUtils.GenerateId(PayCenterConst.RefundOrderPre, "", _cacheService.IncByKey(PayCenterConst.LakalaRefundIncKey)),
            };
            await _offLineRefundRep.InsertAsync(refund);
            await _offLineOrderRep.UpdateStatus(request.OrderId, OrderState.Refunded);
            var res = new RefundResponse
            {
                CreateTime = refund.CreateTime,
                RefundId = refund.ID,
            };
            return LaResponse<RefundResponse>.CreateResponse(res);
        }

        public async Task<LaResponse> SyncRefund(RefundResultRequest request)
        {
            var refund = await _offLineRefundRep.GetAsync(request.RefundId);
            if (refund == null)
                return LaResponse.Error((int)ResponseCode.OffLineRefundOrderNotFund, "未找到退款单");
            refund.ReturnId = request.RefundOrderId;
            refund.Status = request.Statues;
            await _offLineRefundRep.InsertOrUpdateAsync(refund, false);
            return new LaResponse();
        }

        public async Task<LaResponse<RefundQueryResponse>> RefundQuery(RefundQueryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.DevlopShopId) && string.IsNullOrWhiteSpace(request.PosId))
            {
                return GetErrorResponse<RefundQueryResponse>(ResponseCode.NotAllNull, "商户号", "终端号");
            }
            var tuple =
                await
                    _offLineRefundRep.GetList(request.RefundId, request.SearchStartTime, request.SearchEndTime,
                        request.ReturnId, request.PosId, request.DevlopShopId,
                        request.Statues, request.PageSize, request.MinId);
            var list = tuple.Item1.Select(r => new RefundInfo
            {
                CashierId = r.CashierId,
                CreateTime = r.CreateTime,
                RefundAmount = r.RefundAmount,
                PosId = r.PosId,
                RefundOrderId = r.ID,
                ReturnMethod = r.ReturnMethod,
                ReturnId = r.ReturnId,
                OutRefundId = r.OutRefundId,
                DevlopShopId = r.DevelopShopId,
                Statues = r.Status,
            }).ToList();
            var res = new RefundQueryResponse
            {
                Count = tuple.Item2,
                Data = list,
            };
            return LaResponse<RefundQueryResponse>.CreateResponse(res);
        }

        public async Task<LaResponse> CancelOrder(CancelOrderRequest request)
        {
            var order = await _offLineOrderRep.GetAsync(request.OrderId);
            if (order == null)
                return LaResponse.Error((int)ResponseCode.OfflineOrderIdNotExists, "订单号不存在");
            if (order.Status == OrderState.Payed || order.Status == OrderState.Refunded)
                return LaResponse.Error((int)ResponseCode.OffLineCancelOrderFail, "取消失败，订单已支付或已退款");
            await _offLineOrderRep.UpdateStatus(request.OrderId, OrderState.Canceled);
            return new LaResponse();
        }

        #endregion

        LaResponse<T> GetErrorResponse<T>(ResponseCode code, params string[] args)
        {
            return LaResponse<T>.Error((int)code, string.Format(code.Description(), args));
        }
        LaResponse GetErrorResponse(ResponseCode code, params string[] args)
        {
            return LaResponse.Error((int)code, string.Format(code.Description(), args));
        }

        #region  微信通知

        /// <summary>
        /// 微信商圈通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OffLineResponse> WxOrder(WxOffLineOrderRequest request)
        {
            try
            {
                //验签
                var result = ConvertFromJson<WxPayTradeNotice>(request.NotifyStr);
                //验证通知信息
                if (result == null)
                {
                    _log.Info("微信商圈通知异常：通知类型不正确，通知数据：" + request.NotifyStr);
                    return new OffLineResponse();
                }
                //交易类型
                int tradeType = 0;
                //消费
                if (result.Event_Type.IndexOf("TRANSACTION.SUCCESS") > 0)
                {
                    tradeType = 1;
                }
                //退款
                else if (result.Event_Type.Equals("MALL_REFUND.SUCCESS"))
                {
                    tradeType = 2;
                }
                //会员积分服务授权通知
                else if (result.Event_Type.Equals("MALL_AUTH.ACTIVATE_CARD"))
                {
                    tradeType = 3;
                }
                //会员卡激活通知（支付完成页半屏开卡）
                else if (result.Event_Type.Equals("MEMBERCARD.ACTIVATE_CARD"))
                {
                    tradeType = 4;
                }
                else
                {
                    _log.Info("微信商圈通知异常：交易失败，result.Event_Type为" + result.Event_Type + ",通知数据：" + request.NotifyStr);
                    return new OffLineResponse();
                }

                var data = result.Resource;
                if (data != null && !string.IsNullOrEmpty(data.Ciphertext))
                {
                    //解密
                    var dataString = WxAesGcmUtil.AesGcmDecrypt(data.Associated_Data, data.Nonce, data.Ciphertext);
                    _log.Info("微信商圈通知数据：" + dataString);

                    if (tradeType == 3)
                    {
                        await WxAuthBusinessHandle(result, dataString, tradeType);
                    }
                    else if (tradeType == 4)
                    {
                        return await WxMemberCardActivateBusinessHandle(result, dataString, tradeType);
                    }
                    else
                    {
                        return await WxConsumeBusinessHandle(dataString, tradeType);
                    }
                }
                return new OffLineResponse();
            }
            catch (Exception ex)
            {
                if (ex is Raven.Rpc.HttpProtocol.Exceptions.InvokeTimeoutException)
                {
                    return new OffLineResponse((int)ResponseCode.TimeOut, ResponseCode.TimeOut.Description());
                }
                _log.Info("微信商圈通知异常：" + ex.ToString() + "--通知数据：" + request.NotifyStr);
                return new OffLineResponse((int)ResponseCode.OfflineNotifyIsNull, ResponseCode.OfflineNotifyIsNull.Description());
            }
        }

        /// <summary>
        /// 获取通知参数
        /// </summary>
        /// <param name="dataString"></param>
        /// <param name="tradeType"></param>
        /// <returns></returns>
        private WxTradeNoticeParameters WxTradeNoticePara(string dataString, int tradeType)
        {

            WxTradeNoticeParameters tradeData = new WxTradeNoticeParameters();
            if (tradeType == 1)
            {
                //转换为对象
                var paymentData = Newtonsoft.Json.JsonConvert.DeserializeObject<WxTradeNoticeData>(dataString);
                tradeData = new WxTradeNoticeParameters
                {
                    MchId = paymentData.Mchid,
                    MerchantName = paymentData.Merchant_Name,
                    ShopName = paymentData.Shop_Name,
                    ShopNumber = paymentData.Shop_Number,
                    OpenId = paymentData.Openid,
                    AppId = paymentData.Appid,
                    PayAmount = paymentData.Amount,
                    TradeType = 1,
                    TransactionId = paymentData.Transaction_Id,
                    PayTime = paymentData.Time_End,
                    CommitTag = paymentData.Commit_Tag,
                    Code = paymentData.Code,
                };
                if (!string.IsNullOrEmpty(paymentData.Commit_Tag))
                {
                    tradeData.CommitType = 2;
                }
                else
                {
                    tradeData.CommitType = 1;
                }
            }
            else
            {
                //转换为对象
                var refundData = Newtonsoft.Json.JsonConvert.DeserializeObject<WxMallRefundNoticeData>(dataString);
                tradeData = new WxTradeNoticeParameters
                {
                    MchId = refundData.Mchid,
                    MerchantName = refundData.Merchant_Name,
                    ShopName = refundData.Shop_Name,
                    ShopNumber = refundData.Shop_Number,
                    OpenId = refundData.Openid,
                    AppId = refundData.Appid,
                    PayAmount = refundData.Pay_Amount,
                    TradeType = 2,
                    TransactionId = refundData.Transaction_Id,
                    RefundAmount = refundData.Refund_Amount,
                    RefundId = refundData.Refund_Id,
                    RefundTime = refundData.Refund_Time
                };
            }
            return tradeData;
        }



        /// <summary>
        /// 微信消费业务处理
        /// </summary>
        /// <param name="dataString"></param>
        /// <param name="tradeType"></param>
        /// <returns></returns>
        private async Task<OffLineResponse> WxConsumeBusinessHandle(string dataString, int tradeType)
        {
            //通知参数
            WxTradeNoticeParameters tradeData = WxTradeNoticePara(dataString, tradeType);
            //商场Id
            long mallId = 0;
            //商户号
            string mchId = tradeData.MchId;
            long shopId = 0;
            //用户id
            long userId = 0;

            //转换shopId
            long.TryParse(tradeData.ShopNumber, out shopId);

            //消费数据，验证是否重复
            if (tradeType == 1)
            {
                if (string.IsNullOrEmpty(tradeData.Code) && string.IsNullOrEmpty(tradeData.OpenId))
                {
                    return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                }
                //所有线下订单
                var orderList = await _offLineConsumeOrderRep.GetOffLineOrderList(tradeData.TransactionId);
                var successOrder = orderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                if (successOrder != null)
                {
                    return new OffLineResponse();
                }

                OffLineConsumeOrder consumeOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.WeiXinMall).FirstOrDefault();

                long pointsAmount = 0;

                long.TryParse(tradeData.PayAmount, out pointsAmount);
                decimal amount = 0;
                if (pointsAmount > 0)
                {
                    amount = Convert.ToDecimal(Math.Round(pointsAmount * 0.01, 2));
                }

                if (consumeOrder == null)
                {
                    consumeOrder = new OffLineConsumeOrder();
                    consumeOrder.TradeNo = tradeData.TransactionId;
                    consumeOrder.CreateTime = DateTime.Now;
                    consumeOrder.CommitType = tradeData.CommitType == 2 ? OffLineCommitType.manual : OffLineCommitType.Auto;
                }
                consumeOrder.ProductType = OffLineProductType.WeiXinMall;
                consumeOrder.UpdateTime = DateTime.Now;
                consumeOrder.Status = OffLineSyncStatus.WaitSync;
                consumeOrder.PlatformType = OffLinePlatformType.WeiXin;
                consumeOrder.PayChannel = OffLinePayChannel.WeiXinMall;
                consumeOrder.ChannelMallId = tradeData.AppId;
                consumeOrder.ChannelShopId = tradeData.ShopNumber;
                consumeOrder.ChannelUserId = tradeData.OpenId;
                //这边逻辑不好，应该是需要先判断是商圈3.0还是2.0
                if (!string.IsNullOrEmpty(tradeData.Code))
                {
                    consumeOrder.ChannelUserId = tradeData.Code;
                }
                consumeOrder.Amount = pointsAmount;
                consumeOrder.TradeTime = Convert.ToDateTime(tradeData.PayTime);
                consumeOrder.FailReason = "";
                consumeOrder.UpdateTime = DateTime.Now;
                consumeOrder.ShopId = shopId;

                //通过支付商户号查询商场mallId
                mallId = await GetMallIdByMchId(mchId);
                consumeOrder.MallId = mallId;

                //渠道扩展信息
                OffLineWxExtendInfo wxExt = new OffLineWxExtendInfo()
                {
                    AppId = tradeData.AppId,
                    MchId = tradeData.MchId,
                    MerchantName = tradeData.MerchantName,
                    StoreName = tradeData.ShopName,
                    CommitTag = tradeData.CommitTag,
                    Code = tradeData.Code,
                    OpenId = tradeData.OpenId
                };
                consumeOrder.OffLineChannelExt = wxExt.ToBsonDocument();

                if (!string.IsNullOrEmpty(tradeData.OpenId))
                {
                    //获取用户信息
                    userId = await GetUserId(mallId, 7, tradeData.OpenId);
                    consumeOrder.UserId = userId;
                }

                //优先通过会员卡code获取用户Id
                if (!string.IsNullOrEmpty(tradeData.Code))
                {
                    //获取用户信息
                    userId = await GetUserId(mallId, 9, tradeData.Code);
                    consumeOrder.UserId = userId;
                }
                else if (!string.IsNullOrEmpty(tradeData.OpenId))
                {
                    //获取用户信息
                    userId = await GetUserId(mallId, 7, tradeData.OpenId);
                    consumeOrder.UserId = userId;
                }

                //校验商户Id
                if (shopId <= 0)
                {
                    consumeOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                    consumeOrder.Status = OffLineSyncStatus.Failed;
                    await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                    return new OffLineResponse((int)ResponseCode.OffLineShopNotExists, ResponseCode.OffLineShopNotExists.Description());
                }
                //商户名称
                consumeOrder.ShopName = await GetShopName(shopId);
                //校验商场
                if (mallId <= 0)
                {
                    consumeOrder.FailReason = "未通过商场ID(平台)找到商场";
                    consumeOrder.Status = OffLineSyncStatus.Failed;
                    await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                    return new OffLineResponse();
                }

                //if (userId < 1)
                //{
                //    consumeOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                //    consumeOrder.UserId = 0;
                //    consumeOrder.Status = OffLineSyncStatus.Failed;
                //    await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                //    return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                //}
                await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);

                //插入消费积分任务
                var task = new OffLineConsumeBonusTask
                {
                    DeviceID = "",
                    ShopId = shopId,
                    MallID = mallId,
                    Channel = 9,
                    TradeSerialNo = tradeData.TransactionId,
                    UserID = userId,
                    IsCompleted = true,
                    TradeNo = tradeData.TransactionId,
                    ShopCode = tradeData.ShopNumber,
                    ConsumeOrderId = consumeOrder.ID,
                };

                if (userId < 1)
                {
                    task.ChannelUserId = tradeData.OpenId;
                    task.ChannelAssistUserId = tradeData.Code;
                }

                //消费
                task.TradeTime = Convert.ToDateTime(tradeData.PayTime);
                task.Amount = (double)amount;
                task.TradeType = 1;
                task.PayChannel = OffLinePayChannel.WeiXinMall;
                await _offLineConsumeBonusTaskRep.InsertAsync(task);
            }
            else
            {
                //所有线下订单
                var consumeRefundOrderList = await _offLineConsumeRefundOrderRep.GetOffLineOrderList(tradeData.RefundId);
                var successOrder = consumeRefundOrderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                if (successOrder != null)
                {
                    return new OffLineResponse();
                }

                long pointsAmount = 0;
                //退货
                long.TryParse(tradeData.RefundAmount, out pointsAmount);
                decimal amount = 0;
                if (pointsAmount > 0)
                {
                    amount = Convert.ToDecimal(Math.Round(pointsAmount * 0.01, 2));
                }

                OffLineConsumeRefundOrder consumeRefundOrder = consumeRefundOrderList.Where(x => x.PayChannel == OffLinePayChannel.WeiXinMall).FirstOrDefault();
                if (consumeRefundOrder == null)
                {
                    consumeRefundOrder = new OffLineConsumeRefundOrder();
                    consumeRefundOrder.RefundTradeNo = tradeData.RefundId;
                    consumeRefundOrder.CreateTime = DateTime.Now;
                    consumeRefundOrder.FailReason = "";
                }
                consumeRefundOrder.TradeNo = tradeData.TransactionId;
                consumeRefundOrder.Status = OffLineSyncStatus.WaitSync;
                consumeRefundOrder.PlatformType = OffLinePlatformType.WeiXin;
                consumeRefundOrder.ProductType = OffLineProductType.WeiXinMall;
                consumeRefundOrder.CommitType = OffLineCommitType.None;
                consumeRefundOrder.PayChannel = OffLinePayChannel.WeiXinMall;
                consumeRefundOrder.UpdateTime = DateTime.Now;
                consumeRefundOrder.RefundAmount = pointsAmount;
                consumeRefundOrder.ChannelMallId = tradeData.AppId;
                consumeRefundOrder.ChannelShopId = tradeData.ShopNumber;
                consumeRefundOrder.ChannelUserId = tradeData.OpenId;
                consumeRefundOrder.RefundTime = Convert.ToDateTime(tradeData.RefundTime);
                consumeRefundOrder.ShopId = shopId;

                //渠道扩展信息
                OffLineWxExtendInfo wxExt = new OffLineWxExtendInfo()
                {
                    AppId = tradeData.AppId,
                    MchId = tradeData.MchId,
                    MerchantName = tradeData.MerchantName,
                    StoreName = tradeData.ShopName,
                    CommitTag = tradeData.CommitTag
                };
                consumeRefundOrder.OffLineChannelExt = wxExt.ToBsonDocument();

                //通过支付商户号查询商场mallId
                mallId = await GetMallIdByMchId(mchId);
                consumeRefundOrder.MallId = mallId;


                if (!string.IsNullOrEmpty(tradeData.OpenId))
                {
                    //获取用户信息
                    userId = await GetUserId(mallId, 7, tradeData.OpenId);
                    consumeRefundOrder.UserId = userId;
                }

                if (shopId <= 0)
                {
                    consumeRefundOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                    consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                    await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                    return new OffLineResponse((int)ResponseCode.OffLineShopNotExists, ResponseCode.OffLineShopNotExists.Description());
                }
                //商户名称
                consumeRefundOrder.ShopName = await GetShopName(shopId);

                if (mallId <= 0)
                {
                    consumeRefundOrder.FailReason = "未通过商场ID(平台)找到商场";
                    consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                    await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                    return new OffLineResponse();
                }

                if (userId < 1)
                {
                    consumeRefundOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                    consumeRefundOrder.UserId = 0;
                    await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                    return new OffLineResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                }

                consumeRefundOrder.UserId = userId;
                await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);

                //插入消费积分任务
                var task = new OffLineConsumeBonusTask
                {
                    DeviceID = "",
                    ShopId = shopId,
                    MallID = mallId,
                    Channel = 9,
                    TradeSerialNo = tradeData.TransactionId,
                    UserID = userId,
                    IsCompleted = true,
                    TradeNo = tradeData.TransactionId,
                    ShopCode = tradeData.ShopNumber,
                    PayChannel = OffLinePayChannel.WeiXinMall,
                    RefundConsumeOrderId = consumeRefundOrder.ID,
                };

                task.PayChannel = OffLinePayChannel.WeiXinMall;
                task.RefundAmount = (double)amount;
                task.RefundTime = Convert.ToDateTime(tradeData.RefundTime);
                task.ReturnSerialNo = tradeData.RefundId;
                task.OutTradeNo = tradeData.TransactionId;
                task.TradeType = 2;
                await _offLineConsumeBonusTaskRep.InsertAsync(task);
            }
            return new OffLineResponse();
        }


        /// <summary>
        /// 微信授权业务处理
        /// </summary>
        /// <param name="dataString"></param>
        /// <param name="tradeType"></param>
        /// <returns></returns>
        private async Task<OffLineResponse> WxAuthBusinessHandle(WxPayTradeNotice wxPayTradeNotice, string dataString, int tradeType)
        {
            //转换为对象
            var authData = Newtonsoft.Json.JsonConvert.DeserializeObject<WxMallAuthNoticeData>(dataString);
            //用户Id
            long userId = 0;

            //通过支付商户号查询商场mallId
            long mallId = await GetMallIdByMchId(authData.MchId);

            //优先通过会员卡code获取用户Id
            if (!string.IsNullOrEmpty(authData.Code))
            {
                //获取用户信息
                userId = await GetUserId(mallId, 9, authData.Code);
            }
            else if (!string.IsNullOrEmpty(authData.OpenId))
            {
                //获取用户信息
                userId = await GetUserId(mallId, 7, authData.OpenId);
            }

            Protocol.SignUserAuthRequest request = new Protocol.SignUserAuthRequest()
            {
                OffLinePayChannel = OffLinePayChannel.WeiXinMallVTwo,
                OpenId = authData.Code,
                MallID = mallId,
                UserId = userId,
                WxMiniOpenId = authData.OpenId
            };

            DateTime authorizeTime;
            if (!DateTime.TryParse(wxPayTradeNotice.Create_Time, out authorizeTime))
            {
                authorizeTime = DateTime.Now;
            }

            //会员开卡(进卡包) + 未授权会员积分服务
            if (authData.Auth_Type.Equals("REGISTERED_AND_AUTHORIZATION_MODE"))
            {
                request.AuthorizeState = AuthorizeState.AUTHORIZED;
                request.AuthorizeTime = authorizeTime;
                await _offlineAccountService.SignUserAuth(request);
            }
            else
            {
                request.AuthorizeState = AuthorizeState.UNAUTHORIZED;
            }
            //REGISTERED_AND_AUTHORIZATION_MODE：会员开卡(进卡包）+授权会员积分服务
            try
            {
                //同步用户中心
                await _userCenterClientWrap.UserOpenCardNotify(mallId, authData.Code, authData.OpenId, authorizeTime, authData.Activity_Id, authData.Reward_Points);
            }
            catch { }
            //渠道扩展信息
            WxbcVTwoOfflineSignFlow signFlow = new WxbcVTwoOfflineSignFlow
            {
                AuthType = authData.Auth_Type,
                Code = authData.Code,
                MchId = authData.MchId,
                OpenId = authData.OpenId,
                ActivityId = authData.Activity_Id,
                RewardPoints = authData.Reward_Points
            };
            //添加签约流水
            OfflineChannelSignFlow offlineChannelSignFlow = new OfflineChannelSignFlow()
            {
                MallId = mallId,
                UserId = userId,
                ChannelUserId = authData.Code,
                OffLinePayChannel = OffLinePayChannel.WeiXinMallVTwo,
                CreateTime = DateTime.Now,
                AuthorizeState = request.AuthorizeState,
                UpdateTime = DateTime.Now,
                Extend = signFlow.ToBsonDocument()
            };
            await _offlineChannelSignFlowRep.InsertAsync(offlineChannelSignFlow);
            return new OffLineResponse();
        }

        /// <summary>
        /// 微信会员卡激活业务处理
        /// </summary>
        /// <param name="wxPayTradeNotice">通知原文</param>
        /// <param name="dataString">解密后 JSON</param>
        /// <returns></returns>
        private async Task<OffLineResponse> WxMemberCardActivateBusinessHandle(WxPayTradeNotice wxPayTradeNotice, string dataString, int tradeType)
        {
            //转换为对象
            var activateData = Newtonsoft.Json.JsonConvert.DeserializeObject<WxMemberCardActivateNoticeData>(dataString);

            //用户Id
            long userId = 0;

            //member_source_mchid 为 null 时不推送用户中心
            bool isPush = !string.IsNullOrEmpty(activateData.Member_Source_MchId);

            //通过入会来源商户号查询商场mallId（为空时返回 0）
            long mallId = await GetMallIdByMchId(activateData.Member_Source_MchId);

            //激活时间（取自解密后 Event_Time，不依赖外层 Create_Time）
            DateTime activateTime;
            if (!DateTime.TryParse(activateData.Event_Time, out activateTime))
            {
                activateTime = DateTime.Now;
            }

            //优先通过会员卡code获取用户Id
            if (!string.IsNullOrEmpty(activateData.Code))
            {
                userId = await GetUserId(mallId, 9, activateData.Code);
            }
            //其次通过 member_source_openid（保证与积分推送 openid 一致）
            else if (!string.IsNullOrEmpty(activateData.Member_Source_OpenId))
            {
                userId = await GetUserId(mallId, 7, activateData.Member_Source_OpenId);
            }

            //同步用户中心（仅当 member_source_mchid 非空时推送）
            if (isPush)
            {
                try
                {
                    await _userCenterClientWrap.MemberCardActivateNotify(mallId, activateData.Code, activateData.Member_Source_OpenId, activateData.Member_Source_AppId, activateTime);
                }
                catch { }
            }

            //渠道扩展信息
            WxMemberCardActivateExtendInfo ext = new WxMemberCardActivateExtendInfo
            {
                EventType = activateData.Event_Type,
                CardId = activateData.Card_Id,
                Code = activateData.Code,
                EventTime = activateData.Event_Time,
                ActivateScene = activateData.Activate_Scene,
                OpenId = activateData.OpenId,
                UnionId = activateData.UnionId,
                OuterStr = activateData.Outer_Str,
                MemberSourceMchId = activateData.Member_Source_MchId,
                MemberSourceAppId = activateData.Member_Source_AppId,
                MemberSourceOpenId = activateData.Member_Source_OpenId
            };

            //写入开卡流水
            OfflineChannelCardFlow cardFlow = new OfflineChannelCardFlow()
            {
                MallId = mallId,
                UserId = userId,
                ChannelUserId = activateData.Code,
                OffLinePayChannel = OffLinePayChannel.WeiXinMallVTwo,
                CardId = activateData.Card_Id,
                ActivateScene = activateData.Activate_Scene,
                MemberSourceMchId = activateData.Member_Source_MchId,
                IsPush = isPush,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Extend = ext.ToBsonDocument()
            };
            await _offlineChannelCardFlowRep.InsertAsync(cardFlow);

            return new OffLineResponse();
        }

        #endregion



        /// <summary>
        ///云闪付线下订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Protocol.PayResponse> YunShanFuOrder(Protocol.YunShanFuTradeRequest request)
        {
            try
            {
                //验证通知信息
                if (request == null || string.IsNullOrEmpty(request.NotifyStr))
                {
                    return new Protocol.PayResponse((int)ResponseCode.OfflineNotifyIsNull, ResponseCode.OfflineNotifyIsNull.Description());
                }
                //交易类型
                int tradeType = 0;
                //用户id
                long userId = 0;
                //消费
                if (request.NotifyStr.IndexOf("MEMBER_DEAL") > 0)
                {
                    tradeType = 1;
                }
                //退款
                else if (request.NotifyStr.IndexOf("MEMBER_ROLLBACK") > 0)
                {
                    tradeType = 2;
                }
                else
                {
                    _log.Info("云闪付商圈通知异常：交易失败，result.eventType异常" + ",通知数据：" + request.NotifyStr);
                    return Protocol.PayResponse.Error("云闪付商圈通知eventType异常");
                }
                //通知参数
                var tradeData = await GetTradeNoticePara(request.NotifyStr, tradeType, request.MallId);
                //判断验签
                if (tradeData == null)
                {
                    return new Protocol.PayResponse((int)ResponseCode.OfflineValidateSignFailed, ResponseCode.OfflineValidateSignFailed.Description());
                }
                //外部商户号
                string shopCode = tradeData.MchId + "-" + tradeData.TermId;

                //校验shopId
                var shopId = await GetMallcooShopId(request.MallId, "yunshanfu", shopCode, false);

                //消费数据，验证是否重复
                if (tradeType == 1)
                {
                    //所有线下订单
                    var orderList = await _offLineConsumeOrderRep.GetOffLineOrderList(tradeData.TransactionId);
                    var successOrder = orderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                    if (successOrder != null)
                    {
                        return new Protocol.PayResponse();
                    }
                    //云闪付订单
                    var ysfWaitOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.YunShanFuMall && x.Status == OffLineSyncStatus.WaitSync).FirstOrDefault();
                    if (orderList.Count > 0 && ysfWaitOrder != null)
                    {
                        return new Protocol.PayResponse();
                    }
                    OffLineConsumeOrder consumeOrder = orderList.Where(x => x.PayChannel == OffLinePayChannel.YunShanFuMall).FirstOrDefault();

                    //时间处理
                    long pointsAmount = 0;
                    long.TryParse(tradeData.PayAmount, out pointsAmount);
                    decimal amount = 0;
                    if (pointsAmount > 0)
                    {
                        amount = Convert.ToDecimal(Math.Round(pointsAmount * 0.01, 2));
                    }
                    if (consumeOrder == null)
                    {
                        consumeOrder = new OffLineConsumeOrder();
                        consumeOrder.TradeNo = tradeData.TransactionId;
                        consumeOrder.CreateTime = DateTime.Now;
                        consumeOrder.TradeTime = DateTime.ParseExact(tradeData.PayTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    consumeOrder.MallId = request.MallId;
                    consumeOrder.ProductType = OffLineProductType.YunShanFuMall;
                    consumeOrder.UpdateTime = DateTime.Now;
                    consumeOrder.PlatformType = OffLinePlatformType.YunShanFu;
                    consumeOrder.PayChannel = OffLinePayChannel.YunShanFuMall;
                    consumeOrder.ChannelMallId = tradeData.AppId;
                    consumeOrder.ChannelUserId = tradeData.ChannelUserId;
                    consumeOrder.ChannelShopId = shopCode;
                    consumeOrder.Amount = pointsAmount;
                    consumeOrder.Status = OffLineSyncStatus.WaitSync;
                    consumeOrder.FailReason = "";
                    consumeOrder.UpdateTime = DateTime.Now;

                    //用户实付金额
                    long buyerPayAmount = 0;
                    long.TryParse(tradeData.BuyerPayAmount, out buyerPayAmount);

                    //渠道扩展信息
                    OffLineYsfExtendInfo ysfExt = new OffLineYsfExtendInfo()
                    {
                        OrderId = tradeData.TransactionId,
                        MerId = tradeData.MchId,
                        TermId = tradeData.TermId,
                        TraceNo = tradeData.OrderNo,
                        SettleAmt = buyerPayAmount,
                    };
                    consumeOrder.OffLineChannelExt = ysfExt.ToBsonDocument();
                    consumeOrder.ShopId = shopId;

                    if (shopId <= 0)
                    {
                        consumeOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                        consumeOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                        return new Protocol.PayResponse((int)ResponseCode.OffLineShopNotExists, ResponseCode.OffLineShopNotExists.Description());
                    }
                    //商户名称
                    consumeOrder.ShopName = await GetShopName(shopId);

                    //获取用户信息
                    userId = await GetUserId(request.MallId, 8, tradeData.ChannelUserId);
                    if (userId < 1)
                    {
                        consumeOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                        consumeOrder.UserId = 0;
                        consumeOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);
                        return new Protocol.PayResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                    }
                    consumeOrder.UserId = userId;
                    await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder, true);

                    //插入消费积分任务
                    var task = new OffLineConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = shopId,
                        MallID = request.MallId,
                        Channel = 12,
                        TradeSerialNo = tradeData.TransactionId,
                        UserID = userId,
                        IsCompleted = true,
                        TradeNo = tradeData.TransactionId,
                        ShopCode = tradeData.ShopNumber,
                        PayChannel = OffLinePayChannel.YunShanFuMall,
                        ConsumeOrderId = consumeOrder.ID
                    };

                    //消费
                    task.TradeTime = consumeOrder.TradeTime;
                    task.Amount = (double)amount;
                    task.TradeType = 1;
                    await _offLineConsumeBonusTaskRep.InsertAsync(task);
                }
                else
                {
                    //所有线下退单
                    var consumeRefundOrderList = await _offLineConsumeRefundOrderRep.GetOffLineOrderList(tradeData.RefundId);
                    var successOrder = consumeRefundOrderList.Where(it => it.Status == OffLineSyncStatus.Success).FirstOrDefault();
                    if (successOrder != null)
                    {
                        return new Protocol.PayResponse();
                    }

                    long pointsAmount = 0;
                    //退货
                    long.TryParse(tradeData.RefundAmount, out pointsAmount);
                    decimal amount = 0;
                    if (pointsAmount > 0)
                    {
                        amount = Convert.ToDecimal(Math.Round(pointsAmount * 0.01, 2));
                    }

                    OffLineConsumeRefundOrder consumeRefundOrder = consumeRefundOrderList.Where(x => x.PayChannel == OffLinePayChannel.YunShanFuMall).FirstOrDefault();
                    if (consumeRefundOrder == null)
                    {
                        consumeRefundOrder = new OffLineConsumeRefundOrder();

                        consumeRefundOrder.RefundTradeNo = tradeData.RefundId;
                        consumeRefundOrder.CreateTime = DateTime.Now;
                        consumeRefundOrder.FailReason = "";
                        consumeRefundOrder.RefundTime = DateTime.ParseExact(tradeData.RefundTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    consumeRefundOrder.TradeNo = tradeData.TransactionId;
                    consumeRefundOrder.Status = OffLineSyncStatus.WaitSync;
                    consumeRefundOrder.PlatformType = OffLinePlatformType.YunShanFu;
                    consumeRefundOrder.ProductType = OffLineProductType.YunShanFuMall;
                    consumeRefundOrder.CommitType = OffLineCommitType.None;
                    consumeRefundOrder.PayChannel = OffLinePayChannel.YunShanFuMall;
                    consumeRefundOrder.UpdateTime = DateTime.Now;
                    consumeRefundOrder.RefundAmount = pointsAmount;
                    consumeRefundOrder.MallId = request.MallId;
                    consumeRefundOrder.ChannelMallId = tradeData.AppId;
                    consumeRefundOrder.ChannelShopId = tradeData.MchId;
                    consumeRefundOrder.ChannelUserId = tradeData.ChannelUserId;

                    //结算金额
                    long settleAmount = 0;
                    long.TryParse(tradeData.BuyerPayAmount, out settleAmount);

                    //渠道扩展信息
                    OffLineYsfExtendInfo ysfExt = new OffLineYsfExtendInfo()
                    {
                        OrderId = tradeData.TransactionId,
                        MerId = tradeData.MchId,
                        TermId = tradeData.TermId,
                        TraceNo = tradeData.OrderNo,
                        SettleAmt = settleAmount,
                        RefundTraceNo = tradeData.ReturnOrderNo
                    };
                    consumeRefundOrder.OffLineChannelExt = ysfExt.ToBsonDocument();

                    consumeRefundOrder.ShopId = shopId;

                    if (shopId <= 0)
                    {
                        consumeRefundOrder.FailReason = "未通过消费商户Id(平台)找到商场对应商户";
                        consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                        return new Protocol.PayResponse((int)ResponseCode.OffLineShopNotExists, ResponseCode.OffLineShopNotExists.Description());
                    }

                    //商户名称
                    consumeRefundOrder.ShopName = await GetShopName(shopId);

                    //获取用户信息
                    userId = await GetUserId(request.MallId, 8, tradeData.ChannelUserId);
                    if (userId < 1)
                    {
                        consumeRefundOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                        consumeRefundOrder.UserId = 0;
                        consumeRefundOrder.Status = OffLineSyncStatus.Failed;
                        await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);
                        return new Protocol.PayResponse((int)ResponseCode.OffLineUserNotExists, ResponseCode.OffLineUserNotExists.Description());
                    }
                    consumeRefundOrder.UserId = userId;
                    await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder, true);

                    //插入消费积分任务
                    var task = new OffLineConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = shopId,
                        MallID = request.MallId,
                        Channel = 12,
                        TradeSerialNo = tradeData.TransactionId,
                        UserID = userId,
                        IsCompleted = true,
                        TradeNo = tradeData.TransactionId,
                        ShopCode = tradeData.ShopNumber,
                        PayChannel = OffLinePayChannel.YunShanFuMall,
                        RefundConsumeOrderId = consumeRefundOrder.ID,
                    };

                    task.RefundAmount = (double)amount;
                    task.RefundTime = consumeRefundOrder.RefundTime;
                    task.ReturnSerialNo = tradeData.RefundId;
                    task.OutTradeNo = tradeData.TransactionId;
                    task.TradeType = 2;
                    await _offLineConsumeBonusTaskRep.InsertAsync(task);
                }
                return new Protocol.PayResponse();
            }
            catch (Exception ex)
            {
                if (ex is Raven.Rpc.HttpProtocol.Exceptions.InvokeTimeoutException)
                {
                    return new Protocol.PayResponse((int)ResponseCode.TimeOut, ResponseCode.TimeOut.Description());
                }
                _log.Info("云闪付商圈通知异常：" + ex.ToString() + "--通知数据：" + request.NotifyStr);
                return new Protocol.PayResponse();
            }
        }

        /// <summary>
        /// 获取通知参数
        /// </summary>
        /// <param name="dataString"></param>
        /// <param name="tradeType"></param>
        /// <returns></returns>
        private async Task<OffLineTradeNoticeParameters> GetTradeNoticePara(string dataString, int tradeType, long mallId)
        {
            string symmetricKey = await GetYunShaFuSymmetricKey(mallId);
            //通知报文证书
            string publicPum = @"MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA0QRJ81dxUdJNXoJwx81dvExIWP9zGhVVdYWKgOajcQI/5F1Qt67ipEL+pSh30P9roPBv6LWHb42z/htmPUrKXJ4f/WspXkbfBZsERe8XT8NZRnSdR3iZ9RqJKMzgjOetuoeFzTQ5QBalQKfQN9g58FEY0wrGH8DbrRzRImsnOVl0vvdIrqvTji+vD6GzZ8egSz9HZ0e9fQKG4dI1nuH145OfHY/fNe23oWINbXfFpVWiw+WgTTf8XzjVERD3qAT4i3cwB8RdhNlk3ysW0EJrt2/WOJiI2NNK3xzXohqPYdUDRA4aWbRPtIma5EtBcnLFm76mXwkTlk9PJm7CJA3c2QIDAQAB";

            OffLineTradeNoticeParameters tradeData = new OffLineTradeNoticeParameters();
            if (tradeType == 1)
            {
                //转换为对象
                var paymentData = Newtonsoft.Json.JsonConvert.DeserializeObject<SDK.YsfTradeNoticeData>(dataString);
                //解密数据
                paymentData.acqInsCode = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.acqInsCode);
                paymentData.forInsCode = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.forInsCode);
                paymentData.traceNo = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.traceNo);
                paymentData.txnTime = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.txnTime);
                paymentData.txnAmt = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.txnAmt);
                paymentData.settleAmt = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.settleAmt);
                paymentData.merId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.merId);
                paymentData.orderId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.orderId);
                paymentData.termId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.termId);
                paymentData.bizcircleId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.bizcircleId);
                paymentData.bizcircleName = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.bizcircleName);
                paymentData.bizcircleStoreId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.bizcircleStoreId);
                paymentData.bizcircleStoreNm = Encrypt3DesUtil.Decrypt3Des(symmetricKey, paymentData.bizcircleStoreNm);
                //获取待验签字符串
                var signDic = SDK.PayUtil.TypeInfoUtil.GetRequestStringSignSortedDictionary<SDK.YsfTradeNoticeData>(paymentData);
                StringBuilder sb = new StringBuilder();
                foreach (var keyValuePair in signDic)
                {
                    if (!string.IsNullOrEmpty(keyValuePair.Value))
                    {
                        sb.Append(keyValuePair.Key + "=" + keyValuePair.Value + "&");
                    }
                }
                string str = sb.ToString().TrimEnd('&');
                var validateResult = SDK.YsfBusinessCircleSignUtil.ValidateSign(str, paymentData.signature, publicPum, "RSA2");
                if (!validateResult)
                {
                    _log.Info("云闪付验签失败：消费通知验签字符串：{0}", str);
                    return null;
                }
                tradeData = new OffLineTradeNoticeParameters
                {
                    MchId = paymentData.merId,
                    ChannelUserId = paymentData.openId,
                    AppId = paymentData.appId,
                    ChannelMallId = paymentData.bizcircleId,
                    MerchantName = paymentData.bizcircleName,
                    ShopName = "",
                    ShopNumber = paymentData.bizcircleStoreId,
                    TransactionId = paymentData.orderId,
                    OrderNo = paymentData.traceNo,
                    TradeType = 1,
                    PayAmount = paymentData.txnAmt,
                    BuyerPayAmount = paymentData.settleAmt,
                    TermId = paymentData.termId,
                    PayTime = paymentData.txnTime
                };
            }
            else
            {
                //转换为对象
                var refundData = Newtonsoft.Json.JsonConvert.DeserializeObject<SDK.YsfTradeNoticeRefundData>(dataString);
                refundData.acqInsCode = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.acqInsCode);
                refundData.forInsCode = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.forInsCode);
                refundData.traceNo = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.traceNo);
                refundData.txnTime = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.txnTime);
                refundData.txnAmt = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.txnAmt);
                refundData.settleAmt = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.settleAmt);
                refundData.merId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.merId);
                refundData.orderId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.orderId);
                refundData.termId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.termId);
                refundData.bizcircleId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.bizcircleId);
                refundData.bizcircleName = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.bizcircleName);
                refundData.bizcircleStoreId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.bizcircleStoreId);
                refundData.bizcircleStoreNm = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.bizcircleStoreNm);
                refundData.origtxnTime = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.origtxnTime);
                refundData.origacqInsCode = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.origacqInsCode);
                refundData.origforInsCode = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.origforInsCode);
                refundData.origtraceNo = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.origtraceNo);
                refundData.origorderId = Encrypt3DesUtil.Decrypt3Des(symmetricKey, refundData.origorderId);

                var signDic = SDK.PayUtil.TypeInfoUtil.GetRequestStringSignSortedDictionary<SDK.YsfTradeNoticeRefundData>(refundData);
                StringBuilder sb = new StringBuilder();
                foreach (var keyValuePair in signDic)
                {
                    if (!string.IsNullOrEmpty(keyValuePair.Value))
                    {
                        sb.Append(keyValuePair.Key + "=" + keyValuePair.Value + "&");
                    }
                }
                string str = sb.ToString().TrimEnd('&');
                var validateResult = SDK.YsfBusinessCircleSignUtil.ValidateSign(str, refundData.signature, publicPum, "RSA2");
                if (!validateResult)
                {
                    _log.Info("云闪付验签失败：退款通知验签字符串：{0}", str);
                    return null;
                }
                tradeData = new OffLineTradeNoticeParameters
                {
                    MchId = refundData.merId,
                    ChannelUserId = refundData.openId,
                    AppId = refundData.appId,
                    ChannelMallId = refundData.bizcircleId,
                    MerchantName = refundData.bizcircleName,
                    ShopName = "",
                    ShopNumber = refundData.bizcircleStoreId,
                    TransactionId = refundData.origorderId,
                    ReturnOrderNo = refundData.traceNo,
                    OrderNo = refundData.origtraceNo,
                    TradeType = 2,
                    RefundAmount = refundData.txnAmt,
                    RefundId = refundData.orderId,
                    TermId = refundData.termId,
                    RefundTime = refundData.txnTime
                };
            }
            return tradeData;
        }

        #region   数据处理
        /// <summary>
        /// 微信验签
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="pubKey"></param>
        /// <returns></returns>
        public static bool VerifySign(string notify, string pubKey)
        {
            var result = ConvertFromJson<WxPayTradeNotice>(notify);


            if (result.Event_Type == "TRANSACTION.SUCCESS" && result.Resource_Type == "encrypt-resource")
            {

                var resource = result.Resource;

                string nonce = resource.Nonce;

                string associatData = resource.Associated_Data;
            }


            return true;
        }



        /// <summary>
        /// 转换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonData"></param>
        /// <param name="fromCalback"></param>
        /// <returns></returns>
        private static T ConvertFromJson<T>(string jsonData, bool fromCalback = true)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(jsonData);
        }

        /// <summary>
        /// 获取mallId
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        private async Task<long> GetMallIdByMchId(string mchId)
        {
            long mallId = 0;

            //通过支付商户号查询商场mallId
            if (!string.IsNullOrEmpty(mchId))
            {
                var appAccount = await _appAccountRepository.GetAppAccountByNameAsync("微信商圈");
                if (appAccount == null || appAccount.ID <= 0)
                {
                    return mallId;
                }
                var payAccounts = await _payAccountConfigRep.GetWxTradeAccounts(mchId, appAccount.ID);
                var wxTradeAccount = payAccounts.FirstOrDefault();
                if (wxTradeAccount != null && wxTradeAccount.MallId > 0)
                {
                    mallId = wxTradeAccount.MallId;
                }
            }
            return mallId;
        }

        /// <summary>
        /// 获取用户Id
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="paraType">1：用户ID，2：手机号，3：会员卡号,6:微信OpenID，7:微信小程序openId</param>
        /// <param name="paraValue"></param>
        /// <returns></returns>
        private async Task<long> GetUserId(long mallID, int paraType, string paraValue)
        {
            var userReq = new ClientUser.Service.ContractModel.GetUserBatchRequest { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() };
            userReq.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel { MallID = mallID, ParaType = paraType, ParaValue = paraValue, RefID = paraType.ToString() });
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userReq);

            if (userInfo.Code != 1 || userInfo.Data == null || userInfo.Data.UserBatchDic == null)
            {
                return 0;
            }
            long uid = userInfo.Data.UserBatchDic.Values.FirstOrDefault()?.UserID ?? 0;
            return uid;
        }

        /// <summary>
        /// 根据外部门店号获取猫酷门店编号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="thirdId"></param>
        /// <param name="shopcode"></param>
        /// <param name="isinline"></param>
        /// <returns></returns>
        private async Task<long> GetMallcooShopId(long mallId, string thirdId, string shopcode, bool isinline = false)
        {
            //获取shopId
            var shopId = await _shopCodeRepository.GetByThirdPartyCode(mallId, thirdId, shopcode, false);
            return shopId;
        }

        /// <summary>
        /// 获取商户名称
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        private async Task<string> GetShopName(long shopId)
        {
            string shopName = "";
            try
            {
                var result = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoByIDAsync(new Mall.Service.ContractModel.GetShopInfoByIDRequest
                {
                    ShopID = shopId
                });

                if (result.Code == 1 && result.Data != null && !string.IsNullOrEmpty(result.Data.ShopName))
                {
                    shopName = result.Data.ShopName;
                }
            }
            catch { }
            return shopName;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private async Task<string> GetYunShaFuSymmetricKey(long mallId)
        {
            string result = string.Empty;
            try
            {
                var request = new Mc.OPService.ContractModel.YunShanFu.GetAppConfigRequest()
                {
                    MallID = mallId
                };

                var response = await Mc.OPService.Client.APIClient.GetInstance.GetAppConfigAsync(request);

                if (response.Code == Mc.OPService.Code.CodeEnum.Success)
                {
                    result = response.Data?.SymmetricKey;
                }
            }
            catch { }
            return result;
        }
        #endregion
    }
}

