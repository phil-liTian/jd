using Mc.Park.Service.ContractModel.TONGDUN;
using Raven.Rpc.HttpProtocol;
using StackExchange.Redis;
using System;

namespace Mc.Park.Service
{
    /// <summary>
    /// 铜盾
    /// </summary>
    public class TDIdentifyClient
    {
        #region init

        /// <summary>
        /// 查询拦截接口
        /// </summary>
        private static readonly string promoUrl = "/fraud/promo/v3";
        /// <summary>
        /// 交易拦截接口
        /// </summary>
        private static readonly string transactionUrl = "/fraud/transaction/v3";

        private static string partner_code = System.Configuration.ConfigurationManager.AppSettings["TDAPI_PartnerCode"];

        private static string partner_key = System.Configuration.ConfigurationManager.AppSettings["TDAPI_PartnerKey"];

        private static TDIdentifyClient _instance = null;
        private RpcHttpClient _client;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static TDIdentifyClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行TDIdentifyClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private TDIdentifyClient(RpcHttpClient client)
        {
            _client = client;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new TDIdentifyClient(client);
        }


        #endregion

        #region {  }

        public FraudIdentityResponse TDIdentifyOrder(string ip, string blackBox, string accountId, string mobile, Ext ext, string orderId, double orderPrice)
        {
            FraudIdentityRequest request = new FraudIdentityRequest()
            {
                decision_event = "order_payment",
                ext = ext
            };
            if (!string.IsNullOrWhiteSpace(orderId))
            {
                request.order_id = orderId;
                ContractModel.TONGDUN.Order order = new ContractModel.TONGDUN.Order()
                {
                    order_id = orderId,
                    order_create_time = getTimeISO8601(DateTime.Now),
                    amount = new Amount 
                    {
                        currency = "CNY",
                        amount_local = orderPrice,
                        amount_cny = orderPrice,
                    }
                };
                request.order = order;
            }
            return TDIdentify(ip, blackBox, accountId, mobile, transactionUrl, request);
        }


        public FraudIdentityResponse TDIdentifyLookup(string ip, string blackBox, string accountId, string mobile, Ext ext)
        {
            FraudIdentityRequest request = new FraudIdentityRequest()
            {
                decision_event = "lookup",
                ext = ext
            };
            return TDIdentify(ip, blackBox, accountId, mobile, promoUrl, request);
        }

        /// <summary>
        /// 铜盾校验
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="blackBox"></param>
        /// <param name="mobile"></param>
        /// <param name="registerTime"></param>
        /// <param name="loginTime"></param>
        /// <param name="decisionEvent"></param>
        /// <returns></returns>
        public FraudIdentityResponse TDIdentify(string ip, string blackBox, string accountId, string mobile, string urlNow, FraudIdentityRequest request)
        {
            var urlPath = urlNow + "?partner_code=" + partner_code + "&partner_key=" + partner_key;

            Terminal terminal = new Terminal()
            {
                ip = ip,
                black_box = blackBox
            };
            // 这个地方需不需要从用户中心获取，待定
            EventDetail event_detail = new EventDetail()
            {
                account = new Account()
                {
                    account_id = accountId,
                    register_time = getTimeISO8601(DateTime.Now),
                    login_time = getTimeISO8601(DateTime.Now)
                }
            };
            try
            {
                if (!string.IsNullOrWhiteSpace(mobile))
                {
                    Service.MobileDetailModel phoneNumber = Service.MobileDetailHelper.GetMobileDetail(mobile);
                    event_detail.account.phone = new Phone();
                    int country_code = 86;
                    int.TryParse(phoneNumber.Prefix, out country_code);
                    event_detail.account.phone.country_code = country_code;
                    event_detail.account.phone.phone_number = phoneNumber.Mobile;
                }
            }
            catch { }
            if (null != request)
            {
                request.channel = "maoku_applet";
                request.event_time = getTimeISO8601(DateTime.Now);
                request.session_id = accountId;
                request.account_id = accountId;
                request.terminal = terminal;
                request.event_detail = event_detail;
            }
            return _client.Post<FraudIdentityRequest, FraudIdentityResponse>(urlPath, request);
        }

        private string getTimeISO8601(DateTime? dateTime)
        {
            if (dateTime == null)
            {
                dateTime = DateTime.Now;
            }

            DateTimeOffset dateTimeOffset = new DateTimeOffset(dateTime.Value, TimeZoneInfo.Local.GetUtcOffset(dateTime.Value));
            string iso8601String = dateTimeOffset.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz");

            return iso8601String;
        }
        #endregion
    }
}
