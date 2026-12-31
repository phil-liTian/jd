using Mc.Park.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public static class Dict
    {
        public static Dictionary<PayType, int> PayTypeDict = new Dictionary<PayType, int>()
        {
            {PayType.AliAppPay,1},
            {PayType.AliWapPay,1},
            {PayType.Cash,4},
            {PayType.AliPay,1},
            {PayType.AliPayWap,1},
            {PayType.UnionPayAllWay,2},
            {PayType.UnionPay,2 },
            {PayType.UnionPayControl,2 },
            {PayType.WeixinPay,3},
            {PayType.MpPay,3},
            {PayType.WftWx,3},
            {PayType.UmsWxPay,3},
            {PayType.AliNoSec,3},
            {PayType.WxNoSec,3},
            {PayType.AliJsPay,3},
            {PayType.WxMin,3}
        };

        public static Dictionary<PayType, string> PayTypeDict_Ls = new Dictionary<PayType, string>()
        {
            {PayType.MemberPoint, "00"},
            {PayType.AliPay,"01"},
            {PayType.AliPayWap,"01"},
            {PayType.WeixinPay,"02"},
            {PayType.MpPay,"02"},
            {PayType.UnionPayAllWay,"03"},
            {PayType.UnionPay, "03"},
            {PayType.UnionPayControl, "03"},
            {PayType.AliAppPay,"01"},
            {PayType.AliWapPay,"01"},
        };

        public static Dictionary<PayType, int> PayTypeDict_Sd = new Dictionary<PayType, int>()
        {
            {PayType.AliAppPay,2},
            {PayType.AliPay,2},
            {PayType.AliPayWap,2},
            {PayType.AliWapPay,2},
            {PayType.MpPay,1},
            {PayType.WeixinPay,1},
            {PayType.Cash,3},
            {PayType.CouponPay,3},
            {PayType.NoSelect,3},
            {PayType.UnionPayAllWay,3},
            {PayType.UnionPay,3},
            {PayType.UnionPayControl,3},
            {PayType.PaPay,10},
        };

        public static Dictionary<PayType, int> PayTypeDict_Cdjoycity = new Dictionary<PayType, int>()
        {
            {PayType.AliAppPay,3},
            {PayType.AliWapPay,3},
            {PayType.AliPay,3},
            {PayType.AliPayWap,3},
            {PayType.UnionPayAllWay,1},
            {PayType.WeixinPay,0},
            {PayType.MpPay,0},
            {PayType.MemberPoint,3},
            {PayType.CouponPay,3}
        };

        /// <summary>
        /// 无感支付方式
        /// </summary>
        public static Dictionary<PayType, int> PayTypeDict_Ali = new Dictionary<PayType, int>()
        {
            {PayType.AliJsPay, 1},
            {PayType.AliNoSec, 2}
        };

        /// <summary>
        /// 无感支付状态
        /// </summary>
        public static Dictionary<PayOrderStatus, int> OrderStatus_Ali = new Dictionary<PayOrderStatus, int>()
        {
            {PayOrderStatus.Cencel,1},
            {PayOrderStatus.Out,1},
            {PayOrderStatus.PartialRefund,1},
            {PayOrderStatus.Payed,0},
            {PayOrderStatus.RefundFail,1},
            {PayOrderStatus.Refunding,1},
            {PayOrderStatus.RefundSuccess,1},
            {PayOrderStatus.WaitPay,1}
        };


        public static Dictionary<PayType, string> PayTypeDict_XG = new Dictionary<PayType, string>()
        {
            {PayType.AliAppPay,"04"},
            {PayType.AliWapPay,"04"},
            {PayType.Cash,"01"},
            {PayType.AliPay,"04"},
            {PayType.AliPayWap,"04"},
            {PayType.UnionPayAllWay,"02"},
            {PayType.UnionPay,"02" },
            {PayType.UnionPayControl,"02" },
            {PayType.WeixinPay,"03"},
            {PayType.MpPay,"03"},
        };

        public static Dictionary<PayType, string> PayTypeDict_Tyc = new Dictionary<PayType, string>()
        {
            {PayType.AliAppPay,"支付宝"},
            {PayType.AliWapPay,"支付宝"},
            {PayType.AliPay,"支付宝"},
            {PayType.AliPayWap,"支付宝"},
            {PayType.WeixinPay,"微信"},
            {PayType.MpPay,"微信"},
        };

        public static Dictionary<PayType, string> PayTypeDict_Lh = new Dictionary<PayType, string>()
        {
            {PayType.AliAppPay,"5"},
            {PayType.AliWapPay,"5"},
            {PayType.AliPay,"5"},
            {PayType.AliPayWap,"5"},
            {PayType.WeixinPay,"2"},
            {PayType.MpPay,"2"},
        };
        public static Dictionary<PayType, string> PayTypeDict_Rhtd = new Dictionary<PayType, string>()
        {
            {PayType.AliAppPay,"1"},
            {PayType.AliPay,"1"},
            {PayType.AliPayWap,"1"},
            {PayType.AliWapPay,"1"},

            {PayType.MpPay,"3"},
            {PayType.WeixinPay,"3"},
            
            {PayType.UnionPayAllWay,"2"},
            {PayType.UnionPay,"2"},
            {PayType.UnionPayControl,"2"},
        };

        public static Dictionary<PayType, string> PayTypeDict_WhThl = new Dictionary<PayType, string>()
        {
            {PayType.AliAppPay,"5"},
            {PayType.AliPay,"5"},
            {PayType.AliPayWap,"5"},
            {PayType.AliWapPay,"5"},

            {PayType.MpPay,"4"},
            {PayType.WeixinPay,"4"},
        };

        /// <summary>
        /// JTCityParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static int Get_PayTypeDict(PayType payType)
        {
            int res = 0;
            switch (payType)
            {
                case PayType.AliAppPay:
                case PayType.AliWapPay:
                case PayType.AliPay:
                case PayType.AliPayWap:
                    res = 1;
                    break;
                case PayType.UnionPayAllWay:
                case PayType.UnionPay:
                case PayType.UnionPayControl:
                    res = 2;
                    break;
                case PayType.WeixinPay:
                case PayType.MpPay:
                case PayType.WftWx:
                case PayType.UmsWxPay:
                case PayType.AliNoSec:
                case PayType.WxNoSec:
                case PayType.AliJsPay:
                case PayType.WxMin:
                    res = 3;
                    break;
                case PayType.Cash:
                    res = 4;
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// LsgjParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static string Get_PayTypeDict_Ls(PayType payType)
        {
            string res = "0";
            switch (payType)
            {
                case PayType.MemberPoint:
                    res = "00";
                    break;
                case PayType.AliPay:
                case PayType.AliPayWap:
                case PayType.AliAppPay:
                case PayType.AliWapPay:
                    res = "01";
                    break;
                case PayType.WeixinPay:
                case PayType.MpPay:
                    res = "02";
                    break;
                case PayType.UnionPayAllWay:
                case PayType.UnionPay:
                case PayType.UnionPayControl:
                    res = "03";
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// ShJoycityParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static int Get_PayTypeDict_Sd(PayType payType)
        {
            int res = 0;
            switch (payType)
            {
                case PayType.WeixinPay:
                case PayType.MpPay:
                    res = 1;
                    break;
                case PayType.AliAppPay:
                case PayType.AliWapPay:
                case PayType.AliPay:
                case PayType.AliPayWap:
                    res = 2;
                    break;
                case PayType.Cash:
                case PayType.CouponPay:
                case PayType.NoSelect:
                case PayType.UnionPayAllWay:
                case PayType.UnionPay:
                case PayType.UnionPayControl:
                    res = 3;
                    break;
                case PayType.PaPay:
                    res = 10;
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// CdJoycityParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static int Get_PayTypeDict_Cdjoycity(PayType payType)
        {
            int res = 0;
            switch (payType)
            {
                case PayType.AliAppPay:
                case PayType.AliWapPay:
                case PayType.AliPay:
                case PayType.AliPayWap:
                case PayType.MemberPoint:
                case PayType.CouponPay:
                    res = 2;
                    break;
                case PayType.WeixinPay:
                case PayType.MpPay:
                case PayType.WxNoSec:
                    res = 0;
                    break;
                case PayType.UnionPayAllWay:
                    res = 21;
                    break;
                case PayType.NoSelect:
                    res = 4;
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// AlipayParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static string Get_PayTypeDict_Ali(PayType payType)
        {
            string res = "0";
            switch (payType)
            {
                case PayType.AliJsPay:
                    res = "1";
                    break;
                case PayType.AliNoSec:
                    res = "2";
                    break;
                default:
                    break;
            }
            return res;
        }
        /// <summary>
        /// AlipayParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static string Get_OrderStatus_Ali(PayOrderStatus payType)
        {
            string res = "";
            switch (payType)
            {
                case PayOrderStatus.Payed:
                    res = "0";
                    break;
                case PayOrderStatus.Cencel:
                case PayOrderStatus.Out:
                case PayOrderStatus.PartialRefund:
                case PayOrderStatus.RefundFail:
                case PayOrderStatus.Refunding:
                case PayOrderStatus.RefundSuccess:
                case PayOrderStatus.WaitPay:
                    res = "1";
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// XGDDParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static string Get_PayTypeDict_XG(PayType payType)
        {
            string res = "0";
            switch (payType)
            {
                case PayType.Cash:
                    res = "01";
                    break;
                case PayType.UnionPayAllWay:
                case PayType.UnionPay:
                case PayType.UnionPayControl:
                    res = "02";
                    break;
                case PayType.WeixinPay:
                case PayType.MpPay:
                    res = "03";
                    break;
                case PayType.AliPay:
                case PayType.AliPayWap:
                case PayType.AliAppPay:
                case PayType.AliWapPay:
                    res = "04";
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// TycParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static string Get_PayTypeDict_Tyc(PayType payType)
        {
            string res = "微信";
            switch (payType)
            {
                case PayType.MpPay:
                case PayType.WeixinPay:
                    res = "微信";
                    break;
                case PayType.AliAppPay:
                case PayType.AliPay:
                case PayType.AliPayWap:
                case PayType.AliWapPay:
                    res = "支付宝";
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// HdwhcParkService,RhtdParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static string Get_PayTypeDict_Rhtd(PayType payType)
        {
            string res = "3";
            switch (payType)
            {
                case PayType.MpPay:
                case PayType.WeixinPay:
                case PayType.WxNoSec:
                case PayType.WxMin:
                    res = "3";
                    break;
                case PayType.AliAppPay:
                case PayType.AliPay:
                case PayType.AliPayWap:
                case PayType.AliWapPay:
                case PayType.AliMinPay:
                case PayType.AliNoSec:
                    res = "1";
                    break;
                case PayType.UnionPayAllWay:
                case PayType.UnionPay:
                case PayType.UnionPayControl:
                    res = "2";
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// WhThlParkService
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static string Get_PayTypeDict_WhThl(PayType payType)
        {
            string res = "0";
            switch (payType)
            {
                case PayType.MpPay:
                case PayType.WeixinPay:
                case PayType.WxMin:
                case PayType.YunGuWxMinPay:
                    res = "4";
                    break;
                case PayType.AliAppPay:
                case PayType.AliPay:
                case PayType.AliPayWap:
                case PayType.AliWapPay:
                case PayType.AliMinPay:
                case PayType.YunGuAliMinPay:
                    res = "5";
                    break;
                default:
                    break;
            }
            return res;
        }

    }
}
