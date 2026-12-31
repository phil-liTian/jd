using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Mc.Tuan.Job.ExportProviders
{
    public struct ExportConst
    {
        /// <summary>
        /// 每次取数据限制条件
        /// </summary>
        public const int Limit = 60000;

        public static string TempPath = ConfigurationManager.AppSettings["ExportTemp"];
        public static string SavePath = ConfigurationManager.AppSettings["ExportDownLoad"];


        /// <summary>
        /// Upload URL
        /// </summary>
        public static string Site_Upload = ConfigurationManager.AppSettings["Site_Upload"];


        #region 错误信息
        /// <summary>
        /// 查询条件错误
        /// </summary>
        public const string ArgumentNull = "查询条件错误:{0}";
        /// <summary>
        /// 当前查询条件无数据
        /// </summary>
        public const string ArgumentNoData = "当前条件无数据";

        #endregion
    }
}
