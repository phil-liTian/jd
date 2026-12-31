using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.API.Client
{
    /// <summary>
    /// 请求地址
    /// </summary>
    public class APIUrl
    {
        #region Test

        /// <summary>
        /// Test
        /// </summary>
        internal const string Invoke = "Test/Invoke";

        #endregion

        #region AuthFile

        /// <summary>
        /// 获取认证文件
        /// </summary>
        internal const string AcquireAuthFile = "AuthFile/GetAuthFile";

        #endregion

        #region User

        /// <summary>
        /// 获取小程序身份信息
        /// </summary>
        internal const string GetWxMiniIdentity = "User/GetWxMiniIdentity";

        /// <summary>
        /// 通过wx.login和getuserinfo的opentype获取用户的相关信息（包括unionid）
        /// </summary>
        internal const string GetWxMinUserInfo = "User/GetWxMinUserInfo";

        #endregion


        #region AuthFile

        /// <summary>
        /// 查询已经发布的小程序项目列表
        /// </summary>
        internal const string GetLiteAppList = "WxMiniApp/AcquireWxMiniAppList";

        #endregion

        #region 生成小程序码

        /// <summary>
        /// 生成商场小程序码
        /// </summary>
        internal const string GetMallWxaCode = "WxMiniAppCode/GetMallWxaCode";

        /// <summary>
        /// 生成单个小程序码
        /// </summary>
        internal const string GetWxaCode = "WxMiniAppCode/GetWxaCode";

        /// <summary>
        /// 生成商场所有小程序码
        /// </summary>
        internal const string GetMallWxaCodes = "WxMiniAppCode/GetMallWxaCodes";

        /// <summary>
        /// 生成商场所有小程序码带path
        /// </summary>
        internal const string GetPathWxaCode = "WxMiniAppCode/GetPathWxaCode";

        /// <summary>
        /// 生成商场所有小程序码带path 没有次数限制
        /// </summary>
        internal const string GetPathWxaCodeUnlimit = "WxMiniAppCode/GetPathWxaCodeUnlimit";

        internal const string GetPathWxaCodeUnlimit2 = "WxMiniAppCode/GetPathWxaCodeUnlimit2";

        /// <summary>
        /// 生成小程序短码
        /// </summary>
        internal const string GetWxaShortCode = "WxMiniAppCode/GetWxaShortCode";

        /// <summary>
        /// 添加小程序短码,不生成微信二维码
        /// </summary>
        internal const string GetShortCode = "WxMiniAppCode/GetShortCode";

        /// <summary>
        /// 获取小程序短码内容
        /// </summary>
        internal const string GetWxaShortCodeOrign = "WxMiniAppCode/GetWxaShortCodeOrign";

        /// <summary>
        /// 生成Url Schema
        /// </summary>
        internal const string GenerateScheme = "WxMiniAppCode/GenerateScheme";

        /// <summary>
        /// 查询当前小程序的基本信息
        /// </summary>
        internal const string GetBasicAppMessage = "WxMiniApp/GetBasicAppMessage";

        /// <summary>
        /// 用来配置业务默认小程序
        /// </summary>
        internal const string GetDefaultCommonCode = "BusinessMiniApp/GetDefaultCommonCode";
        /// <summary>
        /// 生成小程序短码
        /// </summary>
        internal const string GetWxaShortCodeV2 = "WxMiniAppCode/GetWxaShortCodeV2";
        #endregion

        #region 内容安全检查

        internal const string ImgSecCheck = "SecCheck/ImgSecCheck";

        internal const string MsgSecCheck = "SecCheck/MsgSecCheck";

        #endregion

        #region 日志


        internal const string AddLogList = "WxMiniAppLogInfo/AddLogInfoList";

        internal const string AddBehavierList = "WxMiniAppBehavier/AddBehavierList";


        #endregion

        #region 直播

        internal const string GetPageLiveInfoList = "LiveInfo/PageList";

        internal const string GetGoodsIsLive = "LiveInfo/GoodsIsLive";

        #endregion

        #region OCR

        internal const string BusinessLicenseOcr = "Ocr/BusinessLicense";
        internal const string BankCardOcr = "Ocr/BankCard";
        internal const string IdCardOcr = "Ocr/IdCard";

        #endregion

        #region 小程序通用码

        internal const string GetCommonCode = "BusinessMiniApp/GetCommonCode";
        internal const string SetBusinessDefaultApp = "BusinessMiniApp/SetBusinessDefaultApp";
        internal const string GetBusinessDefaultApp = "BusinessMiniApp/GetBusinessDefaultApp";

        #endregion


        #region 发布系统
        
        public const string GetTemplateList = "publish/GetTemplateList";
        public const string PluginList = "publish/PluginList";
        public const string GetDraftList = "publish/GetDraftList";
        public const string AddDraftToTemplate = "publish/AddDraftToTemplate";

        #endregion

        #region 京东小程序
        /// <summary>
        /// 获取手机号
        /// </summary>
        internal const string GetJdMiniMobile = "User/GetJdMiniMobile";
        #endregion
    }
}
