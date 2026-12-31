package com.jd.mallcoo.mp.pojo.entity;

/**
 * 缓存的key值前缀
 */
public final class CacheKey {

    /**
     * 用户注册验证
     */
    public static final String MallcooVCode = "MC_VCode_";

    /**
     * 用户找回密码
     */
    public static final String MallcooFindPwd = "MC_FindPwd_";

    /**
     * 用户修改手机
     */
    public static final String MallcooUpdateMobile = "MC_UpdateMobile_";

    /**
     * 用户登录
     */
    public static final String MallcooLogin = "MC_Login_";

    /**
     * 多次输入密码错误
     */
    public static final String MutiPwdError = "MC_MutiPwdError_";

    /**
     * 活动平台短信验证
     */
    public static final String ActivitySpace = "MC_ActivitySpace_";

    /**
     * 用户简单实体
     */
    public static final String UserCompact = "MC_UserCompact_";

    /**
     * 商户简单实体
     */
    public static final String ShopCompact = "MC_ShopCompact_";

    /**
     * 商场简单实体
     */
    public static final String MallCompact = "MC_MallCompact_";

    /**
     * 用户Token
     */
    public static final String UserToken = "MC_UserToken_";

    /**
     * CMSUserToken
     */
    public static final String CMSUserToken = "MC_CMSUserToken";

    /**
     * 用户授权时间
     */
    public static final String AuthorizationTime = "MC_UserAuthorizationTime_";

    /**
     * 座位信息
     */
    public static final String RestaurantSitInfo = "MC_RestaurantSitInfo_";

    /**
     * 日常座位情况
     */
    public static final String RestaurantDaily = "MC_RestaurantDaily_";

    /**
     * 电影
     */
    public static final String Movie = "MC_Movie_Entity";

    /**
     * 电影编码
     */
    public static final String MovieNum = "MC_Movie_Num";

    /**
     * 院线
     */
    public static final String Cinema = "MC_Cinema_";

    /**
     * 院线影厅
     */
    public static final String CinemaHall = "MC_Cinema_Hall";

    /**
     * 院线放映场次
     */
    public static final String CinemaPlays = "MC_Cinema_Plays";

    /**
     * 院线会员卡
     */
    public static final String CinemaCard = "MC_Cinema_Card";

    /**
     * 用户Token
     */
    public static final String APIToken = "MC_APIToken_";

    /**
     * 提醒
     */
    public static final String RemindOrder = "MC_RemindOrder_";

    /**
     * 搜索错误提醒
     */
    public static final String RemindSearch = "MC_Search_";

    /**
     * 版本
     */
    public static final String Version = "MC_Version_";

    /**
     * 版本历史
     */
    public static final String Version_History = "MC_Version_History_";

    /**
     * 团购
     */
    public static final String Groupon = "MC_Groupon_";

    /**
     * 路由验证
     */
    public static final String Portal = "MC_Portal_";

    /**
     * 密码多次不一致
     */
    public static final String PasswordMultiNotMatch = "MC_PasswordMultiNotMatch_";

    /**
     * 民生百货预付卡验证码
     */
    public static final String MsbhPrepaidCardVCode = "MC_MsbhPrepaidCardVCode_";

    /**
     * 密钥实体
     */
    public static final String SecretKey = "MC_SecretKey_";

    /**
     * 拍照积分次数
     */
    public static final String PhotoIntegration = "MC_PhotoIntegration";

    /**
     * 验证码校验次数
     */
    public static final String VCodeCheckTimes = "MC_VCodeCheckTimes";

    /**
     * 券码
     */
    public static final String CouponVCode = "MC_CouponVCode_";

    /**
     * 订单提交次数
     */
    public static final String OrderSubmitTimes = "MC_OrderSubmitTimes";

    /**
     * 扫码次数
     */
    public static final String ScanQrCodeTimes = "MC_ScanQrCodeTimes_";

    /**
     * 会员卡刷新频率
     */
    public static final String MallCardRefreshFrequency = "MC_MallCardRefreshFrequency";

    /**
     * 短信验证码发送频率
     */
    public static final String MallVCodeSendFrequency = "MC_MallVCodeSendFrequency";

    /**
     * 短信验证码校验
     */
    public static final String SMSVerify = "MC_SMSVerify_";

    /**
     * 活动
     */
    public static final String PromotionDetail = "MC_Promotion_Detail";

    private CacheKey() {
        // 私有构造函数，防止实例化
    }
}
