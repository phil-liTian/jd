package com.jd.mallcoo.mp.mp.core.config;

import jakarta.annotation.PostConstruct;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.util.Map;

/**
 * Web 配置工具类
 * 对应 .NET: Mc.Mall.MP.WebSite/WebConfig.cs
 *
 * <p>采用静态实例持有者（Static-Instance-Holder）注入方案：Spring 容器实例化本 Bean 后，
 * 在 {@link #init()} 中将实例赋给静态字段 {@link #instance}，外部通过静态 getter
 * {@code WebConfig.getXxx()} 访问，等价 .NET 的静态属性访问方式。
 *
 * <p>所有运行时值来自外部配置中心（Nacos/Apollo），key 空默认 {@code :} 保证缺失时不报错。
 *
 * <p>注：以下 .NET 成员由独立配置类持有，本类不重复：
 * <ul>
 *   <li>{@code TaobaoIsvAppID}/{@code TaobaoIsvAppID_Sand}/{@code IsTaobaoSand} → {@link TaobaoConfig}</li>
 *   <li>{@code MeituanIsvAppKey} → {@link MeituanConfig}</li>
 *   <li>{@code PageJsonSettings}/{@code PageJsonSettingsV2} → {@link PageJsonSettingsProperties}</li>
 * </ul>
 */
@Component
public class WebConfig {

    // ==================== 编译期常量（对应 .NET WebConfig.cs） ====================

    /** 系统ID（对应 .NET L14） */
    public static final String SystemID = "mc-mall-mp";

    /** 系统名称（对应 .NET L15） */
    public static final String SystemName = "MP后台";

    /** 运营商平台 AppID（对应 .NET L83） */
    public static final int AppID = 4;

    /** 优惠核心场景ID（对应 .NET L514，SceneType.Preferential） */
    public static final String Commpage_SceneID = "101";

    /** 优惠核心业务类型[优惠]（对应 .NET L518，BusiType.Discount） */
    public static final String Commpage_BusiType = "4";

    /** 优惠核心业务类型[活动]（对应 .NET L522，BusiType.Activity） */
    public static final String Commpage_BusiType_Activity = "5";

    /** 查询时间分钟数（对应 .NET L470） */
    public static final String Search_Minute = "5";

    /** 加载地址（对应 .NET L127 loadUrl = string.Empty） */
    public static final String loadUrl = "";

    // ==================== 运行时配置（@Value） ====================

    // ---------- 环境 ----------

    /** 配置环境（对应 .NET EnvironmentType，key=EnvironmentType） */
    @Value("${environment.type:}")
    private String environmentType;

    // ---------- 站点域名 ----------

    /** 当前站点地址（对应 .NET SiteDomain_Current） */
    @Value("${site.domain.current:}")
    private String siteDomainCurrent;

    /** 轻应用站点-我的（对应 .NET SiteDomain_UserCenter） */
    @Value("${site.domain.user-center:}")
    private String siteDomainUserCenter;

    /** 轻应用站点-停车场（对应 .NET SiteDomain_Park） */
    @Value("${site.domain.park:}")
    private String siteDomainPark;

    /** 标准版轻应用站点（对应 .NET SiteDomain_SPLapp） */
    @Value("${site.domain.splapp:}")
    private String siteDomainSPLapp;

    /** 轻应用站点-团购（对应 .NET SiteDomain_SPLappTuan） */
    @Value("${site.domain.splapp.tuan:}")
    private String siteDomainSPLappTuan;

    /** 轻应用站点-电影（对应 .NET SiteDomain_SPLappMovie） */
    @Value("${site.domain.splapp.movie:}")
    private String siteDomainSPLappMovie;

    /** 轻应用站点-标准版抽奖（对应 .NET SiteDomain_SPLuckDraw，key 为 SiteDomain_SPLappLuckDraw） */
    @Value("${site.domain.spluckdraw:}")
    private String siteDomainSPLuckDraw;

    /** 轻应用站点-内容管理（对应 .NET SiteDomain_LappContent） */
    @Value("${site.domain.lapp.content:}")
    private String siteDomainLappContent;

    /** CRM 地址（对应 .NET SiteDomain_ClientUserMP） */
    @Value("${site.domain.clientusermp:}")
    private String siteDomainClientUserMP;

    /** 资源站点域名（对应 .NET SiteDomain_Res） */
    @Value("${site.domain.res:}")
    private String siteDomainRes;

