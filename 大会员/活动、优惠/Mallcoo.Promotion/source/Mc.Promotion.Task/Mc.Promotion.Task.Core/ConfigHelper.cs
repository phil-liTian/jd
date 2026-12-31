using Mc.Promotion.BaseRepository;
using System.Collections.Generic;
using System.Configuration;

namespace Mc.Promotion.Task.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public static class ConfigHelper
    {
        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)].ConnectionString);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_Host), ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_Host)]);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_DB), ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_DB)]);
            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion
    }
}
