using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Mall.Enum
{
    /// <summary>
    /// 缓存的key值前缀
    /// </summary>
    public sealed class CacheKey
    {
        /// <summary>
        /// 用户注册验证
        /// </summary>
        public const string MallcooVCode = "MC_VCode_";

        /// <summary>
        /// 用户找回密码
        /// </summary>
        public const string MallcooFindPwd = "MC_FindPwd_";

        /// <summary>
        /// 用户修改手机
        /// </summary>
        public const string MallcooUpdateMobile = "MC_UpdateMobile_";

        /// <summary>
        /// 用户登录
        /// </summary>
        public const string MallcooLogin = "MC_Login_";

        /// <summary>
        /// 多次输入密码错误
        /// </summary>
        public const string MutiPwdError = "MC_MutiPwdError_";

        /// <summary>
        /// 活动平台短信验证
        /// </summary>
        public const string ActivitySpace = "MC_ActivitySpace_";

        /// <summary>
        /// 用户简单实体
        /// </summary>
        public const string UserCompact = "MC_UserCompact_";

        /// <summary>
        /// 商户简单实体
        /// </summary>
        public const string ShopCompact = "MC_ShopCompact_";

        /// <summary>
        /// 商场简单实体
        /// </summary>
        public const string MallCompact = "MC_MallCompact_";

        /// <summary>
        /// 用户Token废弃不用,具体使用参照UserToken
        /// </summary>
        [Obsolete("用户Token废弃不用,具体使用参照UserToken")]
        public const string OAuthToken = "MC_OAuthToken_";

        /// <summary>
        /// 用户Token
        /// </summary>
        public const string UserToken = "MC_UserToken_";
        /// <summary>
        /// CMSUserToken
        /// </summary>
        public const string CMSUserToken = "MC_CMSUserToken";

        /// <summary>
        /// 用户授权时间
        /// </summary>
        public const string AuthorizationTime = "MC_UserAuthorizationTime_";

        /// <summary>
        /// 座位信息
        /// </summary>
        public const string RestaurantSitInfo = "MC_RestaurantSitInfo_";

        /// <summary>
        /// 日常座位情况
        /// </summary>
        public const string RestaurantDaily = "MC_RestaurantDaily_";

        /// <summary>
        /// 电影
        /// </summary>
        public const string Movie = "MC_Movie_Entity";

        /// <summary>
        /// 电影编码
        /// </summary>
        public const string MovieNum = "MC_Movie_Num";

        /// <summary>
        /// 院线
        /// </summary>
        public const string Cinema = "MC_Cinema_";

        /// <summary>
        /// 院线影厅
        /// </summary>
        public const string CinemaHall = "MC_Cinema_Hall";

        /// <summary>
        /// 院线放映场次
        /// </summary>
        public const string CinemaPlays = "MC_Cinema_Plays";

        /// <summary>
        /// 院线会员卡
        /// </summary>
        public const string CinemaCard = "MC_Cinema_Card";

        /// <summary>
        /// 用户Token
        /// </summary>
        public const string APIToken = "MC_APIToken_";

        /// <summary>
        /// 提醒
        /// </summary>
        public const string RemindOrder = "MC_RemindOrder_";

        /// <summary>
        /// 搜索错误提醒
        /// </summary>
        public const string RemindSearch = "MC_Search_";

        /// <summary>
        /// 版本
        /// </summary>
        public const string Version = "MC_Version_";

        /// <summary>
        /// 版本历史
        /// </summary>
        public const string Version_History = "MC_Version_History_";

        /// <summary>
        /// 团购
        /// </summary>
        public const string Groupon = "MC_Groupon_";

        /// <summary>
        /// 路由验证
        /// </summary>
        public const string Portal = "MC_Portal_";

        /// <summary>
        /// 密码多次不一致
        /// </summary>
        public const string PasswordMultiNotMatch = "MC_PasswordMultiNotMatch_";

        /// <summary>
        /// 民生百货预付卡验证码
        /// </summary>
        public const string MsbhPrepaidCardVCode = "MC_MsbhPrepaidCardVCode_";

        /// <summary>
        /// 密钥实体
        /// </summary>
        public const string SecretKey = "MC_SecretKey_";

        /// <summary>
        /// 拍照积分次数
        /// </summary>
        public const string PhotoIntegration = "MC_PhotoIntegration";

        /// <summary>
        /// 验证码校验次数
        /// </summary>
        public const string VCodeCheckTimes = "MC_VCodeCheckTimes";

        /// <summary>
        /// 券码
        /// </summary>
        public const string CouponVCode = "MC_CouponVCode_";

        /// <summary>
        /// 订单提交次数
        /// </summary>
        public const string OrderSubmitTimes = "MC_OrderSubmitTimes";

        /// <summary>
        /// 扫码次数
        /// </summary>
        public const string ScanQrCodeTimes = "MC_ScanQrCodeTimes_";

        /// <summary>
        /// 会员卡刷新频率
        /// </summary>
        public const string MallCardRefreshFrequency = "MC_MallCardRefreshFrequency";

        /// <summary>
        /// 短信验证码发送频率
        /// </summary>
        public const string MallVCodeSendFrequency = "MC_MallVCodeSendFrequency";

        /// <summary>
        /// 短信验证码校验
        /// </summary>
        public const string SMSVerify = "MC_SMSVerify_";

        /// <summary>
        /// 活动
        /// </summary>
        public const string PromotionDetail = "MC_Promotion_Detail";
    }
}
