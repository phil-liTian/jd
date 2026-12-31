using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.PayAccount;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;
using System.Web;

namespace Mc.PayCenter.ServerHost.Controllers
{

    [Route("[controller]/[action]")]
    public class PayAccountController : ApiControllerBase
    {
        readonly IPaymentOrderService _orderService;
        readonly IShopPayAccountService _shopPayAccountService;
        readonly IPlatformAccountService _platformAccountService;

        public PayAccountController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _orderService = ObjectFactory.GetInstance<IPaymentOrderService>(_services);
            _shopPayAccountService = ObjectFactory.GetInstance<IShopPayAccountService>(_services);
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
        }

        [HttpPost]
        public async Task<PayResponse<PayAccountResponse>> GetPayAccount(PayAccountRequest request)
        {
            var account = await _orderService.GetMpAccount(request.OrderNo, request.Channel);
            return new PayResponse<PayAccountResponse>(account);
        }


        /// <summary>
        /// 通过商场ID和应用类型获取账号信息,只提供微信公众号的服务商模式使用
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PayAccountWxMpResponse>> GetPayAccountWxMp(PayAccountWxMpRequest request)
        {
            var account = await _orderService.GetPayAccountWxMp(request);
            return new PayResponse<PayAccountWxMpResponse>(account);
        }

        /// <summary>
        /// 获取支付宝的openid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<string>> GetAliOpenId(AliUidRequest request)
        {
            var account = await _orderService.GetAliPayAccount(request.OrderNo);
            var response = await AliPayUtil.GetAliUid(request.Code, account);
            if (string.IsNullOrEmpty(response.UserId))
            {
                return PayResponse<string>.Error(-1, "获取支付宝用户ID失败");
            }
            return new PayResponse<string>(response.UserId);
        }

