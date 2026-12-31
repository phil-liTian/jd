using System;
using System.Threading.Tasks;
using Mc.Consume.Service.ContractModel;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using System.Linq;
using Mc.PayCenter.Enum.OffLine;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IPaPayOffLineService))]
    public class PaPayOffLineService : IPaPayOffLineService
    {
        readonly Log _log;
        readonly IConsumeBonusTaskRepository _repository;
        readonly IThirdPartyShopCodeRepository _shopCodeRepository;
        readonly IAliOffLineRepository _aliOffLineRep;
        readonly IWxOffLineRepository _wxOffLineRep;

        public PaPayOffLineService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _repository = ObjectFactory.GetInstance<IConsumeBonusTaskRepository>(_services);
            _shopCodeRepository = ObjectFactory.GetInstance<IThirdPartyShopCodeRepository>(_services);
            _log = new Log(nameof(PaPayOffLineService));
            _aliOffLineRep= ObjectFactory.GetInstance<IAliOffLineRepository>(_services);
            _wxOffLineRep= ObjectFactory.GetInstance<IWxOffLineRepository>(_services);
        }

        public async Task<bool> GetConsumeBonus(ConsumeBonusTask task)
        {
            if (task.RetryCount > 10)
            {
                task.State = NotifyState.OutOfRetryCount;
                await _repository.InsertOrUpdateAsync(task);
                return true;
            }
            //重复数据
            if (task.State== NotifyState.RepeatData)
            {
                return true;
            }
            if (task.ShopId == 0)
            {
                var channel = "";
                switch (task.Channel)
                {
                    case 1: channel = "pinganfu"; break;
                    case 5: channel = "koubei"; break;
                    case 8: channel = "alipay"; break;//支付宝直联商户
                    case 80: channel = "alipay_sm"; break; //支付宝间联商户
                }
                if (!string.IsNullOrEmpty(channel))
                {
                    var shopId = await _shopCodeRepository.GetByThirdPartyCode(task.MallID, channel, task.ShopCode, false);
                    task.ShopId = shopId;
                }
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

                        ClientUser.Enum.ReturnChannelType reTurnChannelType= ClientUser.Enum.ReturnChannelType.AliPay;
                        //判断支付渠道
                        switch (task.Channel)
                        {
                            case 8: //支付宝直联商户
                            case 80:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.TMallCloudMall;

                                //所有线下订单
                                var tmallOrderList = await _aliOffLineRep.GetAliOffLineOrderList(task.TradeNo);
                                var tmallOrder = tmallOrderList.Where(it => it.TradeState == TradeState.Normal).FirstOrDefault();
                                if (tmallOrder != null)
                                {
                                    tradeAmount = tmallOrder.TotalAmount;
                                    tradeTime = tmallOrder.GmtPayment;
                                }
                                break;  //支付宝间联商户
                            case 9:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.WeiXinMall;
                                //查询线下订单
                                var wxOrder = await _wxOffLineRep.GetOrderByTradeNo(task.TradeNo);
                                if (wxOrder != null && wxOrder.TradeType==1)
                                {
                                    tradeAmount =(double)wxOrder.Amount;
                                    tradeTime = wxOrder.TimeEnd;
                                }
                                break;  //微信商圈
                            default:
                                reTurnChannelType = ClientUser.Enum.ReturnChannelType.AliPay;
                                //所有线下订单
                                var aliOrderList = await _aliOffLineRep.GetAliOffLineOrderList(task.TradeNo);
                                var aliOrder = aliOrderList.Where(it => it.TradeState == TradeState.Normal).FirstOrDefault();
                                if (aliOrder != null)
                                {
                                    tradeAmount = aliOrder.TotalAmount;
                                    tradeTime = aliOrder.GmtPayment;
                                }
                                break;  //支付宝间联商户
                        }
                        //退货退积分
                        var refundRequest = new ClientUser.Service.ContractModel.ReturnConsumeForOpenRequest
                        {                            
                            ReturnSerialNo=task.ReturnSerialNo,
                            UID=task.UserID,
                            Channel= reTurnChannelType,
                            ReturnAmount=task.RefundAmount,
                            ReturnDateTime=task.RefundTime,
                           SerialNumberWeak=new ClientUser.Service.ContractModel.SerialNumberWeak
                           {
                               MallID = task.MallID,
                               ShopCode = task.ShopCode,
                               ShopID = task.ShopId,
                               TradeSerialNo = task.TradeNo,
                               Amount= tradeAmount,
                               TradeTime= tradeTime
                           }
                        };
                        var refundResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(refundRequest);
                        result = refundResponse.Code == 1;
                        if (!result)
                            task.ErrMsg += refundResponse.Message + "\r\n";
                    }
                    else
                    {
                        //先注释掉，只需要保存好任务即可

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
                            ConsumePayList=new System.Collections.Generic.List<ConsumePay>(),
                        };
                        //支付方式
                        var payType = ClientUser.Enum.PayType.Other;
                        switch (taskChannel)
                        {
                            case 1: payType = ClientUser.Enum.PayType.PaPay; break;
                                //口碑，支付宝直联，支付宝间联都是支付宝支付
                            case 5: 
                            case 8: 
                            case 80: payType=ClientUser.Enum.PayType.AliPay; break;
                            case 9: payType = ClientUser.Enum.PayType.WeiXin;break;
                        }

                        request.ConsumePayList.Add(new ConsumePay {

                            PayNo=task.TradeNo,
                            PayType= payType,
                            Amount=task.Amount
                        });

                        //整单传TradeSerialNo值,非整单不传
                        if (request.IsComplate)
                        {
                            request.TradeSerialNo = task.TradeNo;
                        }
                        var response = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);
                        //1表示正常，2101表示重复积分（这两种情况都认为任务成功完成）
                        result = response.Code == 1 || response.Code == 2101;
                        if (!result)
                            task.ErrMsg += response.Message + "\r\n";
                    }             
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    task.ErrMsg += ex.Message + "\r\n";
                }
            }
            else
                task.ErrMsg += "未找到ShopId\r\n";
            var state = result ? NotifyState.Success : NotifyState.Watting;
            task.IncreCount(state);
            if (string.IsNullOrEmpty(task.ID))
            {
                await _repository.InsertAsync(task);
            }
            else
            {
                // 写入数据库
                await _repository.InsertOrUpdateAsync(task);

                if (result)
                {
                    //因为口碑和支付宝都会插入消费积分task，一个消费成功，另一个改为重复数据
                    await _repository.GetOtherJobByTradeNo(task.TradeNo, task.ID);
                }
            }
            return result;
        }
    }
}