    /** MP 站点域名（对应 .NET SiteDomain_MP） */
    @Value("${site.domain.mp:}")
    private String siteDomainMP;

    /** MP 授权站点域名（对应 .NET SiteDomain_MPAuth） */
    @Value("${site.domain.mpauth:}")
    private String siteDomainMPAuth;

    /** 标准版轻应用-惠站点（对应 .NET SiteDomain_SPLappHui） */
    @Value("${site.domain.splapp.hui:}")
    private String siteDomainSPLappHui;

    /** 激励站点域名（对应 .NET SiteDomain_Incentive） */
    @Value("${site.domain.incentive:}")
    private String siteDomainIncentive;

    /** 开放平台站点域名（对应 .NET SiteDomain_OpenPlatform） */
    @Value("${site.domain.openplatform:}")
    private String siteDomainOpenPlatform;

    /** CMS 授权服务站点域名（对应 .NET SiteDomain_CMSAuthService） */
    @Value("${site.domain.cmsauthservice:}")
    private String siteDomainCMSAuthService;

    /** 登录/通行证站点域名（对应 .NET SiteDomain_Login，key=SiteDomain_Passport） */
    @Value("${site.domain.passport:}")
    private String siteDomainLogin;

    /** ClientUser 服务站点域名（对应 .NET SiteDomain_ClientUserService） */
    @Value("${site.domain.clientuserservice:}")
    private String siteDomainClientUserService;

    /** 运营服务站点域名（对应 .NET SiteDomain_OpService，key=mallcoo_opservice） */
    @Value("${mallcoo.opservice:}")
    private String siteDomainOpService;

    /** 淘宝代理服务站点域名（对应 .NET SiteDomain_TaobaoProxyService） */
    @Value("${site.domain.taobaoproxyservice:}")
    private String siteDomainTaobaoProxyService;

    /** 卡券服务站点域名（对应 .NET SiteDomain_CardVoucherService） */
    @Value("${site.domain.cardvoucherservice:}")
    private String siteDomainCardVoucherService;

    /** 卡券服务 v2 站点域名（对应 .NET SiteDomain_CardVoucherService_v2） */
    @Value("${site.domain.cardvoucherservice.v2:}")
    private String siteDomainCardVoucherServiceV2;

    /** 卡券 MP 站点域名（对应 .NET SiteDomain_CardVoucherMP） */
    @Value("${site.domain.cardvouchermp:}")
    private String siteDomainCardVoucherMP;

    /** 外部券站点域名（对应 .NET SiteDomain_Ext_Coupon） */
    @Value("${site.domain.ext.coupon:}")
    private String siteDomainExtCoupon;

    /** CMS 新媒体站点域名（对应 .NET SiteDomain_CMS_XMB） */
    @Value("${site.domain.cms.xmb:}")
    private String siteDomainCMSXMB;

    /** 团购站点域名（对应 .NET SiteDomain_Tuan） */
    @Value("${site.domain.tuan:}")
    private String siteDomainTuan;

    /** 抽奖站点域名（对应 .NET SiteDomain_Lottery） */
    @Value("${site.domain.lottery:}")
    private String siteDomainLottery;

    /** 抽奖服务站点域名（对应 .NET SiteDomain_LotteryService） */
    @Value("${site.domain.lotteryservice:}")
    private String siteDomainLotteryService;

    /** 趣玩服务站点域名（对应 .NET SiteDomain_FunService） */
    @Value("${site.domain.funservice:}")
    private String siteDomainFunService;

    /** PMSN 站点域名（对应 .NET SiteDomain_PMSN） */
    @Value("${site.domain.pmsn:}")
    private String siteDomainPMSN;

    /** 商场服务站点域名（对应 .NET SiteDomain_MallService） */
    @Value("${site.domain.mallservice:}")
    private String siteDomainMallService;

    /** 内容 API 站点域名（对应 .NET SiteDomain_ContentAPI） */
    @Value("${site.domain.contentapi:}")
    private String siteDomainContentAPI;

    /** 内容 MP 站点域名（对应 .NET SiteDomain_ContentMP） */
    @Value("${site.domain.contentmp:}")
    private String siteDomainContentMP;

    /** 服务市场站点域名（对应 .NET SiteDomain_ServiceMarket） */
    @Value("${site.domain.servicemarket:}")
    private String siteDomainServiceMarket;

    /** 美团服务站点域名（对应 .NET SiteDomain_MeiTuanService） */
    @Value("${site.domain.meituanservice:}")
    private String siteDomainMeiTuanService;

