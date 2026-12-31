package com.jd.mallcoo.open.api.web.client.custom;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.custom.request.*;
import com.jd.mallcoo.open.api.web.client.custom.response.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Url;

import java.util.List;

/**
 * 定制服务API客户端
 */
@RetrofitClient(baseUrl = "${custom.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface CustomApi {

    // ========== 商户接口 ==========

    /**
     * 商户建议搜索
     */
    @POST("custom/shop/suggest")
    ResultVO<List<ShopModel>> getShopList(@Body GetShopListRequest request);

    // ========== 闸机接口 ==========

    /**
     * 添加闸机数据
     */
    @POST("custom/ydyun/gate/add")
    ResultVO<Void> addGateData(@Body GateDataRequest request);

    // ========== 魔镜接口 ==========

    /**
     * 添加身体数据
     */
    @POST("custom/ydyun/mojing/add")
    ResultVO<Void> addBodyData(@Body BodyDataRequest request);

    // ========== 跑步仓接口 ==========

    /**
     * 添加跑步仓数据
     */
    @POST("custom/ydyun/runningstore/add")
    ResultVO<Void> addRunningStoreData(@Body RunningStoreDataRequest request);

    // ========== 复星BI接口 ==========

    /**
     * 复星BI API调用
     */
    @POST
    ResultVO<Object> fxBIAPI(@Url String url, @Body FXBIRequest request);

    // ========== 商场配置接口 ==========

    /**
     * 获取商场扩展配置
     */
    @POST("custom/mall/extension/config")
    ResultVO<MallExtensionConfigResult> getMallExtensionConfig(@Body MallExtensionConfigRequest request);
}