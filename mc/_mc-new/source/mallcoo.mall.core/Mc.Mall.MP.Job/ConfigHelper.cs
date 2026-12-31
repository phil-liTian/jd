using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Task.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class ConfigHelper
    {
        #region 初始化
        /// <summary>
        /// 环境
        /// </summary>
        public static int EnvironmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"].Trim());
        /// <summary>
        /// 回调生成临时二维码时间间隔
        /// </summary>
        public static double CallGenerateCodeTime = Convert.ToDouble(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CallGenerateCodeTime"].Trim());

        /// <summary>
        /// 生成临时二维码时间间隔
        /// </summary>
        public static double GenerateCodePDFTime = Convert.ToDouble(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["GenerateCodePDFTime"].Trim());

        /// <summary>
        /// OPService的接口服务
        /// </summary>
        public static string Service_OPService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_OPService"].Trim();

        /// <summary>
        /// 异常结束生成二维码重启时间间隔秒
        /// </summary>
        public static int GenerateCodeRestartTime = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["GenerateCodeRestartTime"].Trim());

        /// <summary>
        /// 下载PDF的目录
        /// </summary>
        public static string ExportPDFPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory ,"files");
        /// <summary>
        /// 下载PDF的目录
        /// </summary>
        public static string Site_Upload = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Upload"].Trim();

        /// <summary>
        /// upload3地址
        /// </summary>
        public static string Site_Upload3 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Upload3"].Trim();

        /// <summary>
        /// 导出数据存放地址
        /// </summary>
        public static string ExportPath =Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "DeliveryPoint/");

        /// <summary>
        /// 卡券后台地址
        /// </summary>
        public static string Site_Coupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Coupon)];

        /// <summary>
        /// 生成PDF的模版目录
        /// </summary>
        public static string PDFTempPath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["PDFTempPath"].Trim();

        /// <summary>
        /// 导出数据最大数量
        /// </summary>
        public static int MaxExportCount = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MaxExportCount"].Trim());

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public static int SingleQueryCount = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SingleQueryCount"].Trim());

        /// <summary>
        /// 腾讯地图接口key
        /// </summary>
        public static string TengXunMapKey = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TengXunMapKey"].Trim();

        /// <summary>
        /// 腾讯地图接口SecretKey密钥
        /// </summary>
        public static string TengXunMapSecretKey = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TengXunMapSecretKey"].Trim();

        /// <summary>
        /// 腾讯地图域名
        /// </summary>
        public static string TengXunMapRealmName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TengXunMapRealmName"].Trim();

        /// <summary>
        /// 腾讯地图接口路径
        /// </summary>
        public static string TengXunMapWebServiceAPIPath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TengXunMapWebServiceAPIPath"].Trim();

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {

        }

        #endregion
    }
}
