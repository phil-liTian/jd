using Mc.Consume.Service.ContractModel;
using Mc.PayCenter.Data.ClientWraper;
using Mc.PayCenter.Data.DorisRepositorys;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Fund;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.OfflineConsume;
using Mc.PayCenter.Util;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using static Dapper.SqlMapper;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 线下消费服务
    /// </summary>
    [DependencyIoc(typeof(IOffLineConsumeService))]
    public class OffLineConsumeService : IOffLineConsumeService
    {
        readonly IOffLineConsumeOrderRepository _offLineConsumeOrderRep;
        readonly IOffLineConsumeOrderDorisRepository _offLineConsumeOrdeDorisrRep;
        readonly IOffLineConsumeBonusTaskRepository _offLineConsumeBonusTaskRep;
        readonly IOffLineConsumeRefundOrderRepository _offLineConsumeRefundOrderRep;

        readonly IConsumeBonusTaskRepository _consumeBonusTaskRepository;

        readonly IOffLineConsumeMQTaskRepository _offLineConsumeMQTaskRep;
        readonly Util.Log _log;
        readonly IUserCenterConfigClientWrap userCenterConfigClient;
        readonly IConfiguration _configuration;
        readonly ICacheService _cacheService;
        readonly IExportTaskRepository _exportTaskRep;

        public OffLineConsumeService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _offLineConsumeOrderRep = ObjectFactory.GetInstance<IOffLineConsumeOrderRepository>(_services);
            _offLineConsumeBonusTaskRep = ObjectFactory.GetInstance<IOffLineConsumeBonusTaskRepository>(_services);
            _offLineConsumeRefundOrderRep = ObjectFactory.GetInstance<IOffLineConsumeRefundOrderRepository>(_services);

            _consumeBonusTaskRepository = ObjectFactory.GetInstance<IConsumeBonusTaskRepository>(_services);
            _offLineConsumeMQTaskRep = ObjectFactory.GetInstance<IOffLineConsumeMQTaskRepository>(_services);
            _log = new Util.Log("OffLineConsumeService");
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _exportTaskRep = ObjectFactory.GetInstance<IExportTaskRepository>(_services);
            userCenterConfigClient = ObjectFactory.GetInstance<IUserCenterConfigClientWrap>(_services);
            _configuration = ObjectFactory.GetInstance<IConfiguration>(_services);
            _offLineConsumeOrdeDorisrRep = ObjectFactory.GetInstance<IOffLineConsumeOrderDorisRepository>(_services);
        }

        /// <summary>
        /// 线下消费积分
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<bool> GetOffLineConsumeBonus(OffLineConsumeBonusTask task)
        {
            if (task.RetryCount > 8)
            {
                task.State = NotifyState.OutOfRetryCount;
                task.ErrMsg += "超出重试次数";
                await _offLineConsumeBonusTaskRep.InsertOrUpdateAsync(task);
                return true;
            }
            //重复数据
            if (task.State == NotifyState.RepeatData)
            {
                return true;
            }
            //获取消费订单
            var consumeOrder = await _offLineConsumeOrderRep.GetOrderByTradeNoAndChannel(task.TradeNo, task.PayChannel, task.ConsumeOrderId);
            if (consumeOrder == null)
            {
                //退货退积分
                if (task.TradeType == 2 && (task.PayChannel != OffLinePayChannel.YunShanFuMall || task.PayChannel != OffLinePayChannel.MeiTuanMall))
                {
                    var refundTask = new Mc.PayCenter.Entity.TaskModel.ConsumeBonusTask
                    {
                        DeviceID = "",
                        ShopId = task.ShopId,
                        MallID = task.MallID,
                        RetryCount = 0,
                        Channel = task.Channel,
                        State = NotifyState.Watting,
                        TradeSerialNo = task.TradeNo,
                        UserID = task.UserID,
                        IsCompleted = true,
                        TradeNo = task.TradeNo,
                        NextExtTime = DateTime.Now,
                        Interval = 15,
                        ShopCode = task.ShopCode,
                        RefundAmount = task.RefundAmount,
                        RefundTime = task.RefundTime,
                        ReturnSerialNo = task.ReturnSerialNo,
                        OutTradeNo = task.OutTradeNo,
                        TradeType = task.TradeType
                    };

                    await _consumeBonusTaskRepository.InsertAsync(refundTask);
                    return true;
                }
                else
                {
                    task.ErrMsg = "消费订单不存在";
                    task.IncreCount(NotifyState.Watting);
                    await _offLineConsumeBonusTaskRep.InsertOrUpdateAsync(task);
                    return false;
                }
            }
            //如果是消费，并且消费成功，直接返回
            if (task.TradeType == 1 && consumeOrder.Status == OffLineSyncStatus.Success)
            {
                return true;
            }
            var result = false;
            if (task.ShopId > 0)
            {
                try
                {
                    //退货退积分
                    if (task.TradeType == 2)
                    {
                        DateTime tradeTime = new DateTime();
                        double tradeAmount = 0;
                        ClientUser.Enum.ReturnChannelType reTurnChannelType = ClientUser.Enum.ReturnChannelType.AliPay;
                        //判断支付渠道
                        switch (task.Channel)
                        {
                            case 8: //支付宝直联商户
                            case 80:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.TMallCloudMall;
                                break;  //支付宝间联商户
                            case 9:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.WeiXinMall;
                                break;  //微信商圈
                            case 12:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.Yunshanfu;
                                break;  //云闪付商圈
                            case 16:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.MeiTuanByMT;
                                break;  //美团
                            case 17:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.MeiTuanByDP;
                                break;  //美团点评
                            default:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.AliPay;
                                break;  //支付宝间联商户
                        }
                        if (consumeOrder != null)
                        {
                            tradeAmount = Convert.ToDouble(Math.Round(consumeOrder.Amount * 0.01, 2));
                            tradeTime = consumeOrder.TradeTime;
                        }
                        //退货退积分
                        var refundRequest = new ClientUser.Service.ContractModel.ReturnConsumeForOpenRequest
                        {
                            ReturnSerialNo = task.ReturnSerialNo,
                            UID = task.UserID,
                            Channel = reTurnChannelType,
                            ReturnAmount = task.RefundAmount,
                            ReturnDateTime = task.RefundTime,
                            SerialNumberWeak = new ClientUser.Service.ContractModel.SerialNumberWeak
                            {
                                MallID = task.MallID,
                                ShopCode = task.ShopCode,
                                ShopID = task.ShopId,
                                TradeSerialNo = task.TradeNo,
                                Amount = tradeAmount,
                                TradeTime = tradeTime
                            }
                        };
                        if (task.PayChannel == OffLinePayChannel.MeiTuanMall)
                        {
                            refundRequest.SerialNumberWeak.TradeSerialNo = consumeOrder.ConsumeItemId;
                        }
                        var refundResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(refundRequest);
                        result = refundResponse.Code == 1;
                        //获取消费退单
                        var consumeRefundOrder = await _offLineConsumeRefundOrderRep.GetOrderByRefundTradeNoAndChannel(task.ReturnSerialNo, task.PayChannel, task.RefundConsumeOrderId);
                        if (consumeRefundOrder != null)
                        {
                            consumeRefundOrder.UpdateTime = DateTime.Now;
                            consumeRefundOrder.Status = result ? OffLineSyncStatus.Success : OffLineSyncStatus.Failed;
                            consumeRefundOrder.FailReason = result ? "" : "消费积分系统返回：" + refundResponse.Message;
                            await _offLineConsumeRefundOrderRep.InsertOrUpdateRefundOrder(consumeRefundOrder);


                            //添加消费积分消息队列任务
                            if (result)
                            {
                                try
                                {
                                    Entity.OffLineConsumeMQTask offLineConsumeMQTask = new Entity.OffLineConsumeMQTask()
                                    {
                                        PayChannel = (int)consumeRefundOrder.PayChannel,
                                        PlatformType = (int)consumeRefundOrder.PlatformType,
                                        UserId = consumeRefundOrder.UserId,
                                        MallId = consumeRefundOrder.MallId,
                                        ChannelMallId = consumeRefundOrder?.ChannelMallId,
                                        ChannelUserId = consumeRefundOrder.ChannelUserId,
                                        ChannelShopId = consumeRefundOrder?.ChannelShopId,
                                        ShopId = consumeRefundOrder.ShopId,
                                        TradeNo = consumeRefundOrder.TradeNo,
                                        TradeType = task.TradeType,
                                        RefundAmount = consumeRefundOrder.RefundAmount,
                                        RefundTradeNo = consumeRefundOrder?.RefundTradeNo,
                                        RefundTime = consumeRefundOrder?.RefundTime.ToString("yyyy-MM-dd HH:mm:ss")
                                    };
                                    await _offLineConsumeMQTaskRep.InsertAsync(offLineConsumeMQTask);
                                }
                                catch { }
                            }
                        }

                        if (!result)
                            task.ErrMsg += refundResponse.Message + "\r\n";
                    }
                    else
                    {
                        //消费
                        var taskChannel = task.Channel;
                        //支付宝直联商户间联商户统一为支付宝天猫云mall渠道
                        if (task.Channel == 80)
                        {
                            taskChannel = 8;
                        }

                        if (task.UserID <= 0 && task.PayChannel == OffLinePayChannel.WeiXinMall)
                        {
                            //优先通过会员卡code获取用户Id
                            if (!string.IsNullOrEmpty(task.ChannelAssistUserId))
                            {
                                //获取用户信息
                                task.UserID = await GetUserId(task.MallID, 9, task.ChannelAssistUserId);
                            }

                            if (task.UserID <= 0 && !string.IsNullOrEmpty(task.ChannelUserId))
                            {
                                //获取用户信息
                                task.UserID = await GetUserId(task.MallID, 7, task.ChannelUserId);
                            }
                            //给userId赋值
                            if (task.UserID > 0 && consumeOrder.UserId <= 0)
                            {
                                consumeOrder.UserId = task.UserID;
                            }
                        }

                        if (task.UserID > 0)
                        {
                            var request = new ConsumeRequestV2
                            {
                                MallID = task.MallID,
                                PayAmount = task.Amount,
                                Channel = taskChannel,
                                DeviceID = task.DeviceID,
                                ShopID = task.ShopId,
                                TradeTime = task.TradeTime,
                                //TradeNO = task.TradeNo,
                                TradeSerialNo = task.TradeNo,
                                UserID = task.UserID,
                                IsComplate = task.IsCompleted,
                                ShopCode = task.ShopCode,
                                ConsumePayList = new System.Collections.Generic.List<ConsumePay>(),
                            };
                            //积分倍数
                            if (double.TryParse(task.Multiplier, out var pointMultiplier))
                            {
                                request.Multiplier = pointMultiplier;
                            }
                            ConsumePay consumePay = new ConsumePay()
                            {
                                PayNo = task.TradeNo,
                                Amount = task.Amount
                            };

                            //支付方式
                            switch (taskChannel)
                            {
                                case 1: consumePay.PayType = ClientUser.Enum.PayType.PaPay; break;
                                //口碑，支付宝直联，支付宝间联都是支付宝支付
                                case 5:
                                case 8:
                                case 80: consumePay.PayType = ClientUser.Enum.PayType.AliPay; break;
                                case 9: consumePay.PayType = ClientUser.Enum.PayType.WeiXin; break;
                                case 12: consumePay.PayType = ClientUser.Enum.PayType.Yunshanfu; break;
                                case 16: 
                                case 17: consumePay.PayType = ClientUser.Enum.PayType.MeiTuan; break;
                            }
                            request.ConsumePayList.Add(consumePay);

                            //整单传TradeSerialNo值,非整单不传
                            if (request.IsComplate)
                            {
                                request.TradeSerialNo = task.TradeNo;
                            }
                            if (task.PayChannel == OffLinePayChannel.MeiTuanMall) 
                            {
                                request.TradeNO = task.TradeNo;
                                request.TradeSerialNo = task.TradeSerialNo;
                                request.ConsumePayList.ForEach(e => e.PayNo = task.TradeSerialNo);
                                //美团会员卡控制器是否启用
                                var meiTuanConfig = await userCenterConfigClient.GetMeiTuanConfigByMallId(task.MallID);
                                if (!meiTuanConfig.Data) 
                                {
                                    throw new Exception(task.MallID+ "获取美团会员卡配置失败:" + meiTuanConfig.Message);
                                }
                            }
                            var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);
                            //1表示正常，2101表示重复积分（这两种情况都认为任务成功完成）
                            result = response.Code == 1 || response.Code == 2101;

                            //更新消费单数据
                            if (result)
                            {
                                consumeOrder.Status = OffLineSyncStatus.Success;
                                consumeOrder.FailReason = "";
                                consumeOrder.UpdateTime = DateTime.Now;
                            }
                            else
                            {
                                task.ErrMsg += response.Message + "\r\n";
                                consumeOrder.Status = OffLineSyncStatus.Failed;
                                consumeOrder.FailReason = response.Message;
                                consumeOrder.UpdateTime = DateTime.Now;
                            }
                            await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder);

                            //添加消费积分消息队列任务
                            if (result)
                            {
                                try
                                {
                                    Entity.OffLineConsumeMQTask offLineConsumeMQTask = new Entity.OffLineConsumeMQTask()
                                    {
                                        PayChannel = (int)consumeOrder.PayChannel,
                                        PlatformType = (int)consumeOrder.PlatformType,
                                        UserId = consumeOrder.UserId,
                                        MallId = consumeOrder.MallId,
                                        ChannelMallId = consumeOrder?.ChannelMallId,
                                        ChannelUserId = consumeOrder.ChannelUserId,
                                        ChannelShopId = consumeOrder?.ChannelShopId,
                                        ShopId = consumeOrder.ShopId,
                                        TradeNo = consumeOrder.TradeNo,
                                        TradeType = task.TradeType,
                                        Amount = consumeOrder.Amount,
                                        TradeTime = consumeOrder.TradeTime.ToString("yyyy-MM-dd HH:mm:ss")
                                    };
                                    await _offLineConsumeMQTaskRep.InsertAsync(offLineConsumeMQTask);
                                }
                                catch { }
                            }
                        }
                        else
                        {
                            consumeOrder.FailReason = "未通过用户Id(平台)找到商场对应用户";
                            consumeOrder.UserId = 0;
                            consumeOrder.Status = OffLineSyncStatus.Failed;
                            await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    task.ErrMsg += ex.Message + "\r\n";
                }
                var state = result ? NotifyState.Success : NotifyState.Watting;
                task.IncreCount(state);
                // 写入数据库
                await _offLineConsumeBonusTaskRep.InsertOrUpdateAsync(task);
                return result;
            }
            else
            {
                task.ErrMsg += "未找到ShopId\r\n";
                // 写入数据库
                await _offLineConsumeBonusTaskRep.InsertOrUpdateAsync(task);
                return true;
            }
        }

        private async Task<bool> ExecConsumeBonus(OffLineConsumeBonusTask task, OffLineConsumeOrder consumeOrder)
        {

            bool result = false;

            try
            {
                //消费
                var taskChannel = task.Channel;
                //支付宝直联商户间联商户统一为支付宝天猫云mall渠道
                if (task.Channel == 80)
                {
                    taskChannel = 8;
                }
                var request = new ConsumeRequestV2
                {
                    MallID = task.MallID,
                    PayAmount = task.Amount,
                    Channel = taskChannel,
                    DeviceID = task.DeviceID,
                    ShopID = task.ShopId,
                    TradeTime = task.TradeTime,
                    //TradeNO = task.TradeNo,
                    TradeSerialNo = task.TradeNo,
                    UserID = task.UserID,
                    IsComplate = task.IsCompleted,
                    ShopCode = task.ShopCode,
                    ConsumePayList = new System.Collections.Generic.List<ConsumePay>(),
                };
                //积分倍数
                if (double.TryParse(task.Multiplier, out var pointMultiplier))
                {
                    request.Multiplier = pointMultiplier;
                }
                //支付方式
                var payType = ClientUser.Enum.PayType.Other;
                switch (taskChannel)
                {
                    case 1: payType = ClientUser.Enum.PayType.PaPay; break;
                    //口碑，支付宝直联，支付宝间联都是支付宝支付
                    case 5:
                    case 8:
                    case 80: payType = ClientUser.Enum.PayType.AliPay; break;
                    case 9: payType = ClientUser.Enum.PayType.WeiXin; break;
                }

                request.ConsumePayList.Add(new ConsumePay
                {
                    PayNo = task.TradeNo,
                    PayType = payType,
                    Amount = task.Amount
                });

                //整单传TradeSerialNo值,非整单不传
                if (request.IsComplate)
                {
                    request.TradeSerialNo = task.TradeNo;
                }
                var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);
                //1表示正常，2101表示重复积分（这两种情况都认为任务成功完成）
                result = response.Code == 1 || response.Code == 2101;
                //更新消费单数据
                if (result)
                {
                    consumeOrder.Status = OffLineSyncStatus.Success;
                    consumeOrder.UpdateTime = DateTime.Now;
                }
                else
                {
                    task.ErrMsg += response.Message + "\r\n";
                    consumeOrder.Status = OffLineSyncStatus.Failed;
                    consumeOrder.FailReason = response.Message;
                    consumeOrder.UpdateTime = DateTime.Now;
                }
                await _offLineConsumeOrderRep.InsertOrUpdateConsumeOrder(consumeOrder);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                task.ErrMsg += ex.Message + "\r\n";
            }

            return result;
        }


        /// <summary>
        /// 根据交易单号获取线下消费退单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public async Task<RefundOrderListGetResponse> GetRefundOrderList(RefundOrderListGetRequest request)
        {
            RefundOrderListGetResponse response = new RefundOrderListGetResponse()
            {
                RefundOrderList = new List<OfflineConsumeRefundOrderEntity>(),
                TotalCount = 0

            };
            //获取消费退单列表
            var refundOrderList = await _offLineConsumeRefundOrderRep.GetListByTradeNo(request.TradeNo, request.MallId);
            if (refundOrderList != null && refundOrderList.Count > 0)
            {
                List<OfflineConsumeRefundOrderEntity> orderEntityList = new List<OfflineConsumeRefundOrderEntity>();
                foreach (var order in refundOrderList)
                {
                    OfflineConsumeRefundOrderEntity model = new OfflineConsumeRefundOrderEntity();

                    model.ChannelUserId = order.ChannelUserId;
                    model.UserId = order.UserId;
                    model.TradeNo = order.TradeNo;
                    model.OrderCentAmount = order.OrderAmount;
                    model.OrderAmount = (order.OrderAmount * 0.01).ToString("0.00");
                    model.RefundTradeNo = order.RefundTradeNo;
                    model.RefundAmount = (order.RefundAmount * 0.01).ToString("0.00");
                    model.RefundCentAmount = order.RefundAmount;
                    model.Status = (int)order.Status;
                    model.StatusDesc = order.Status.Description();
                    model.RefundTime = order.RefundTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.CreateTime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.FailReason = !string.IsNullOrEmpty(order.FailReason) ? order.FailReason : "--";
                    model.MallId = order.MallId;
                    model.PayChannel = (int)order.PayChannel;
                    model.Id = order.ID;
                    model.ShopId = order.ShopId;
                    orderEntityList.Add(model);
                }

                response.RefundOrderList = orderEntityList;
                response.TotalCount = refundOrderList.Count;
            }
            return response;
        }

        /// <summary>
        /// 获取线下消费订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OrderListGetResponse> GetOrderList(OrderListGetRequest request)
        {
            OrderListGetResponse response = new OrderListGetResponse()
            {

                OrderList = new List<OfflineConsumeOrderEntity>(),
                TotalCount = 0
            };

            //查询消费订单列表
            var tupleResult = await QueryConsumeOrderList(request);
            var consumeOrderList = tupleResult.Item1;
            if (consumeOrderList != null && consumeOrderList.Count > 0)
            {

                var tradeNoList = consumeOrderList.Select(x => x.TradeNo).ToList();


                var refundOrderList = await _offLineConsumeRefundOrderRep.GetListByTradeNoList(tradeNoList, request.MallId);


                List<OfflineConsumeOrderEntity> orderEntityList = new List<OfflineConsumeOrderEntity>();
                foreach (var order in consumeOrderList)
                {
                    OfflineConsumeOrderEntity model = new OfflineConsumeOrderEntity();

                    model.Id = order.ID;
                    model.ChannelUserId = order.ChannelUserId;
                    model.UserId = order.UserId;
                    model.ShopName = order.ShopName;
                    model.ChannelShopId = order.ChannelShopId;
                    model.ShopId = order.ShopId;
                    model.TradeNo = order.TradeNo;
                    model.Amount = (order.Amount * 0.01).ToString("0.00");
                    model.CentAmount = order.Amount;
                    model.Status = (int)order.Status;
                    model.StatusDesc = order.Status.Description();
                    model.TradeTime = order.TradeTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.CreateTime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");

                    if (order.CommitType == OffLineCommitType.manual)
                    {
                        model.CommitTypeDesc = "是";
                    }
                    else if (order.CommitType == OffLineCommitType.Auto)
                    {
                        model.CommitTypeDesc = "否";
                    }
                    else
                    {
                        model.CommitTypeDesc = "--";
                    }
                    model.CommitType = (int)order.CommitType;
                    model.FailReason = order.Status == OffLineSyncStatus.Failed && !string.IsNullOrEmpty(order.FailReason) ? order.FailReason : "--";

                    model.ChannelMallId = order.ChannelMallId;
                    model.MallId = order.MallId;
                    model.ProductDesc = order.ProductType.Description();
                    model.ProductType = (int)order.ProductType;
                    model.PayChannel = (int)order.PayChannel;
                    model.PlatformDesc = order.PlatformType.Description();
                    model.PlatformType = (int)order.PlatformType;
                    var refundOrders = refundOrderList.Where(p => p.TradeNo == order.TradeNo).ToList();
                    if (refundOrders != null && refundOrders.Count > 0)
                    {
                        model.RefundTotalCentAmount = refundOrders.Where(o =>o.Status == OffLineSyncStatus.Success).Sum(o => o.RefundAmount);
                        model.RefundCount = refundOrders.Count;
                        model.RefundTotalAmount = (model.RefundTotalCentAmount * 0.01).ToString("0.00");
                    }
                    model.ConsumeItemId = order.PayChannel == OffLinePayChannel.MeiTuanMall ? order.ConsumeItemId : "--";
                    orderEntityList.Add(model);
                }

                response.OrderList = orderEntityList;
            }
            response.TotalCount = tupleResult.Item2;
            return response;
        }

        /// <summary>
        /// 查询消费订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="paraType"></param>
        /// <param name="paraValue"></param>
        /// <returns></returns>
        private async Task<Tuple<List<OffLineConsumeOrder>, long>> QueryConsumeOrderList(OrderListGetRequest request)
        {
            //获取查询数据源配置
            string datasourceConfig = _configuration.GetValue<string>("PAY_CENTER_DORIS_SWITCH_STATE");
            if (!string.IsNullOrEmpty(datasourceConfig) && datasourceConfig == "doris")
            {
                return await _offLineConsumeOrdeDorisrRep.QueryConsumeOrderList(request.MallId, request.ChannelMallId, request.UserId, request.ChannelUserId, request.ShopId, request.ChannelShopId, request.ShopName,
                   request.TradeNo, request.Status, request.PlatformType, request.ProductType, request.TradeStartTime, request.TradeEndTime,
                   request.CreateStartTime, request.CreateEndTime, request.CommitType, request.PageSize, request.PageIndex);
            }

            return await _offLineConsumeOrderRep.QueryConsumeOrderList(request.MallId, request.ChannelMallId, request.UserId, request.ChannelUserId, request.ShopId, request.ChannelShopId, request.ShopName,
                   request.TradeNo, request.Status, request.PlatformType, request.ProductType, request.TradeStartTime, request.TradeEndTime,
                   request.CreateStartTime, request.CreateEndTime, request.CommitType, request.PageSize, request.PageIndex);
        }

        /// <summary>
        /// 获取用户Id
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="paraType"></param>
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
        /// 验证是否开启自动积分
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public async Task<CheckOpenAutoBonusPointResponse> CheckAutoBonusPoint(CheckOpenAutoBonusPointRequest request)
        {
            CheckOpenAutoBonusPointResponse response = new CheckOpenAutoBonusPointResponse()
            {
                Status = 0
            };
            try
            {
                DateTime tradeTimeStart = DateTime.Now.AddDays(-30);
                DateTime tradeTimeEnd = DateTime.Now;
                //校验一下
                var checkResult = await _offLineConsumeOrderRep.CheckOpenAutoBonusPoint(request.ShopId, request.PlatformType, request.ProductType, tradeTimeStart,tradeTimeEnd);

                if (checkResult)
                {
                    response.Status = 1;
                }
            }
            catch
            { }
            return response;
        }

        /// <summary>
        /// 获取线下消费订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> ExportOrderList(OrderListGetRequest request)
        {
            string distributedLockKey = "DK-OfflineConsume-" + request.MallId + "-" + request.ApplyUserId + "-" + ExportTaskType.OfflineConsumeList;
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 15);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                if (!lockResult.GetLockResult())
                {
                    throw new Entity.Exceptions.McPayException(ResponseCode.OfflineTradeIsExport);
                }

                ExportTask exportTask = new ExportTask();
                exportTask.ExportTaskType = ExportTaskType.OfflineConsumeList;
                exportTask.FilterExp = JsonConvert.SerializeObject(request);
                exportTask.MallID = request.MallId;
                exportTask.Status = ExportTaskStatus.Queue;
                exportTask.UID = request.ApplyUserId;
                var result = await _exportTaskRep.InsertAsync(exportTask);
                return result;
            }
        }
    }
}