    /** 餐饮站点域名（对应 .NET SiteDomain_Catering） */
    @Value("${site.domain.catering:}")
    private String siteDomainCatering;

    /** 餐饮 API 站点域名（对应 .NET SiteDomain_Catering_API） */
    @Value("${site.domain.catering.api:}")
    private String siteDomainCateringAPI;

    /** 客服站点域名（对应 .NET SiteDomain_CustomService） */
    @Value("${site.domain.customservice:}")
    private String siteDomainCustomService;

    /** BI 服务站点域名（对应 .NET SiteDomain_BIService） */
    @Value("${site.domain.biservice:}")
    private String siteDomainBIService;

    /** OSS 站点域名（对应 .NET SiteDomain_OSS） */
    @Value("${site.domain.oss:}")
    private String siteDomainOSS;

    // ---------- 服务地址 ----------

    /** User MP 域名（对应 .NET User_Mp_Domain） */
    @Value("${user.mp.domain:}")
    private String userMpDomain;

    /** Mallcoo API 地址（对应 .NET Mallcoo_API，key=mallcoo_api） */
    @Value("${mallcoo.api:}")
    private String mallcooApi;

    /** 抽奖地址（对应 .NET Lottery） */
    @Value("${lottery:}")
    private String lottery;

    /** 消息中心服务地址（对应 .NET Service_MessageCenter） */
    @Value("${service.messagecenter:}")
    private String serviceMessageCenter;

    /** 消息中心服务地址2（对应 .NET Service_MessageCenter2） */
    @Value("${service.messagecenter2:}")
    private String serviceMessageCenter2;

    /** 服务市场服务地址（对应 .NET Service_ServiceMarket） */
    @Value("${service.servicemarket:}")
    private String serviceServiceMarket;

    /** VIP 服务地址（对应 .NET Service_VIP） */
    @Value("${service.vip:}")
    private String serviceVIP;

    /** MP VIP 地址（对应 .NET MP_VIP） */
    @Value("${mp.vip:}")
    private String mpVIP;

    /** 美团外卖点餐地址（对应 .NET MWEE_OrderDishes） */
    @Value("${mwee.orderdishes:}")
    private String mweeOrderDishes;

    /** 第三方券服务地址（对应 .NET Couponthird_Service） */
    @Value("${couponthird.service:}")
    private String couponthirdService;

    /** 轻应用服务地址（对应 .NET Liteapp_Service） */
    @Value("${liteapp.service:}")
    private String liteappService;

    /** 支付服务地址（对应 .NET Service_Pay） */
    @Value("${service.pay:}")
    private String servicePay;

    /** 礼品 API 地址（对应 .NET Gift_Api） */
    @Value("${gift.api:}")
    private String giftApi;

    /** 购物中心服务地址（对应 .NET ShoppingMall_Service） */
    @Value("${shoppingmall.service:}")
    private String shoppingMallService;

    /** 品牌服务地址（对应 .NET Brand_Service） */
    @Value("${brand.service:}")
    private String brandService;

    /** 购物服务地址（对应 .NET Shopping_Service） */
    @Value("${shopping.service:}")
    private String shoppingService;

    /** 首页 API 地址（对应 .NET Site_API_Home） */
    @Value("${site.api.home:}")
    private String siteAPIHome;

    /** 小程序 URL（对应 .NET Site_AppletsUrl） */
    @Value("${site.appletsurl:}")
    private String siteAppletsUrl;

    /** 优惠核心页面地址（对应 .NET Site_Commpage） */
    @Value("${site.commpage:}")
    private String siteCommpage;

    /** 停车优惠服务地址（对应 .NET ParkDiscount_Service） */
    @Value("${parkdiscount.service:}")
    private String parkDiscountService;

    /** PMS 服务地址（对应 .NET PMS_Service，.NET 中为 internal） */
    @Value("${pms.service:}")
    private String pmsService;

    /** 停车折扣地址（对应 .NET Park_Discount） */
    @Value("${park.discount:}")
    private String parkDiscount;

    /** PQR 跳转地址（对应 .NET PQRTransferUrl），默认测试环境地址 */
    @Value("${pqr.transfer.url:https://mp-base.mallcoo.net/a/home/%d/ChannelStats/index?mid=%d&cid=%d}")
    private String pqrTransferUrl;

    // ---------- 鉴权 / 支付宝 ----------

    /** 鉴权域名（对应 .NET AuthDomain） */
    @Value("${auth.domain:}")
    private String authDomain;

