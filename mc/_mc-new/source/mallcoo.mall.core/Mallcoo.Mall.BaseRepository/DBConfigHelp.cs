using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.BaseRepository
{
    /// <summary>
    /// 数据库链接配置类
    /// </summary>
    public class DBConfigHelp
    {
        /// <summary>
        /// 标准版猫酷数据库[SP_Mall]
        /// </summary>
        public static string MongoDB_MP_SP_Mall = string.Empty;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="dic"></param>
        public static void Init(Dictionary<string, string> dic)
        {
            if (dic.ContainsKey(nameof(MongoDB_MP_SP_Mall)))
            {
                MongoDB_MP_SP_Mall = dic[nameof(MongoDB_MP_SP_Mall)];
            }
        }
    }
}
