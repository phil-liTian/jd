using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Park.MP.WebSite
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static int AppID = 2;//项目版商场层
        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImagePath"];
        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImgFolder"];
        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc"];
        /// <summary>
        /// 默认图片地址完整路径
        /// </summary>
        public static string DefaultSrcFullAddr = DynamicImagePath + img_folder + DefaultSrc;
        /// <summary>
        /// 默认图片地址2
        /// </summary>
        public static string DefaultSrc2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc2"];
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// 基础信息
        /// </summary>
        public static string SiteDomain_MPAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MPAuth"];
        /// <summary>
        /// 用户身份站点地址
        /// </summary>
        public static string SiteDomain_CMSAuthService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];

        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Passport"] + "Login";
        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];

        /// <summary>
        /// OpService
        /// </summary>
        public static string SiteDomain_OpService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["mallcoo_opservice"];
        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string SiteDomain_CardVoucherService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"];
        /// <summary>
        /// 卡券后台
        /// </summary>
        public static string SiteDomain_CardVoucherMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];

        /// <summary>
        /// CRM地址
        /// </summary>
        public static string SiteDomain_ClientUserMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ClientUserMP"];

        /// <summary>
        /// 环境类型（本地和测试|0，预生产|1，生产|2）
        /// </summary>
        public static string ParkMPEnvironmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];

        /// <summary>
        /// 发票中心后台订单发票地址
        /// </summary>
        public static string SiteDomain_InvoiceCenterMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_InvoiceCenterMP"];
        
        /// <summary>
        /// 发票中心服务地址
        /// </summary>
        public static string InvoiceCenterService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["InvoiceCenterService"];

        /// <summary>
        /// 券后台地址
        /// </summary>
        public static string SiteDomain_Coupon_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Coupon_MP"];

        /// <summary>        
        /// 从 es 中单次读取的最大数据量       
        /// </summary>        
        public static int OneGetMax = int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ES:OneGetMax"]);

        /// <summary>        
        /// 导出时间间隔        
        /// </summary>        
        public static string Search_Minute = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Search_Minute"];

        /// <summary>        
        /// 上传基础路径        
        /// </summary>               
        public static string Site_Upload = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Upload_Https"];

        /// <summary>        
        /// 猫酷上传文件路径完整路径       
        /// </summary>        
        public static string UploadUrl => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Upload)] + "UpLoadFiles/UpLoadFile/";

        /// <summary>        
        /// 上传文件目录的Key        
        /// </summary>        
        public static string UploadBaseKey => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(UploadBaseKey)];

        /// <summary>
        /// res
        /// </summary>
        public static string SiteDomain_Res => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(SiteDomain_Res)];

        // <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(SiteDomain_MP)];

        // <summary>
        /// PMSN后台
        /// </summary>
        public static string SiteDomain_PMSN => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(SiteDomain_PMSN)];

        // <summary>
        /// 登录站点
        /// </summary>
        public static string SiteDomain_Passport => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(SiteDomain_Passport)];

        // <summary>
        /// 支付中心后台
        /// </summary>
        public static string PayCenter_MP => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(PayCenter_MP)];
        public static string PayCenter_MP_GroupId => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(PayCenter_MP_GroupId)];

        // <summary>
        /// 用户中心后台
        /// </summary>
        public static string UserCenter_MP => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(UserCenter_MP)];
        public static string UserCenter_MP_GroupId => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(UserCenter_MP_GroupId)];

        /// <summary>
        /// BI Service
        /// </summary>
        public static string SiteDomain_BI_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(SiteDomain_BI_Service)];

        public static readonly string RabbitMQ_Connection = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["RabbitMQ:Connection"];
        public const string RabbitMq_BindCar_RouteKey = "park.bindCar";
        public const string RabbitMq_BindCar = "bindCar";
    }
}