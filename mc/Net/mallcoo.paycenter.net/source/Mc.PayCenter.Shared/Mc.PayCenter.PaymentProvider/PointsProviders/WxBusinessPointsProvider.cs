using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK.WxBusinessPay;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 微信商圈积分
    /// </summary>
    [DependencyIoc(typeof(IPointsProvider), "WXBUSINESS")]
    public class WxBusinessOfflineOrderProvider : IPointsProvider
    {
        //日志
        private Mc.PayCenter.Util.Log _log = new Log(nameof(WxBusinessOfflineOrderProvider));

        /// <summary>
        /// 积分同步实现
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_account"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SyncPointsResponse> DoSyncPoints<T>(T _account, PointsSyncRequest request)
        {
            SyncPointsResponse result = new SyncPointsResponse();

            ServiceAccount account = _account as ServiceAccount;
            //验证证书合法性
            var x509 = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd);
            if (x509 == null || x509.PrivateKey == null)
            {
                result.code = "cert_NotRight";
                result.message = "服务商证书不合法";
                return result;
            }

            //调用微信接口获取支付平台证书列表
            var response = await WxBusinessPayUtil.SyncWxPoints(x509, request, account);
            return response;
        }
    }
}
