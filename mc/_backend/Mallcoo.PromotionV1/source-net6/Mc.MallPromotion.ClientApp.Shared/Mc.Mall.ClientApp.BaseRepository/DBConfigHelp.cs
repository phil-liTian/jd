using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.BaseRepository
{
    /// <summary>
    /// 数据库链接配置类
    /// </summary>
    public class DBConfigHelp
    {
        /// <summary>
        /// 项目版数据库[Mallcoo]
        /// </summary>
        public static string MongoDB_PP_Mallcoo = string.Empty;

        /// <summary>
        /// 标准版猫酷数据库[SP_Mall]
        /// </summary>
        public static string MongoDB_MP_SP_Mall = string.Empty;

        /// <summary>
        /// 活动优惠Redis链接
        /// </summary>
        public static string Promotion_Redis_Host = string.Empty;

        /// <summary>
        /// 活动优惠Redis库
        /// </summary>
        public static string Promotion_Redis_DB = string.Empty;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="dic"></param>
        public static void Init(Dictionary<string, string> dic)
        {
            if (dic.ContainsKey(nameof(MongoDB_PP_Mallcoo)))
            {
                MongoDB_PP_Mallcoo = dic[nameof(MongoDB_PP_Mallcoo)];
            }

            if (dic.ContainsKey(nameof(MongoDB_MP_SP_Mall)))
            {
                MongoDB_MP_SP_Mall = dic[nameof(MongoDB_MP_SP_Mall)];
            }

            if (dic.ContainsKey(nameof(Promotion_Redis_Host)))
            {
                Promotion_Redis_Host = dic[nameof(Promotion_Redis_Host)];
            }

            if (dic.ContainsKey(nameof(Promotion_Redis_DB)))
            {
                Promotion_Redis_DB = dic[nameof(Promotion_Redis_DB)];
            }
        }
    }
}
