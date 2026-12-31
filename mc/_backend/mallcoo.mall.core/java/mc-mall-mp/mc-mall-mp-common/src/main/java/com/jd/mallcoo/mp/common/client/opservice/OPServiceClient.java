package com.jd.mallcoo.mp.common.client.opservice;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.*;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * OP服务客户端
 * 对应 C#: Mc.OPService.Client.APIClient
 */
@RetrofitClient(baseUrl = "${opservice.service.url:http://opservice.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface OPServiceClient {

    /**
     * 获取应用配置列表
     */
    @POST("OPService/GetAppConfigs")
    ResultVO<List<AppConfigModel>> getAppConfigs(@Body GetAppConfigsRequest request);

    /**
     * 保存应用配置
     */
    @POST("OPService/SaveAppConfig")
    ResultVO<Boolean> saveAppConfig(@Body SaveAppConfigRequest request);

    /**
     * 更新应用配置状态
     */
    @POST("OPService/UpdateAppConfigStatus")
    ResultVO<Boolean> updateAppConfigStatus(@Body UpdateAppConfigStatusRequest request);

    /**
     * 获取应用设置
     */
    @POST("OPService/GetAppSettings")
    ResultVO<AppSettingsModel> getAppSettings(@Body GetAppSettingsRequest request);

    /**
     * 设置应用设置
     */
    @POST("OPService/SetAppSettings")
    ResultVO<Boolean> setAppSettings(@Body SetAppSettingsRequest request);

    /**
     * 移除微信分享应用缓存
     */
    @POST("OPService/RemoveWeixinShareAppCache")
    ResultVO<Boolean> removeWeixinShareAppCache(@Body RemoveWeixinShareAppCacheRequest request);

    /**
     * 获取小程序授权列表
     */
    @POST("/Wx/WxMini/GetMiniAppAuthList")
    ResultVO<List<MiniAppAuthModel>> getMiniAppAuthList(@Body GetMiniAppAuthListRequest request);

    /**
     * 小程序授权
     */
    @POST("OPService/MiniAppAuthorize")
    ResultVO<MiniAppAuthResultModel> miniAppAuthorize(@Body MiniAppAuthorizeRequest request);

    /**
     * 获取预授权码
     */
    @POST("OPService/GetPreAuthcode")
    ResultVO<PreAuthcodeModel> getPreAuthcode(@Body GetPreAuthcodeRequest request);

    /**
     * 设置小程序服务器域名
     */
    @POST("/Wx/WxMini/SetMiniServerDomains")
    ResultVO<Boolean> setMiniServerDomains(@Body SetMiniServerDomainsRequest request);

    /**
     * 设置小程序Webview域名
     */
    @POST("/Wx/WxMini/SetMiniWebviewDomain")
    ResultVO<Boolean> setMiniWebviewDomain(@Body SetMiniWebviewDomainRequest request);

    /**
     * 获取商场组应用列表
     */
    @POST("OPService/GetMallGroupApps")
    ResultVO<List<MallGroupAppModel>> getMallGroupApps(@Body GetMallGroupAppsRequest request);

    /**
     * 授权并绑定商场组
     */
    @POST("OPService/AuthorizeAndBindMallGroup")
    ResultVO<Boolean> authorizeAndBindMallGroup(@Body AuthorizeAndBindMallGroupRequest request);

    /**
     * 解绑商场组
     */
    @POST("OPService/UnBindMallGroup")
    ResultVO<Boolean> unBindMallGroup(@Body UnBindMallGroupRequest request);

    /**
     * 设置商场组应用自定义名称
     */
    @POST("OPService/SetMallGroupAppCustomName")
    ResultVO<Boolean> setMallGroupAppCustomName(@Body SetMallGroupAppCustomNameRequest request);

    /**
     * 创建并发布图文
     */
    @POST("OPService/CreateDraftAndPublishArticle")
    ResultVO<WxArticlePublishModel> createDraftAndPublishArticle(@Body UploadNewsRequest request);

    /**
     * 删除图文
     */
    @POST("OPService/DeleteArticle")
    ResultVO<Boolean> deleteArticle(@Body DeleteArticleRequest request);

    /**
     * 删除永久素材
     */
    @POST("OPService/DeleteForeverMedia")
    ResultVO<Boolean> deleteForeverMedia(@Body DeleteForeverMediaRequest request);

    /**
     * 上传永久素材
     */
    @POST("OPService/UploadForeverMedia")
    ResultVO<MediaUploadResultModel> uploadForeverMedia(@Body UploadForeverMediaRequest request);

    /**
     * 交易信息订阅
     */
    @POST("OPService/TradeInfoSubscribe")
    ResultVO<Boolean> tradeInfoSubscribe(@Body TradeInfoSubscribeRequest request);

    /**
     * 获取商场二维码
     */
    @POST("WX/Qr/GetPerQrCodeForMall")
    ResultVO getPerQrCodeForMall(@Body GetPerQrCodeForMallRequest request);

    /**
     * 获取微信二维码列表
     */
    @POST("/WX/Qr/GetWxQrList")
    ResultVO<List<QrModel>> getWxQrList(@Body GetWxQrListRequest request);

    /**
     * 获取模板
     */
    @POST("/WX/Message/GetTemplate")
    ResultVO<TemplateModel> getTemplate(@Body GetTemplateRequest request);

    /**
     * 获取应用授权列表
     */
    @POST("ALI/AliApi/GetAppAuthList")
    ResultVO<List<AppAuthModel>> getAppAuthList(@Body GetAppAuthListRequest request);

    /**
     * 获取应用授权
     */
    @POST("OPService/GetAppAuth")
    ResultVO<AppAuthModel> getAppAuth(@Body GetAppAuthRequest request);

    /**
     * 更新应用授权
     */
    @POST("OPService/UpdateAppAuth")
    ResultVO<Boolean> updateAppAuth(@Body UpdateAppAuthRequest request);

    /**
     * 更新应用授权状态
     */
    @POST("OPService/UpdateAppAuthStatus")
    ResultVO<Boolean> updateAppAuthStatus(@Body UpdateAppAuthStatusRequest request);

    /**
     * 获取所有应用类型
     */
    @POST("OPService/GetAllAppTypes")
    ResultVO<List<AppTypeModel>> getAllAppTypes(@Body GetAllAppTypesRequest request);
}