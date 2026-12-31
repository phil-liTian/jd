using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository
{
    /// <summary>
    /// 数据库链接配置类
    /// </summary>
    public class DBConfigHelp
    {
        /// <summary>
        /// 项目版数据库 
        /// </summary>
        public static string MongoDB_Mallcoo = string.Empty;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="dic"></param>
        public static void Init(Dictionary<string, string> dic)
        {
            if (dic.ContainsKey("MongoDB_Mallcoo"))
            {
                MongoDB_Mallcoo = dic["MongoDB_Mallcoo"];
            }
        }
    }
}