        /// <summary>
        /// 配置基本的支付宝账号
        /// </summary>
        /// <returns></returns>
        private Entity.Pay.AliPayAccount GetDefaultAliAccount()
        {
            //此方法比较恶心，后续放到数据库中
            var environment = ConfigurationManager.AppSettings["EnvironmentType"];
            Entity.Pay.AliPayAccount alipayAccount = null;
            if (environment == "0" || environment == "10")
            {
                alipayAccount = new Entity.Pay.AliPayAccount()
                {
                    AppId = "2021002127680935",
                    IsRsa2 = true,
                    PrivateKey = "MIIEpAIBAAKCAQEAlIRSLiXleBVCi/Xzwpg8bDPh4cP9QlEm6xpB87WKCdS4OSVEJ0EhYYBms8sW5Z+WC846+oO51Fyrb5TPjlaBZ1+qKmbNTa2U2E7AJE4kyziodSDllmuRf0nMdLKOCBbPRuQyvp+TpUdVjGvDvdOUF0o4dyLiRxpjwRC4t+UP/v2f8MvSrpbs8fsJ/HbIcbPLR7Fh9WP61PNTlXfe1CKsXJ69p9vo188DkpjNV5pdINmGD4gEcHVMOGcWMrKdmG06dU6VYO1bznapt0AhHu5TZcg17NvY2pJ/ejMqPsr/o8mDSA43l1ZrM1asuEYa8/7XI9aHHM2emj7w/Xza7PPZ4wIDAQABAoIBAQCP/Az0YpcqqWnf6S5O/Wqu+EnIqEszbRvPGKDSFrFiQJHuDRwa9oDXVzW6n21uZx6ACYuSbfzOTp2CSwJCm8lPICcIfqwR3/SLFSYgzIXNY/uluqP7BgSEJFcM2ELswrhnoTs1Jd5tgVAGGEAoHCTZw4IktnQrvQDzHzQGTRQJ//BfkPSTTp65+cQtjrpxpL5oXzsST2XztsMXR0y4PjSSDIFDZ/wTg38K9iLetlDNar1ciMui829fnT+IVN82JcF7EMgTEvB4/Df+GZ5TSFTkSy+ASMJFfHy4fQrAtANklX3kXA+AoXm5+uWh95bhqlEjr996F01N3WUxPRi68PApAoGBAP1ZZGhsHlJgGmrFLKbROZyoK2eD76BwPoiMoLimyhPnfVnrhcghIbFJQmQP4gDEhWEqB6J+fi04luSHyKGTK/kN0Tt+Te5hzEa/txBBHfOQZI04m7aZvXN9kgIjhNT2dcmQnbZ7I0JWd5HDT3D+WURsAwp+Cbcisaz34xXNoKPvAoGBAJYSIWh2KxdFAunUmZkmadkF/n4LihGz/CJNO9A5o6nRcBsWIxi//oCj1eTpQYsMJ43vbsZHsXa/+RGysloQlsqxtaRLz8qHxFF6qV2ojM0BPPrhdu6YNIyESrn3ff6D40IG+6z7E4iMl50YS1Mx4bmdjleIMeHYfYUCbbYeHyVNAoGBAPVjvmN+RahYOX4tWWCCyyC3qsLrAhEOZyNvwsTXmGfLEpkkDUKZBL9pTAsLb0Z7Ew3X3elASAqZA157PpNxr2feQEk1v1okE+57B1+REue1dg9rQzeMlfnlKKU1rhVwWwpPLtNvVemNQudGnA2/7srdK9zf050014/H0oZt0yi1AoGAGhc427J/t2H2KbUepzO4f1S9dCiJbp5+HXCUD5WV0LZq6SqmG211z+OsEkpDbOtGDTUtayeXwO+LW/pXa7Uqoj7XN6M+kxWbmhbbTz84i4PFmFCOntizeiKd40sWCqPfZOFV7DMSqFDZIyTQI7yuY9jyoGE7WuqKmA9eB6WhAJkCgYBteBcfL3iF5V0zC5nxA9/WMMkyx2dO+lb531cnGdm0Z04s6vwbWoonEA0NmObC/OlwBOdyqdmw13DhCAnIlYVrAy+Vo0ZDZ7A9ufrSVjjKY+IKsEj63gu2Zwff+tGiXSXTGRayAmh740XreUwPp6ruTBQFrpUEqCAWcpxJOxckFg==",
                    PublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEApm/TIWgfQN+x3G/AV12xSUa6V2DWK9H36Q7wQJhYmVKdiZmM0gpg+1tBnT0b6DpaQMLRmINze8/4QrogZAuDLkDphYzsqDo0P+JpYgLkL3LngAEaSPQMfM4x3yrRvAo9LmtUpNOgh/s6c4z7OdCrjPNCCjxPqYCKoZzaxrJl5lEKP2pJPlktVLsYmlhMq5SuK46lkTJC24nxXA4nrNuVM7JtIVcHhTLJflRlimx+wOJiJXZYWwN2XgEW0K2moTdkYCIOG42d9Bq+D/9tHQQ5ARgf2rjRHl/tF94coqr1CZ2HcHroDz1jZJ4x/sF3XF59M+upL+/CsQZbhdb06knttQIDAQAB",
                };
            }
            else
            {
                alipayAccount = new Entity.Pay.AliPayAccount()
                {
                    AppId = "2015032500039272",
                    IsRsa2 = false,
                    PrivateKey = "MIICWwIBAAKBgQCqQ2IEiAYRExAarssLVN8KjVqcT/cE/iAlmuTy9Yh71GKUr2+Vr0wsj50LVvSmWanp4QCuwVNv+LXzSspGN0lfM4G3JFmm++lZfXU9aOQReNvJdRxjIcOPz+hM1z9YYZfmXKX0OEOVzFMA1vd7OlH47Vy2CJLzN1hTofbmXkO4tQIDAQABAoGAK218dsNrKLfAB85Fo+JF8Z8UWYJb8z4OXQkhFIdkBJGrg1ksEPXhbAxFdjr7s+Jy4GCvl+NfsNOzNRcCeN5pLCB1jp9NjwIXxhFsbVE3zcqxsLq4P62np8KXfsrXAGjvZGei3pa83cBR6mNLOgmzVldzHG1vNhtDrs0CqmciQwECQQDeKwzIYvzoRvIKGxheUEsMdTvEFOJOatu2R9k5V+JtBZrtednQe790YDQ9oTO1ZjdXmopgLpte49lkm8L3eUWRAkEAxDDiB7rm2cN7OAP5F/nJM/1CNu0AtFwcwbtiXguNuYVo6iEqPyypXIxFoKnQ2NMBzXtLz2tVayRhewVil8me5QJAPK4tc531zcty2GfGJBxyIxjyFgBOP3TYRdUh85OZeIWLZ0lcwKDMDhEos5yP7v/YJclD+jlAno5FFkGk4srwwQJARLJpMxO66d2NM9wQSNjqHw47NUhfysfGOgAHPa8F/UQ9rF3YkS5uTz2+07cirgmUxAK8VPDchBvFFnKYR1YOEQJATfMtRRNSVl6rzWjXGt4CG/KMxVo8QFeqDCwoUU8muOgU4d7LqGNxOG4leeWQO6iSZ7DdVhrHN0QJ4fhFvw5LFQ==",
                    PublicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQDDI6d306Q8fIfCOaTXyiUeJHkrIvYISRcc73s3vF1ZT7XN8RNPwJxo8pWaJMmvyTn9N4HQ632qJBVHf8sxHi/fEsraprwCtzvzQETrNRwVxLO5jVmRGi60j8Ue1efIlzPXV9je9mkjzOmdssymZkh2QhUrCmZYI/FCEa3/cNMW0QIDAQAB",
                };
            }
            return alipayAccount;
        }