    /** 支付宝 App 授权 URL（对应 .NET AlipayAppAuthorizationUrl） */
    @Value("${alipay.app.authorization.url:}")
    private String alipayAppAuthorizationUrl;

    /** 支付宝 App 授权 URL2（对应 .NET AlipayAppAuthorizationUrl2） */
    @Value("${alipay.app.authorization.url2:}")
    private String alipayAppAuthorizationUrl2;

    /** 支付宝小程序授权 URL（对应 .NET AlipayMiniAuthorizationUrl） */
    @Value("${alipay.mini.authorization.url:}")
    private String alipayMiniAuthorizationUrl;

    // ---------- 动态图片 ----------

    /** 默认图片地址（对应 .NET DefaultSrc，简化为单 key；.NET 原始 key=DynamicDefaultSrc） */
    @Value("${site.default.src:}")
    private String defaultSrc;

    /** 动态图片路径（对应 .NET DynamicImagePath） */
    @Value("${dynamic.image.path:}")
    private String dynamicImagePath;

    /** 动态图片文件夹（对应 .NET DynamicImgFolder / img_folder，二者读取同一 key） */
    @Value("${dynamic.img.folder:}")
    private String dynamicImgFolder;

    /** 动态默认图片（对应 .NET DefaultSrc，key=DynamicDefaultSrc） */
    @Value("${dynamic.default.src:}")
    private String dynamicDefaultSrc;

    /** 动态默认图片2（对应 .NET DefaultSrc2，key=DynamicDefaultSrc2） */
    @Value("${dynamic.default.src2:}")
    private String dynamicDefaultSrc2;

    // ---------- 上传 / OSS ----------

    /** 上传基础路径（对应 .NET Site_Upload，key=UploadBasePath） */
    @Value("${upload.base.path:}")
    private String siteUpload;

    /** OSS URL（对应 .NET Site_Oss，key=OssUrl） */
    @Value("${oss.url:}")
    private String siteOss;

    /** 上传文件 OSS（对应 .NET UploadFile_OSS） */
    @Value("${upload.file.oss:}")
    private String uploadFileOSS;

    /** 下载地址 OSS（对应 .NET DownloadUrl_OSS） */
    @Value("${download.url.oss:}")
    private String downloadUrlOSS;

    // ---------- 中间件 ----------

    /** RabbitMQ 连接串（对应 .NET RabbitMq_Connection_String） */
    @Value("${rabbitmq.connection.string:}")
    private String rabbitMqConnectionString;

    /** 链路日志 Kafka Broker（对应 .NET TracingLogKafkaBroker） */
    @Value("${tracing.log.kafka.broker:}")
    private String tracingLogKafkaBroker;

    /** 微信二维码请求次数（对应 .NET WxQrRequestCount，int） */
    @Value("${wx.qr.request.count:0}")
    private int wxQrRequestCount;

    // ==================== 静态实例持有者 ====================

    private static WebConfig instance;

    /** 环境类型静态副本，供 {@link #getEnvironmentDomainFlag()} / {@link #getIndexDataDic()} 在无实例上下文时使用 */
    private static String environmentTypeStatic;

    @PostConstruct
    public void init() {
        instance = this;
        environmentTypeStatic = environmentType;
    }

    public static WebConfig getInstance() {
        return instance;
    }

    // ==================== 静态 getter（委托 instance） ====================

    // ---------- 环境 ----------

    /**
     * 获取配置环境类型
     * @return 环境类型（1=预览，2=正式，其它=测试）
     */
    public static String getEnvironmentType() {
        return getInstance().environmentType;
    }

    /**
     * 获取环境域名标识
     * 测试 -t，预览发布 -p，正式空字符串
     * @return 环境标识
     */
    public static String getEnvironmentDomainFlag() {
        String flag = "-t";
        if ("1".equals(environmentTypeStatic)) {
            flag = "-p";
        } else if ("2".equals(environmentTypeStatic)) {
            flag = "";
        }
        return flag;
    }

    /**
     * 首页数据增长分组字典（对应 .NET IndexDataDic）。
     * 预览(1)/正式(2) 返回正式分组，其它返回测试分组。
     * @return 不可变分组字典
     */
    public static Map<String, String> getIndexDataDic() {
        if ("1".equals(environmentTypeStatic) || "2".equals(environmentTypeStatic)) {
            return INDEX_DATA_PROD;
        }
        return INDEX_DATA_TEST;
    }

