using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.SDK.PaPay.Models;
using Mc.PayCenter.SDK.PaPay.PayUtils;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.PaOffLine)]
    public class PaPayOfflineProvider : IPayProvider
    {
        readonly IMallPaAcccountRepository _acccountRepository;
        readonly IPafOffLineOrderRepository _pafOrderRepository;
        readonly IPaPayOffLineService _service;
        readonly IPafUserRepository _userRepository;
        readonly IThirdPartyShopCodeRepository _shopCodeRepository;
        readonly Log _log;
        public PaPayOfflineProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _acccountRepository = ObjectFactory.GetInstance<IMallPaAcccountRepository>(_services);
            _pafOrderRepository = ObjectFactory.GetInstance<IPafOffLineOrderRepository>(_services);
            _service = ObjectFactory.GetInstance<IPaPayOffLineService>(_services);
            _userRepository = ObjectFactory.GetInstance<IPafUserRepository>(_services);
            _shopCodeRepository = ObjectFactory.GetInstance<IThirdPartyShopCodeRepository>(_services);
            _log = new Log("PaPayOfflineProvider");
        }


        public Task OrderQuery(OrderQueryTask task)
        {
            throw new NotImplementedException();
        }

        public Task<PayParams> PayParams(PaymentOrder order, string openid = "", string returnUrl = "", string appId = "", string flowId = "")
        {
            throw new NotImplementedException();
        }

        public Task RefundQuery(RefundOrder order)
        {
            throw new NotImplementedException();
        }

        public async Task<string> CallBack(string notify, int channel)
        {
            _log.Info("通知信息：{0}", notify);
            var order = JsonConvert.DeserializeObject<PafOffLineOrder>(notify);
            if (order == null)
            {
                _log.Error("交易数据不正确，通知信息：{0}", notify);
                return JsonConvert.SerializeObject(new { respCode = "-1", respMsg = "交易数据不正确" });
            }
            var account = await _acccountRepository.GetByMerId(order.MerchantId);
            if (account == null)
            {
                _log.Error("商场未配置平安付账号，通知信息：{0}", notify);
                return JsonConvert.SerializeObject(new { respCode = "-1", respMsg = "商场未配置平安付账号" });
            }
            //为方便测试，不再验证签名，正式发布时需要验证
            if (!PaPayUtil.ValidateOffLineSign(notify, account.PublicKey))
                return JsonConvert.SerializeObject(new { respCode = "-1", respMsg = "验证签名失败" });
            try
            {
                var origOrder = await _pafOrderRepository.GetAsync(order.ID);
                //如果有找到同一ID的记录，且交易类型相同，则直接返回true
                if (origOrder != null)
                    return JsonConvert.SerializeObject(new { respCode = "00", respMsg = "成功" });
                await _pafOrderRepository.InsertAsync(order);
                if (order.TransType == "01")
                {
                    if (order.BussinessScene == "06")
                    {
                        //todo 礼品卡取用户ID
                        return JsonConvert.SerializeObject(new { respCode = "00", respMsg = "成功" });
                    }
                    var user = await _userRepository.GetByMcOpenid(order.Mid);
                    if (user == null)
                    {
                        _log.Error("未找到用户，通知信息：{0}", notify);
                        return JsonConvert.SerializeObject(new { respCode = "-1", respMsg = "未找到用户" });
                    }
                    var shopId = await _shopCodeRepository.GetByThirdPartyCode(account.ID, "pinganfu", order.StoreId, false);
                    //消费单，增加积分
                    await _service.GetConsumeBonus(order.ToTask(account.ID, user.UserId, shopId));
                }
                //退单不做处理
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return JsonConvert.SerializeObject(new { respCode = "-1", respMsg = ex.Message });
            }
            return JsonConvert.SerializeObject(new { respCode = "00", respMsg = "成功" });
        }

        public Task<bool> DoOrderRefund(RefundOrder order)
        {
            throw new NotImplementedException();
        }

        public Task<RefundCallbackResponse> RefundCallBack(string notify, int channel)
        {
            throw new NotImplementedException();
        }

        public Task<PayCallbackResponse> CallBackCommon(string notify, int channel)
        {
            throw new NotImplementedException();
        }

        public Task<PayNotifyResponse> OrderPayNotify(AppNotifyTaskModel task)
        {
            throw new NotImplementedException();
        }
    }
}
