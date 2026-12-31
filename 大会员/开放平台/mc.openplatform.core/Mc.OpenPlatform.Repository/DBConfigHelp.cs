using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Repository
{
    /// <summary>
    /// 数据库链接配置类 
    /// </summary>
    public class DBConfigHelp
    {
        /// <summary>
        /// 开放平台数据库名称
        /// </summary>
        public static readonly string DBName_OpenPlatform = "OpenPlatform";

        /// <summary>
        /// 开放平台大数据数据库名称
        /// </summary>
        public static readonly string DBName_OpenPlatform_Ext = "OpenPlatform_Ext";

        /// <summary>
        /// 标准版猫酷主库数据库名称
        /// </summary>
        public static readonly string DBName_SPMall = "SP_Mall";

        /// <summary>
        /// 开放平台数据库[OpenPlatform]
        /// </summary>
        public static string MongoDB_MP_OpenPlatform = string.Empty;

        /// <summary>
        /// 开放平台数据库[OpenPlatform_Ext]
        /// </summary>
        public static string MongoDB_MP_OpenPlatform_Ext = string.Empty;

        /// <summary>
        /// 开放平台数据库日志[MongoDB_MP_OpenPlatform_Log]
        /// </summary>
        public static string MongoDB_MP_OpenPlatform_Log = string.Empty;

        /// <summary>
        /// 标准版猫酷数据库[SP_Mall]
        /// </summary>
        public static string MongoDB_MP_SP_Mall = string.Empty;

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init(Dictionary<string, string> dic)
        {
            if (dic.ContainsKey(nameof(MongoDB_MP_OpenPlatform)))
            {
                MongoDB_MP_OpenPlatform = dic[nameof(MongoDB_MP_OpenPlatform)];
            }

            if (dic.ContainsKey(nameof(MongoDB_MP_OpenPlatform_Ext)))
            {
                MongoDB_MP_OpenPlatform_Ext = dic[nameof(MongoDB_MP_OpenPlatform_Ext)];
            }

            if (dic.ContainsKey(nameof(MongoDB_MP_OpenPlatform_Log)))
            {
                MongoDB_MP_OpenPlatform_Log = dic[nameof(MongoDB_MP_OpenPlatform_Log)];
            }

            if (dic.ContainsKey(nameof(MongoDB_MP_SP_Mall)))
            {
                MongoDB_MP_SP_Mall = dic[nameof(MongoDB_MP_SP_Mall)];
            }
        }
    }
}