    // ---------- 站点域名 ----------

    /** 获取当前站点地址 */
    public static String getSiteDomainCurrent() {
        return getInstance().siteDomainCurrent;
    }

    /** 获取用户中心站点域名 */
    public static String getSiteDomainUserCenter() {
        return getInstance().siteDomainUserCenter;
    }

    /** 获取停车站点域名 */
    public static String getSiteDomainPark() {
        return getInstance().siteDomainPark;
    }

    /** 获取标准版轻应用站点域名 */
    public static String getSiteDomainSPLapp() {
        return getInstance().siteDomainSPLapp;
    }

    /** 获取团购站点域名 */
    public static String getSiteDomainSPLappTuan() {
        return getInstance().siteDomainSPLappTuan;
    }

    /** 获取电影站点域名 */
    public static String getSiteDomainSPLappMovie() {
        return getInstance().siteDomainSPLappMovie;
    }

    /** 获取标准版抽奖站点域名 */
    public static String getSiteDomainSPLuckDraw() {
        return getInstance().siteDomainSPLuckDraw;
    }

    /** 获取内容管理站点域名 */
    public static String getSiteDomainLappContent() {
        return getInstance().siteDomainLappContent;
    }

    /** 获取 CRM 站点域名 */
    public static String getSiteDomainClientUserMP() {
        return getInstance().siteDomainClientUserMP;
    }

    /** 获取资源站点域名 */
    public static String getSiteDomainRes() {
        return getInstance().siteDomainRes;
    }

    /** 获取 MP 站点域名 */
    public static String getSiteDomainMP() {
        return getInstance().siteDomainMP;
    }

    /** 获取 MP 授权站点域名 */
    public static String getSiteDomainMPAuth() {
        return getInstance().siteDomainMPAuth;
    }

    /** 获取标准版轻应用-惠站点域名 */
    public static String getSiteDomainSPLappHui() {
        return getInstance().siteDomainSPLappHui;
    }

    /** 获取激励站点域名 */
    public static String getSiteDomainIncentive() {
        return getInstance().siteDomainIncentive;
    }

    /** 获取开放平台站点域名 */
    public static String getSiteDomainOpenPlatform() {
        return getInstance().siteDomainOpenPlatform;
    }

    /** 获取 CMS 授权服务站点域名 */
    public static String getSiteDomainCMSAuthService() {
        return getInstance().siteDomainCMSAuthService;
    }

    /** 获取登录/通行证站点域名 */
    public static String getSiteDomainLogin() {
        return getInstance().siteDomainLogin;
    }

    /** 获取 ClientUser 服务站点域名 */
    public static String getSiteDomainClientUserService() {
        return getInstance().siteDomainClientUserService;
    }

    /** 获取运营服务站点域名 */
    public static String getSiteDomainOpService() {
        return getInstance().siteDomainOpService;
    }

    /** 获取淘宝代理服务站点域名 */
    public static String getSiteDomainTaobaoProxyService() {
        return getInstance().siteDomainTaobaoProxyService;
    }

    /** 获取卡券服务站点域名 */
    public static String getSiteDomainCardVoucherService() {
        return getInstance().siteDomainCardVoucherService;
    }

    /** 获取卡券服务 v2 站点域名 */
    public static String getSiteDomainCardVoucherServiceV2() {
        return getInstance().siteDomainCardVoucherServiceV2;
    }

    /** 获取卡券 MP 站点域名 */
    public static String getSiteDomainCardVoucherMP() {
        return getInstance().siteDomainCardVoucherMP;
    }

    /** 获取外部券站点域名 */
    public static String getSiteDomainExtCoupon() {
        return getInstance().siteDomainExtCoupon;
    }

    /** 获取 CMS 新媒体站点域名 */
    public static String getSiteDomainCMSXMB() {
        return getInstance().siteDomainCMSXMB;
    }

    /** 获取团购站点域名 */
    public static String getSiteDomainTuan() {
        return getInstance().siteDomainTuan;
    }

    /** 获取抽奖站点域名 */
    public static String getSiteDomainLottery() {
        return getInstance().siteDomainLottery;
    }

    /** 获取抽奖服务站点域名 */
    public static String getSiteDomainLotteryService() {
        return getInstance().siteDomainLotteryService;
    }

    /** 获取趣玩服务站点域名 */
    public static String getSiteDomainFunService() {
        return getInstance().siteDomainFunService;
    }

    /** 获取 PMSN 站点域名 */
    public static String getSiteDomainPMSN() {
        return getInstance().siteDomainPMSN;
    }

