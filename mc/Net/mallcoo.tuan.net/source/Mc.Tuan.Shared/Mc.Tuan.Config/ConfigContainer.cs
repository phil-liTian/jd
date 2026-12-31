using Mc.Tuan.Util;

namespace Mc.Tuan.Config
{
    public class ConfigContainer
    {
        public static string Service_User
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Service_User;
            }
        }
        public static string MPUserService
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().MPUserService;
            }
        }
        public static string Service_PayCenter
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Service_PayCenter;
            }
        }

        public static string Service_Common
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Service_Common;
            }
        }
        //public static string Service_MsgCenter
        //{
        //    get
        //    {
        //        return GlobalConfigContainerUtil.Instance().Service_MsgCenter;
        //    }
        //}

        public static string Service_MsgCenter2
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Service_MsgCenter2;
            }
        }


        public static string Service_Member
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Service_Member;
            }
        }

        public static string Service_Coupon_v2
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Service_Coupon_v2;
            }
        }
        public static string Service_Marketing
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Service_Market;
            }
        }

        /// <summary>
        /// C端订单支付结果页面地址
        /// </summary>
        public static string PayResultUrl
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().PayResultUrl;
            }
        }

        public static string RefundOrderListUrl
        {
            get
            {
                 return GlobalConfigContainerUtil.Instance().RefundOrderListUrl;
            }
        }

        public static string SystemId
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Tracing.SystemID;
            }
        }

        public static string SystemName
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Tracing.SystemName;
            }
        }

        public static string Enviroment
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Tracing.Environment;
            }
        }

        public static string Tuan_Redis
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Tuan_Redis;
            }
        }

        public static int Tuan_RedisDB
        {
            get
            {
                return int.Parse(GlobalConfigContainerUtil.Instance().Tuan_RedisDB);
            }
        }

        public static string Tuan_RabbitMQ
        {
            get
            {
                return "Tuan_RabbitMQ";
            }
        }

        public static string Tuan_RabbitMQ_TaskExchange
        {
            get
            {
                return "tuan_taskexchange";
        
            }
        }

        public static string Tuan_RabbitMQ_Broker
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Tuan_RabbitMQ;
            }
        }

        //public static string SiteDomain_MallcooAPI
        //{
        //    get
        //    {
        //        return GetAppSetting("SiteDomain_MallcooAPI");
        //    }
        //}

        public static string RabbitMq_Connection_String
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().RabbitMq_Connection_String;
            }
        }

        static string _tuanMySqlDB = null;
        public static string TuanMySqlDB
        {
            get
            {
                if (string.IsNullOrEmpty(_tuanMySqlDB))
                    _tuanMySqlDB = GlobalConfigContainerUtil.Instance().TuanMySqlDB;
                return _tuanMySqlDB;
            }
        }

        public static bool SubscribeMQ
        {
            get
            {
                string str = GlobalConfigContainerUtil.Instance().SubscribeMQ;
                if (string.IsNullOrEmpty(str))
                    return false;
                bool sub = false;
                bool.TryParse(str, out sub);
                return sub;
            }
        }

        /// <summary>
        /// 获取bi的mq名称
        /// </summary>
        public static string TuanBi_RabbitMQ
        {
            get
            {
                return "TuanBi_RabbitMQ";
            }
        }

        /// <summary>
        /// 获取bi的mq地址
        /// </summary>
        public static string TuanBi_RabbitMQ_Broker
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().TuanBi_RabbitMQ;
            }
        }



        /// <summary>
        /// 获取拼团默认头像地址
        /// </summary>
        public static string GroupDefaultAvatarUrl
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().GroupDefaultAvatarUrl;
            }
        }
        /// <summary>
        /// 团购商品详情地址
        /// </summary>
        public static string TuanGoodsDetail_Url
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().TuanGoodsDetail_Url;
            }
        }
        /// <summary>
        /// 团购商品列表地址
        /// </summary>
        public static string TuanGoodsList_Url
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().TuanGoodsList_Url;
            }
        }

        /// <summary>
        /// 维保服务地址
        /// </summary>
        public static string PMS_Service
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().PMS_Service;
            }
        }


        /// <summary>
        /// 企微服务地址
        /// </summary>
        public static string Enterprise_Service
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Enterprise_Service;
            }
        }

        /// <summary>
        /// 企微业务码
        /// </summary>
        public static string Enterprise_BusinessCode
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().EnterpriseBusinessCode;
            }
        }


        /// <summary>
        /// 卡券后台地址
        /// </summary>
        public static string SiteDomain_CardVoucherMP_Url
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().SiteDomain_CardVoucherMP;
            }
        }


        /// <summary>
        /// 支付中心后台地址
        /// </summary>
        public static string SiteDomain_PayCenterMP_Url
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().SiteDomain_PayCenterMP;
            }
        }
    }
}
