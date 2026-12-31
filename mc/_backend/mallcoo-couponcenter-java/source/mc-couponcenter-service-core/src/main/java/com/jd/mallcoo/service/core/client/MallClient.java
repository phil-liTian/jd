package com.jd.mallcoo.service.core.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.common.apidto.ResponseModel;
import com.jd.mallcoo.common.apidto.mall.request.*;
import com.jd.mallcoo.common.apidto.mall.response.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * mall service客户端
 *
 * @author gelian
 * @date 2025/1/14
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${mall.service.baseUrl:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface MallClient {
    /**
     * 根据ID获取指定商场信息
     *
     * @return
     */
    @POST("Mall/GetMallInfo")
    public ResponseModel<MallInfoModel> getMallInfo(@Body GetMallInfoRequest request);

    /**
     * 获取商场信息
     *
     * @return
     */
    @POST("MallConfig/GetMallConfig")
    public ResponseModel<MallConfigModel> getMallConfig(@Body GetMallConfigRequest request);

    /**
     * 根据商户ID集合，获取其对应的商户基本信息集合
     *
     * @return
     */
    @POST("Shop/GetShopListByIDs")
    public ResponseModel<GetShopListByIDsResponse> getShopListByIDs(@Body GetShopListByIDsRequest request);

    /**
     * 批量获取商户对应的商户配置信息
     *
     * @return
     */
    @POST("ShopConfig/GetShopConfigList")
    public ResponseModel<List<GetShopConfigModel>> getShopConfigList(@Body GetShopConfigRequest request);


    /**
     * 单独根据ShopID获取商户信息
     *
     * @return
     */
    @POST("Shop/GetShopInfo")
    public ResponseModel<ShopInfoModel> getShopInfo(@Body GetShopInfoRequest request);

    /**
     * 批量获取商户信息
     *
     * @return
     */
    @POST("Shop/GetBatchShops")
    public ResponseModel<GetBatchShopsResponse> getBatchShops(@Body GetBatchShopsRequest request);

    /**
     * 解析系统功能组件url或js事件
     *
     * @return
     */
    @POST("Sysfunction/GetSysfunctionUrl")
    public ResponseModel<SysfunctionModel> getSysfunctionUrl(@Body GetSysfunctionUrlRequest request);
}