    /** 获取商场服务站点域名 */
    public static String getSiteDomainMallService() {
        return getInstance().siteDomainMallService;
    }

    /** 获取内容 API 站点域名 */
    public static String getSiteDomainContentAPI() {
        return getInstance().siteDomainContentAPI;
    }

    /** 获取内容 MP 站点域名 */
    public static String getSiteDomainContentMP() {
        return getInstance().siteDomainContentMP;
    }

    /** 获取服务市场站点域名 */
    public static String getSiteDomainServiceMarket() {
        return getInstance().siteDomainServiceMarket;
    }

    /** 获取美团服务站点域名 */
    public static String getSiteDomainMeiTuanService() {
        return getInstance().siteDomainMeiTuanService;
    }

    /** 获取餐饮站点域名 */
    public static String getSiteDomainCatering() {
        return getInstance().siteDomainCatering;
    }

    /** 获取餐饮 API 站点域名 */
    public static String getSiteDomainCateringAPI() {
        return getInstance().siteDomainCateringAPI;
    }

    /** 获取客服站点域名 */
    public static String getSiteDomainCustomService() {
        return getInstance().siteDomainCustomService;
    }

    /** 获取 BI 服务站点域名 */
    public static String getSiteDomainBIService() {
        return getInstance().siteDomainBIService;
    }

    /** 获取 OSS 站点域名 */
    public static String getSiteDomainOSS() {
        return getInstance().siteDomainOSS;
    }

    // ---------- 服务地址 ----------

    /** 获取 User MP 域名 */
    public static String getUserMpDomain() {
        return getInstance().userMpDomain;
    }

    /** 获取 Mallcoo API 地址 */
    public static String getMallcooApi() {
        return getInstance().mallcooApi;
    }

    /** 获取抽奖地址 */
    public static String getLottery() {
        return getInstance().lottery;
    }

    /** 获取消息中心服务地址 */
    public static String getServiceMessageCenter() {
        return getInstance().serviceMessageCenter;
    }

    /** 获取消息中心服务地址2 */
    public static String getServiceMessageCenter2() {
        return getInstance().serviceMessageCenter2;
    }

    /** 获取服务市场服务地址 */
    public static String getServiceServiceMarket() {
        return getInstance().serviceServiceMarket;
    }

    /** 获取 VIP 服务地址 */
    public static String getServiceVIP() {
        return getInstance().serviceVIP;
    }

    /** 获取 MP VIP 地址 */
    public static String getMpVIP() {
        return getInstance().mpVIP;
    }

    /** 获取美团外卖点餐地址 */
    public static String getMweeOrderDishes() {
        return getInstance().mweeOrderDishes;
    }

    /** 获取第三方券服务地址 */
    public static String getCouponthirdService() {
        return getInstance().couponthirdService;
    }

    /** 获取轻应用服务地址 */
    public static String getLiteappService() {
        return getInstance().liteappService;
    }

    /** 获取支付服务地址 */
    public static String getServicePay() {
        return getInstance().servicePay;
    }

    /** 获取礼品 API 地址 */
    public static String getGiftApi() {
        return getInstance().giftApi;
    }

    /** 获取购物中心服务地址 */
    public static String getShoppingMallService() {
        return getInstance().shoppingMallService;
    }

    /** 获取品牌服务地址 */
    public static String getBrandService() {
        return getInstance().brandService;
    }

    /** 获取购物服务地址 */
    public static String getShoppingService() {
        return getInstance().shoppingService;
    }

    /** 获取首页 API 地址 */
    public static String getSiteApiHome() {
        return getInstance().siteAPIHome;
    }

    /** 获取小程序 URL */
    public static String getSiteAppletsUrl() {
        return getInstance().siteAppletsUrl;
    }

    /** 获取优惠核心页面地址 */
    public static String getSiteCommpage() {
        return getInstance().siteCommpage;
    }

    /** 获取停车优惠服务地址 */
    public static String getParkDiscountService() {
        return getInstance().parkDiscountService;
    }

    /** 获取 PMS 服务地址 */
    public static String getPmsService() {
        return getInstance().pmsService;
    }

    /** 获取停车折扣地址 */
    public static String getParkDiscount() {
        return getInstance().parkDiscount;
    }

    /** 获取 PQR 跳转地址 */
    public static String getPqrTransferUrl() {
        return getInstance().pqrTransferUrl;
    }

