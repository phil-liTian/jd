package com.jd.mallcoo.open.api.web.client.promotion;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.open.api.web.client.promotion.request.*;
import com.jd.mallcoo.open.api.web.client.promotion.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 促销服务API客户端
 * 对应C#中的 Mc.Promotion.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${promotion.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface PromotionApi {

    /**
     * 获取活动列表
     */
    @POST("Promotion/GetList")
    ResultVO<List<PromotionModel>> getList(@Body PromotionListRequest request);

    /**
     * 获取商户活动列表（优惠、活动、团购）
     */
    @POST("Promotion/GetActList")
    ResultVO<ActListModel> getActList(@Body GetActListRequest request);

    /**
     * 获取活动详情
     */
    @POST("Promotion/Get")
    ResultVO<PromotionModel> get(@Body PromotionRequest request);

    /**
     * 获取活动分类列表
     */
    @POST("PromotionCategory/GetList")
    ResultVO<List<PromotionCategoryModel>> getCategoryList(@Body PromotionCategoryListRequest request);
}