package com.jd.mallcoo.tuan.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.task.core.client.request.AddQuotaChanceRequest;
import com.jd.mallcoo.tuan.task.core.client.request.RollBackOrderRequest;
import com.jd.mallcoo.tuan.task.core.client.response.RollBackOrderResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${marketing.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MarketingApiClient {

    /**
     * 获取全局限量购机会型活动接口
     */
    @POST("quota/quotaChanceAdd")
    ResultVO<Void> addUserExtraBuyChance(@Body AddQuotaChanceRequest request);


    /**
     * 获取全局限量购机会型活动接口
     */
    @POST("order/rollBack")
    ResultVO<RollBackOrderResponse> rollBackOrder(@Body RollBackOrderRequest request);
}