    // ---------- 鉴权 / 支付宝 ----------

    /** 获取鉴权域名 */
    public static String getAuthDomain() {
        return getInstance().authDomain;
    }

    /** 获取支付宝 App 授权 URL */
    public static String getAlipayAppAuthorizationUrl() {
        return getInstance().alipayAppAuthorizationUrl;
    }

    /** 获取支付宝 App 授权 URL2 */
    public static String getAlipayAppAuthorizationUrl2() {
        return getInstance().alipayAppAuthorizationUrl2;
    }

    /** 获取支付宝小程序授权 URL */
    public static String getAlipayMiniAuthorizationUrl() {
        return getInstance().alipayMiniAuthorizationUrl;
    }

    // ---------- 动态图片 ----------

    /**
     * 获取默认图片完整地址。
     *
     * <p>.NET 原始实现为 {@code DynamicImagePath + img_folder + DefaultSrc}（三段拼接），
     * Java 侧历史简化为单 key {@code site.default.src}，已被 {@code WeixinController} 在用，
     * 此处沿用简化实现以保证行为不变。如需 .NET 原始三段拼接，可使用
     * {@link #getDynamicImagePath()} + {@link #getImgFolder()} + {@link #getDynamicDefaultSrc()}。
     */
    public static String getDefaultSrcFullAddr() {
        return getInstance().defaultSrc;
    }

    /** 获取动态图片路径 */
    public static String getDynamicImagePath() {
        return getInstance().dynamicImagePath;
    }

    /** 获取动态图片文件夹 */
    public static String getDynamicImgFolder() {
        return getInstance().dynamicImgFolder;
    }

    /** 获取图片文件夹（对应 .NET img_folder，与 DynamicImgFolder 同一 key） */
    public static String getImgFolder() {
        return getInstance().dynamicImgFolder;
    }

    /** 获取动态默认图片 */
    public static String getDynamicDefaultSrc() {
        return getInstance().dynamicDefaultSrc;
    }

    /** 获取动态默认图片2 */
    public static String getDynamicDefaultSrc2() {
        return getInstance().dynamicDefaultSrc2;
    }

    // ---------- 上传 / OSS ----------

    /** 获取上传基础路径 */
    public static String getSiteUpload() {
        return getInstance().siteUpload;
    }

    /** 获取 OSS URL */
    public static String getSiteOss() {
        return getInstance().siteOss;
    }

    /** 获取上传文件 OSS */
    public static String getUploadFileOSS() {
        return getInstance().uploadFileOSS;
    }

    /** 获取下载地址 OSS */
    public static String getDownloadUrlOSS() {
        return getInstance().downloadUrlOSS;
    }

    // ---------- 中间件 ----------

    /** 获取 RabbitMQ 连接串 */
    public static String getRabbitMqConnectionString() {
        return getInstance().rabbitMqConnectionString;
    }

    /** 获取链路日志 Kafka Broker */
    public static String getTracingLogKafkaBroker() {
        return getInstance().tracingLogKafkaBroker;
    }

    /** 获取微信二维码请求次数 */
    public static int getWxQrRequestCount() {
        return getInstance().wxQrRequestCount;
    }

    // ==================== 页面管理 V2 ====================

    /**
     * 获取页面JSON设置（V2）
     * 对应 .NET: WebConfig.PageJsonSettingsV2
     *
     * @return PageJsonSettings V2 实例
     */
    public static com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings getPageJsonSettingsV2() {
        String siteDomain = getSiteDomainUserCenter() == null ? "" : getSiteDomainUserCenter();
        String envFlag = getEnvironmentDomainFlag();
        String dynamicPath = getDynamicImagePath() == null ? "" : getDynamicImagePath();
        String imgFolder = getDynamicImgFolder() == null ? "" : getDynamicImgFolder();
        String defaultSrc = getDynamicDefaultSrc() == null ? "" : getDynamicDefaultSrc();

        com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings settings =
                new com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings();
        settings.setUcSiteDomain(siteDomain.replace("http:", "https:"));
        settings.setImgKoubei(siteDomain + "assets/images/koubei.png");
        settings.setImgLoading(String.format("http://res%s.mallcoo.net/mobile/css/1.0.0/images/bt_loading.gif", envFlag));
        settings.setImageDomain(dynamicPath);
        settings.setNoImageSrc(dynamicPath + imgFolder + defaultSrc);
        return settings;
    }

    // ==================== IndexDataDic 静态字典（对应 .NET L16-39） ====================

