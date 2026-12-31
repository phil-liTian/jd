package com.jd.mallcoo.custom.core.client.promotion;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.promotion.dto.*;

import com.jd.mallcoo.trace.utility.TraceInterceptor;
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
    /**
     * 根据Ids查询活动优惠信息
     * @param request
     * @return
     */
    @POST("Activity/GetInformationList")
    BaseResponse<List<InformationModel>> GetInformationList(@Body GetInformationListRequest request);

    @POST("/Activity/GetActivityBatchByIDList")
    PromotionBaseResponse<List<ActivityBatchModel>> GetActivityBatchByIDList(@Body GetActivityBatchByIDRequest request);


    @POST("/Promotion/GetPromotionBatchByIDList")
    PromotionBaseResponse<List<ActivityBatchModel>> GetPromotionBatchByIDList(@Body GetActivityBatchByIDRequest request);

    @POST("/Promotion/GetBatchByIDList")
    PromotionBaseResponse<List<GetBatchByIDListRequest.GetBatchByIDListResponse>> GetBatchByIDList(@Body GetBatchByIDListRequest request);

    @POST("/Activity/GetOrderByOrderNo")
    PromotionBaseResponse<GetOrderByOrderNoResponse> GetOrderByOrderNo(@Body GetOrderByOrderNoRequest request);

    @POST("/Activity/GetOrderDetail")
    PromotionBaseResponse<GetOrderByOrderNoResponse> GetOrderDetailByOrderID(@Body GetOrderByOrderNoRequest request);

    @POST("/Activity/RefundOrder")
    PromotionBaseResponse ActivityRefundOrder(@Body ActivityRefundOrderRequest request);


}
