package com.jd.paas.custom.service.core.client.promotion;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.promotion.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
@RetrofitClient(baseUrl = "${promotion.service.url: https://hui.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface PromotionClient {

    @POST("/Activity/GetActivityBatchByIDList")
    PromotionBaseResponse<List<ActivityBatchModel>> GetActivityBatchByIDList(@Body GetActivityBatchByIDRequest request);

    @POST("/Promotion/GetBatchByIDList")
    PromotionBaseResponse<List<GetBatchByIDListRequest.GetBatchByIDListResponse>> GetBatchByIDList(@Body GetBatchByIDListRequest request);

    @POST("/Activity/GetOrderDetail")
    PromotionBaseResponse<GetOrderByOrderNoResponse> GetOrderDetailByOrderID(@Body GetOrderByOrderNoRequest request);


}