    /** 预览/正式环境首页数据增长分组（EnvironmentType=1 或 2） */
    private static final Map<String, String> INDEX_DATA_PROD = Map.ofEntries(
            Map.entry("wxCount", "0F255D45447449DA85A2E33B827908F7"),
            Map.entry("wxGroup", "9E2EC38B05F5430A819AA8640AF6C134"),
            Map.entry("bonusCount", "0AD3B2687F724152A92CA8F4EC4217DD"),
            Map.entry("bonusGroup", "0D2D257B20D641BE9DEBBCD4F23CC1F0"),
            Map.entry("couponCount", "ED7452FB5D504BF8A2FA293B32DFA730"),
            Map.entry("couponGroup", "1AD716F56E084B6F963B4CAAF778569C"),
            Map.entry("memberCount", "11C4C91A22D44B7D890FBF458AC2803E"),
            Map.entry("memberGroup", "E9888722F5344EEA97D15429EDB9AB6E"),
            Map.entry("parkMoneyCount", "62A4E10DB8ED49608AEF4F36B662E86A"),
            Map.entry("parkMoneyGroup", "C764868368CB4E32B542CC6FA2DFAAA7"),
            Map.entry("tuanOrderCount", "C848441ACCFC452C97D6CFE174769436"),
            Map.entry("tuanPayOrderGroup", "814D541E1C0647139A1A4F7704FCABCC"),
            Map.entry("userGrowthGroup", "83FCE22C034A42E495C5BA1E27F72094"),
            Map.entry("memberGrowthGroup", "7855F29FD87D4C60AD692C7C6388FAF1"),
            Map.entry("sendCouponGroup", "FACA8CFD99BD499995E4D3FD3425CEC3"),
            Map.entry("destructionCouponGroup", "FA361C884F63426FBD062FFCA497384D"),
            Map.entry("parkPayGroup", "D415C680B3084DD6A64F615ECA9B6C2F"),
            Map.entry("tuanOrderGroup", "51339712631D4E65A6CF15E5C95E8D9F"),
            Map.entry("activityGroup", "A50FB4A6418C41B6B95960B641AE5F8A"),
            Map.entry("promotionGroup", "DF52A9C7EB7946AD82983F20487DAE24")
    );

    /** 测试环境首页数据增长分组（EnvironmentType 非 1/2） */
    private static final Map<String, String> INDEX_DATA_TEST = Map.ofEntries(
            Map.entry("wxCount", "9D41E974DD4D4B868BF9811FBE50798E"),
            Map.entry("wxGroup", "BB63CC0B31B44EC380019917520460DE"),
            Map.entry("bonusCount", "E638F17354A045FEBAF4B38A208CB1AC"),
            Map.entry("bonusGroup", "2930F378B3EA4ADC841FB4F6C145301F"),
            Map.entry("couponCount", "E668BD25BDB94951AAA81C3953AEC989"),
            Map.entry("couponGroup", "FF1D03DCFE554B028DAF048A4DF38F46"),
            Map.entry("memberCount", "E9BA901878EC437BADDBE1CB94BF4875"),
            Map.entry("memberGroup", "A7FB3A84491A42FD86579D3D8EE501DE"),
            Map.entry("parkMoneyCount", "5521F2444D1E49498DC99C438A6843B2"),
            Map.entry("parkMoneyGroup", "DBFF14B781DC45A7B866F33E74F543CF"),
            Map.entry("tuanOrderCount", "6D997E480F6D45C0A06B498E23B2D304"),
            Map.entry("tuanPayOrderGroup", "13B3A74D588547C388670512D24EAC86"),
            Map.entry("userGrowthGroup", "C4095FE681584BE0B3B0EEA3F400ACC7"),
            Map.entry("memberGrowthGroup", "6E285E2E628D4BFF9FF89676A7CCA01D"),
            Map.entry("sendCouponGroup", "9B3F5A33E4574EBDA19B97B883D3BE5E"),
            Map.entry("destructionCouponGroup", "210B1AFFD2B64DEE9F0606B8C575C53E"),
            Map.entry("parkPayGroup", "65F58E05033D4265BE61FE8EB0CAFD8F"),
            Map.entry("tuanOrderGroup", "DB890FAE2B264D1F9792A21D19EEC30F"),
            Map.entry("activityGroup", "A6B3ABA314004827B74F52B790E66618"),
            Map.entry("promotionGroup", "347B6BF2B22440BC9436F37A8BA2FE2D")
    );
}
