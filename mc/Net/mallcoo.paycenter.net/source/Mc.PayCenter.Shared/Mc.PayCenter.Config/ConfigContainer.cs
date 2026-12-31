using Mallcoo.AspNetCore;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Config
{
    public class ConfigContainer
    {
        static ConfigContainer _instance;
        public static ConfigContainer Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(ConfigContainer))
                    {
                        if (_instance == null)
                        {
                            _instance = new ConfigContainer();
                        }
                    }
                }
                return _instance;
            }
        }

        //private SettingType RunEnv
        //{
        //    get; set;
        //}

        //private bool IsDev
        //{
        //    get { return (int)RunEnv == 10; }
        //}

        private Dictionary<string, string> _cache = new Dictionary<string, string>();

        private ConfigContainer()
        {
            //string runEnv = GetConfigInFile("runEnv");
            //SettingType type = (SettingType)Enum.Parse(typeof(SettingType), runEnv, true);
            //RunEnv = type;
            //if (!IsDev)
            //{
            //    ConfigAPIClient.Init(new RpcHttpClient("http://config.service.mallcoo.cn/"));
            //    ConfigAPIClient.FileAddress = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            //    _log.Info("ConfigAPIClient inited, runEnv:{0}， localConfig:{1}", RunEnv, ConfigAPIClient.FileAddress);
            //}
        }

        public static string AuthoredUrl => GetAppSetting("MpAuthoredUrl");
        public static string PayCenter_RabbitMQ => "PayCenter_RabbitMQ";
        public static string PayCenter_RabbitMQ_Broker => GetAppSetting("PayCenter_RabbitMQ");
        public static string PayCenter_Redis => GetAppSetting("Redis_PayCenter");
        public static string WftWxNotifyUrl => GetAppSetting("WftWxNotifyUrl");
        public static string UmsNotifyUrl => GetAppSetting("UmsNotifyUrl");
        public static string UmsPayUrl => GetAppSetting("UmsPayUrl");
        public static string UmsQueryUrl => GetAppSetting("UmsQueryUrl");
        public static string UmsRefundUrl => GetAppSetting("UmsRefundUrl");
        public static string UmsRefundQueryUrl => GetAppSetting("UmsRefundQueryUrl");
        public static string UmsMinPayUrl => GetAppSetting("UmsMinPayUrl");
        public static string UmsMinNotifyUrl => GetAppSetting("UmsMinNotifyUrl");
        //通联支付站点地址
        public static string AllInPayDomainUrl => GetAppSetting("AllInPayDomainUrl");
        //通联支付通知地址
        public static string AllInPayNoticeUrl => GetAppSetting("AllInPayNoticeUrl");


        //邮件服务器
        public static string BillEmailServerHost => GetAppSetting("BillEmailServerHost");
        //邮件地址
        public static string BillMailAddress => GetAppSetting("BillMailAddress");
        //邮件密码
        public static string BillMailAddressPwd => GetAppSetting("BillMailAddressPwd");

        //白条签署跳转链接
        public static string JdaMerchantSignBackUrl => GetAppSetting("JdaMerchantSignBackUrl");

        //银联商务全民付通知地址
        public static string QmfNotifyUrl => GetAppSetting("QmfPayNoticeUrl");

        //江苏银行一码付通知地址
        public static string JsbNotifyUrl => GetAppSetting("JsbPayNoticeUrl");

        //卓悦汇支付站点地址
        public static string InJoyPayDomainUrl => GetAppSetting("InJoyPayDomainUrl");
        //卓悦汇微信小程序支付通知地址
        public static string InJoyWxminPayNoticeUrl => GetAppSetting("InJoyWxminPayNoticeUrl");

        //云闪付支付站点地址
        public static string YunShanFuDomainUrl => GetAppSetting("YunShanFuDomainUrl");
        //云闪付小程序支付通知地址
        public static string YsfMinPayNoticeUrl => GetAppSetting("YsfMinPayNoticeUrl");
        //云闪付小程序退款通知地址
        public static string YsfMinPayRefundNoticeUrl => GetAppSetting("YsfMinPayRefundNoticeUrl");

        //银联商务全民付公众号支付站点地址
        public static string QmfWxDomainUrl => GetAppSetting("QmfWxDomainUrl");
        
        //银联商务全民付公众号通知地址
        public static string QmfWxNotifyUrl => GetAppSetting("QmfWxPayNoticeUrl");

        //通用支付通知地址
        public static string CommonPayNoticeUrl => GetAppSetting("CommonPayNoticeUrl");
        //通用支付退款通知地址
        public static string CommonPayRefundNoticeUrl => GetAppSetting("CommonPayRefundNoticeUrl");


        public static int PayCenter_Redis_DB
        {
            get
            {
                int db;
                var dbStr = GetAppSetting("Redis_PayCenter_DB");
                if (int.TryParse(dbStr, out db))
                    return db;
                return 4;
            }
        }

        static int _maxnotifyCount;
        /// <summary>
        /// 通知应用系统最大重试次数（默认3次）
        /// </summary>
        public static int MaxNotifyCount
        {
            get
            {
                if (_maxnotifyCount > 0)
                    return _maxnotifyCount;
                var setting = GetAppSetting("Max_NotifyCount");
                if (!int.TryParse(setting, out _maxnotifyCount))
                    _maxnotifyCount = 3;
                return _maxnotifyCount;
            }
        }

        static int _notifyInterval;
        /// <summary>
        /// 通知应用系统初始间隔，默认15秒
        /// </summary>
        public static int NotifyInterval
        {
            get
            {
                if (_notifyInterval > 0)
                    return _notifyInterval;
                var setting = GetAppSetting("NotifyInterval");
                if (!int.TryParse(setting, out _notifyInterval))
                    _notifyInterval = 15;
                return _notifyInterval;
            }
        }

        public static bool SubscribeMQ
        {
            get
            {
                var sub = GetAppSetting("SubscribeMQ");
                bool result;
                bool.TryParse(sub, out result);
                return result;
            }
        }

        public static bool RequireSSL
        {
            get; private set;
        }

        public static string Pay_Mongodb_ConnectString
        {
            get { return GlobalConfigContainerUtil.Instance().MongoDB_PayCenter.ConnString; }
        }

        public static string SpMall_Mongodb_ConnectString
        {
            get { return GlobalConfigContainerUtil.Instance().MongoDB_SP_Mall.ConnString; }
        }

        public static string Pay_Mongodb
        {
            get { return "PayCenter"; }
        }
        public static string SpMall_Mongodb
        {
            get { return "SP_Mall"; }
        }

        static string GetAppSetting(string name)
        {
            return Mallcoo.AspNetCore.ConfigurationManager.AppSettings[name];
        }

        public static string AliNotifyUrl => GetAppSetting("AliNotifyUrl");

        public static string AliAppNotifyUrl => GetAppSetting("AliAppNotifyUrl");
        public static string AliNotifyUrlV1 => GetAppSetting("AliNotifyUrlV1");

        public static string AliAppNotifyUrlV1 => GetAppSetting("AliAppNotifyUrlV1");
        public static string WxMpNotifyUrl => GetAppSetting("WxMpNotifyUrl");

        public static string WxAppNotifyUrl => GetAppSetting("WxAppNotifyUrl");
        public static string WxNoSecNotifyUrl => GetAppSetting("WxNoSecNotifyUrl");
        public static string AliJsNotifyUrl => GetAppSetting("AliJsNotifyUrl");
        public static string PaySuccessUrl => GetAppSetting("ReturnUrl");
        public static string WxMinNotifyUrl => GetAppSetting("WxMinNotifyUrl");

        //招行一网通
        public static string CmbPayNoticeUrl => GetAppSetting("CmbPayNoticeUrl");
        public static string CmbSignNoticeUrl => GetAppSetting("CmbSignNoticeUrl");
        //招行免密支付
        public static string CmbNoSecSignNoticeUrl => GetAppSetting("CmbNoSecSignNoticeUrl");
        public static string CmbNoSecPayNoticeUrl => GetAppSetting("CmbNoSecPayNoticeUrl");
        public static string CmbNoSecRefundNoticeUrl => GetAppSetting("CmbNoSecRefundNoticeUrl");
        //招行一网通二维码支付通知地址
        public static string CmbQRPayNoticeUrl => GetAppSetting("CmbQRPayNoticeUrl");

        //京东无感停车通知地址
        public static string JdNoSecPayNoticeUrl => GetAppSetting("JdNoSecPayNoticeUrl");
        //支付宝小程序支付通知地址
        public static string AliMinNotifyUrl => GetAppSetting("AliMinNotifyUrl");
        //支付宝小程序服务商appid
        public static string AliMinISVAppId => GetAppSetting("AliMinISVAppId");
        //支付宝小程序服务商支付宝公钥
        public static string AliMinISVPublicKey => GetAppSetting("AliMinISVPublicKey");
        //支付宝小程序服务商应用私钥
        public static string AliMinISVPrivateKey => GetAppSetting("AliMinISVPrivateKey");

        //微信支付分免密支付通知地址
        public static string WxPointNoSecNotifyUrl => GetAppSetting("WxPointNoSecNotifyUrl");

        public static decimal DepositAmount
        {
            get
            {
                string amount = GetAppSetting("DepositAmount");
                decimal result;
                if (!decimal.TryParse(amount, out result))
                {
                    result = 500M;//给一个默认值
                }
                return result;
            }
        }

        public static decimal LowDepositAmount
        {
            get
            {
                string amount = GetAppSetting("LowDepositAmount");
                decimal result;
                if (!decimal.TryParse(amount, out result))
                {
                    result = 0.1M;//给一个默认值
                }
                return result;
            }
        }


        public static long[] LowDepositAmountMallId
        {
            get
            {
                try
                {
                    string mallIds = GetAppSetting("LowDepositAmountMallId");
                    List<long> result = new List<long>();
                    mallIds.Split(',').ToList<string>().ForEach(l => result.Add(System.Int64.Parse(l)));
                    return result.ToArray();
                }
                catch (System.Exception)
                {
                    return new long[] { 10008 };
                }

            }
        }




        public string TracingLogKafkaBroker => Get("kafka_tracelog");
        public string SystemId
        {
            get
            {
                return Get("systemid");
            }
        }

        public string SystemName
        {
            get
            {
                return Get("systemname");
            }
        }

        public string Enviroment
        {
            get
            {
                return Get("EnvironmentType");
            }
        }

        public string Get(string name)
        {
            if (!_cache.ContainsKey(name))
            {
                lock (_cache)
                {
                    if (!_cache.ContainsKey(name))
                    {
                        string v = null;

                        //if (IsDev)
                        //{
                        v = GetConfigInFile(name);
                        //}
                        //else
                        //{
                        //    v = GetConfigByAPI(name);
                        //}
                        _cache.Add(name, v);
                    }
                }
            }
            return _cache[name];
        }

        //public Dictionary<string, string> GetAll(List<string> names)
        //{
        //    Dictionary<string, string> vs = new Dictionary<string, string>();
        //    if (IsDev)
        //    {
        //        foreach (string name in names)
        //        {
        //            vs.Add(name, GetConfigInFile(name));
        //        }
        //    }
        //    else
        //    {
        //        vs = GetConfigsByAPI(names);
        //    }
        //    foreach (string key in vs.Keys)
        //    {
        //        if (!_cache.ContainsKey(key))
        //        {
        //            lock (_cache)
        //            {
        //                if (!_cache.ContainsKey(key))
        //                {
        //                    _cache.Add(key, vs[key]);
        //                }
        //            }
        //        }
        //    }
        //    return vs;
        //}

        //private string GetConfigByAPI(string name)
        //{
        //    string v = null;
        //    GetByKeysAndTypeParam par = new GetByKeysAndTypeParam();
        //    par.type = RunEnv;
        //    par.Keys = new List<string>(1) { name };
        //    var response = ConfigAPIClient.GetInstance.GetByKeysAndType(par);
        //    if (response.Data == null || !response.Data.ContainsKey(name))
        //    {
        //        _log.Error("response data null, code {0}, msg {1}, key {2}", response.Code, response.Message, name);
        //        return null;
        //    }
        //    v = response.Data[name];
        //    return v;
        //}

        //private Dictionary<string, string> GetConfigsByAPI(List<string> names)
        //{
        //    GetByKeysAndTypeParam par = new GetByKeysAndTypeParam();
        //    par.type = RunEnv;
        //    par.Keys = names;
        //    var response = ConfigAPIClient.GetInstance.GetByKeysAndType(par);
        //    return response.Data;
        //}
        /// <summary>
        /// 是否需要保存支付请求时的响应数据
        /// </summary>
        public static bool RequestSave
        {
            get
            {
                var setting = GetAppSetting("PayRequestSave");
                bool result;
                if (bool.TryParse(setting, out result))
                    return result;
                return false;
            }
        }



        private string GetConfigInFile(string name)
        {
            return Mallcoo.AspNetCore.ConfigurationManager.AppSettings[name];
        }
    }
}