        /// <summary>
        /// 获取基本账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetDefaultAliPayAuthResponse>> GetDefaultAliPayAuth(GetDefaultAliPayAuthRequest request)
        {
            var aliPayAccount = GetDefaultAliAccount();
            string redirectUrl = HttpUtility.UrlEncode(request.RedirectUrl);
            var aliUrl = $"https://openauth.alipay.com/oauth2/publicAppAuthorize.htm?app_id={aliPayAccount.AppId}&scope=auth_base&redirect_uri={redirectUrl}";
            return PayResponse<GetDefaultAliPayAuthResponse>.Success(new GetDefaultAliPayAuthResponse()
            {
                AppId = aliPayAccount.AppId,
                AuthUrl = aliUrl
            });
        }

        /// <summary>
        /// 获取默认支付宝应用的openid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<string>> GetDefaultAliOpenId(AliUidRequest request)
        {
            var aliPayAccount = GetDefaultAliAccount();
            var response = await AliPayUtil.GetAliUid(request.Code, aliPayAccount);
            return new PayResponse<string>(response.UserId);
        }

        /// <summary>
        /// 获取通用支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PayAccountCommonResponse>> GetPayAccountCommon(PayAccountCommonRequest request)
        {
            var account = await _orderService.GetPayAccountCommon(request);
            return new PayResponse<PayAccountCommonResponse>(account);
        }
        /// <summary>
        /// 获取微信商圈支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PayAccountWxMpResponse>> GetWxMchPayAccount(WxMchIdRequest request)
        {
            var account = await _orderService.GetWxMchPayAccount(request);
            return new PayResponse<PayAccountWxMpResponse>(account);
        }
        //public async Task<>

        /// <summary>
        /// 获取商户收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ShopPayAccountQueryResult>> GetShopPayAccounts(ShopPayAccountQueryRequest request)
        {
            return await _shopPayAccountService.GetShopPayAccounts(request);
        }

        /// <summary>
        /// 提供服务商相关账号数据查询，注意这个接口返回的所有的数据都是脱敏的，
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PlatformAccountResult>> GetPlatformAccounts(PlatformAccountRequest request)
        {
            return await _platformAccountService.GetPlatformAccounts(request);
        }

        /// <summary>
        /// 获取商户收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<AddShopAccountResponse>> AddShopAccount(AddShopAccountRequest request)
        {
            return await _shopPayAccountService.AddShopAccount(request);
        }

        /// <summary>
        /// 根据shopIds获取商户支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PayPlatformShopPayAccountQueryResult>> GetShopPayAccountsByShopIds(PayPlatformShopPayAccountQueryRequest request)
        {
            return await _shopPayAccountService.GetShopPayAccountsByShopIds(request);
        }

        /// <summary>
        /// 获取平台商场收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<PlatformMallPayAccountResult>> GetPlatformMallPayAccounts(PlatformMallPayAccountRequest request)
        {
            return await _shopPayAccountService.GetPlatformMallPayAccounts(request);
        }

        /// <summary>
        /// 获取商场平台支付渠道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<MallPlatformPayChannelResult>> GetMallPlatformPayChannel(MallPlatformPayChannelRequest request)
        {
            return await _shopPayAccountService.GetMallPlatformPayChannel(request);
        }

        /// <summary>
        /// 获取分账支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetSharePayAccountResponse>> GetSharePayAccount(GetSharePayAccountRequest request)
        {
            return await _shopPayAccountService.GetSharePayAccount(request);
        }

    }
}
