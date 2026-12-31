namespace Mc.PayCenter.Util
{
    public class GlobalConfigContainerUtil
    {
        /// <summary>
        /// 
        /// </summary>
        private static GlobalConfigContainer configData;
        public static void Init(GlobalConfigContainer option)
        {
            configData = option;
        }


        public static GlobalConfigContainer Instance()
        {
            return configData;
        }

        /// <summary>
        /// 支付成功地址
        /// </summary>
        public static string PaySuccessUrl => configData.ReturnUrl;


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
                var setting = configData.NotifyInterval;
                if (!int.TryParse(setting, out _notifyInterval))
                    _notifyInterval = 15;
                return _notifyInterval;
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
                var setting = configData.Max_NotifyCount;
                if (!int.TryParse(setting, out _maxnotifyCount))
                    _maxnotifyCount = 3;
                return _maxnotifyCount;
            }
        }



        public static decimal DepositAmount
        {
            get
            {
                string amount = configData.DepositAmount;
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
                string amount = configData.LowDepositAmount;
                decimal result;
                if (!decimal.TryParse(amount, out result))
                {
                    result = 0.1M;//给一个默认值
                }
                return result;
            }
        }

        /// <summary>
        /// 江苏银行通知地址
        /// </summary>
        public static string JsbNotifyUrl => configData.JsbPayNoticeUrl;
        /// <summary>
        /// 银联商务全民付通知地址
        /// </summary>
        public static string QmfNotifyUrl => configData.QmfPayNoticeUrl;
        /// <summary>
        /// 银联商务全民付移动支付通知地址
        /// </summary>
        public static string QmfWxNotifyUrl => configData.QmfWxPayNoticeUrl;


        public static long[] LowDepositAmountMallId
        {
            get
            {
                try
                {
                    string mallIds = configData.LowDepositAmountMallId;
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




        public static string SpMall_Mongodb
        {
            get { return "SP_Mall"; }
        }
    }
}
