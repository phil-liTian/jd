using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// web.config
    /// </summary>
    public class BusinessConfig
    {
        #region 公共商品虚拟商户信息
        /// <summary>
        /// 公共商品虚拟商户信息-商户ID
        /// </summary>
        public static readonly long VirtulShopID = long.Parse(ConfigurationManager.AppSettings[nameof(VirtulShopID)]);
        /// <summary>
        /// 公共商品虚拟商户信息-商户名称， 使用公共方法获取
        /// </summary>
        public static readonly string VirtulShopName = ConfigurationManager.AppSettings[nameof(VirtulShopName)];
        #endregion

        #region 猫酷在京东速配中的青龙业主号

        public static readonly string VendorCode = ConfigurationManager.AppSettings[nameof(VendorCode)];

        public static readonly string VendorName = ConfigurationManager.AppSettings[nameof(VendorName)];

        #endregion

        #region 电商shopping.service 签名key
        public static readonly string ShoppingMallService_Secret = ConfigurationManager.AppSettings[nameof(ShoppingMallService_Secret)];
        #endregion

        #region Excel上传专用配置项

        /// <summary>
        /// 猫酷上传文件路径完整路径
        /// </summary>
        //public static readonly string UploadUrl = ConfigurationManager.AppSettings[nameof(Site_Upload)] + "UpLoadFiles/UpLoadFile/";
        public static readonly string UploadUrl = System.Configuration.ConfigurationManager.AppSettings["Site_Upload"];

        /// <summary>
        /// 文件服务器的目录Key
        /// </summary>
        public static string UploadBaseKey => System.Configuration.ConfigurationManager.AppSettings[nameof(UploadBaseKey)];

        /// <summary>
        /// 每次导出数据到Excel的数量限制
        /// </summary>
        public static int Export_MaxCount => int.Parse(System.Configuration.ConfigurationManager.AppSettings[nameof(Export_MaxCount)]);

        #endregion

        /// <summary>
        /// 积分商城C端域名
        /// </summary>
        public static string SiteDoamin_Shopping_M = System.Configuration.ConfigurationManager.AppSettings[nameof(SiteDoamin_Shopping_M)];

        /// <summary>
        /// 积分商城 对外接口
        /// </summary>
        public static string Shopping_OpenService = System.Configuration.ConfigurationManager.AppSettings[nameof(Shopping_OpenService)];
    }
}
