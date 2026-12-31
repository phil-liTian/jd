using Mc.CatCoupon.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Repository
{
    /// <summary>
    /// 数据库链接配置类 
    /// </summary>
    public class DBConfigHelp
    {
        /// <summary>
        /// 猫管家发券数据库[CatCoupon]
        /// </summary>
        public static string MongoDB_MP_CatCoupon = string.Empty;

        /// <summary>
        /// 猫管家发券数据库名（默认CatCoupon，可由 appsettings 的 MongoDB_MP_CatCoupon.DbName 覆盖）
        /// </summary>
        public static string MongoDB_MP_CatCoupon_DbName = "CatCoupon";

        /// <summary>
        /// 标准版猫酷数据库[SP_Mall]
        /// </summary>
        public static string MongoDB_MP_SP_Mall = string.Empty;

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            MongoDB_MP_CatCoupon = GlobalConfigContainerUtil.Instance().MongoDB_MP_CatCoupon.ConnString;

            var catCouponDbName = GlobalConfigContainerUtil.Instance().MongoDB_MP_CatCoupon.DbName;
            MongoDB_MP_CatCoupon_DbName = string.IsNullOrWhiteSpace(catCouponDbName) ? "CatCoupon" : catCouponDbName;

            MongoDB_MP_SP_Mall = GlobalConfigContainerUtil.Instance().MongoDB_MP_SP_Mall.ConnString;
        }
    }
}
