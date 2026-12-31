using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Repository
{
    /// <summary>
    /// 数据库链接配置类 
    /// </summary>
    public class DBConfigHelp
    {
        /// <summary>
        /// 卡券ES
        /// </summary>
        public static string ESDB_MP = string.Empty;

        /// <summary>
        /// 卡券普通数据库[Coupon]
        /// </summary>
        public static string MongoDB_MP_Coupon = string.Empty;

        /// <summary>
        /// 卡券大数据数据库[Coupon_Ext]
        /// </summary>
        public static string MongoDB_MP_Coupon_Ext = string.Empty;

        /// <summary>
        /// 标准版猫酷数据库[SP_Mall]
        /// </summary>
        public static string MongoDB_MP_SP_Mall = string.Empty;

        /// <summary>
        /// 项目版猫酷数据库[Mallcoo]
        /// </summary>
        public static string MongoDB_PP_Mallcoo = string.Empty;

        /// <summary>
        /// 系统配置[Mallcoo]
        /// </summary>
        public static string MongoDB_Config_Mallcoo = string.Empty;

        /// <summary>
        /// 券中心数据库【CouponCenter】
        /// </summary>
        public static string MongoDB_CouponCenter = string.Empty;

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init(Dictionary<string,string> dic)
        {
            if (dic.ContainsKey(nameof(ESDB_MP)))
            {
                ESDB_MP = dic[nameof(ESDB_MP)];
            }

            if (dic.ContainsKey(nameof(MongoDB_MP_Coupon)))
            {
                MongoDB_MP_Coupon = dic[nameof(MongoDB_MP_Coupon)];
            }

            if (dic.ContainsKey(nameof(MongoDB_MP_Coupon_Ext)))
            {
                MongoDB_MP_Coupon_Ext = dic[nameof(MongoDB_MP_Coupon_Ext)];
            }

            if (dic.ContainsKey(nameof(MongoDB_MP_SP_Mall)))
            {
                MongoDB_MP_SP_Mall = dic[nameof(MongoDB_MP_SP_Mall)];
            }

            if (dic.ContainsKey(nameof(MongoDB_PP_Mallcoo)))
            {
                MongoDB_PP_Mallcoo = dic[nameof(MongoDB_PP_Mallcoo)];
            }

            if (dic.ContainsKey(nameof(MongoDB_Config_Mallcoo)))
            {
                MongoDB_Config_Mallcoo = dic[nameof(MongoDB_Config_Mallcoo)];
            }

            if (dic.ContainsKey(nameof(MongoDB_CouponCenter)))
            {
                MongoDB_CouponCenter = dic[nameof(MongoDB_CouponCenter)];
            }
        }
    }
}
