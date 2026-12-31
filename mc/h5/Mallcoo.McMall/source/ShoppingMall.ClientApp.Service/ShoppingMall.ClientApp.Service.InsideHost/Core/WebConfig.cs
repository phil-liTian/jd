using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.ClientApp.Service.InsideHost.Core
{
    public static class WebConfig
    {
        #region WebConfig配置字段

        /// <summary>
        /// UniqueCode服务
        /// </summary>
        public static readonly string SiteDomain_UniqueCodeService = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_UniqueCodeService"];

        /// <summary>
        /// 项目版数据库
        /// </summary>
        public static string MongoDB_Mallcoo = string.Empty;

        public static string Service_User = System.Configuration.ConfigurationManager.AppSettings["Service_User"];

        #endregion


        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            MongoDB_Mallcoo = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mallcoo"].ConnectionString;

            ConfigItem.Add(nameof(MongoDB_Mallcoo), MongoDB_Mallcoo);

            DBConfigHelp.Init(ConfigItem);
        }
    }
}