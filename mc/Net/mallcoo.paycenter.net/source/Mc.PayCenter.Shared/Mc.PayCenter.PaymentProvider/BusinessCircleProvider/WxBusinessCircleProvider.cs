using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.ProviderEntity.BusinessCircle;
using Mc.PayCenter.SDK.WxBusinessCircle;
using Mc.PayCenter.SDK.WxBusinessPay;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.BusinessCircleProvider
{

    /// <summary>
    /// 微信商圈provider
    /// </summary>
    [DependencyIoc(typeof(IBusinessCircleProvider), "WXBUSINESSCIRCLE")]
    public class WxBusinessCircleProvider : IBusinessCircleProvider
    {
        /// <summary>
        /// 同步停车状态
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_account"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SyncParkingStateResponse> DoSyncParkingState<T>(T _account, SyncParkingStateRequest request)
        {
            WxMallOfflinePayAccount account = _account as WxMallOfflinePayAccount;
            //调用微信接口获取支付平台证书列表
            var response = await WxBusinessCircleUtil.DoSyncParkingState(request,account);
            return response;
        }
    }
}
