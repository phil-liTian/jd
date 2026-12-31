package com.jd.mallcoo.tuan.api.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.api.core.client.request.*;
import com.jd.mallcoo.tuan.api.core.client.response.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${marketing.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MarketingApiClient {

    /**
     * 查询商品涉及的活动信息
     */
    @POST("activityInfo/getGoodsActivityInfoListToC")
    ResultVO<GetGoodsActivityInfoListToCResponse> getGoodsActivityInfoListToC(@Body GetGoodsActivityInfoListToCRequest request);

    /**
     * 根据商品列表查询相关商品营销信息
     */
    @POST("activityGoods/getActivityGoodsListToc")
    ResultVO<GetActivityGoodsListTocResponse> getActivityGoodsListToc(@Body GetActivityGoodsListTocRequest request);

    /**
     * 检查营销活动机会
     */
    @POST("chanceCheckController/chanceCheck")
    ResultVO<MarketingCheckChanceResponse> marketingCheckChance(@Body MarketingCheckChanceRequest request);

    /**
     * 单个商品判断其是否属于活动商品
     */
    @POST("chanceCheckController/chanceCheck")
    ResultVO<ActivityGoodsCheckResponse> checkSingleActivityGoods(@Body ActivityGoodsCheckRequest request);

    /**
     * 营销活动下单
     */
    @POST("order/createOrder")
    ResultVO<CreatOrderResponse> createOrder(@Body CreateOrderRequest createOrderRequest);
}
