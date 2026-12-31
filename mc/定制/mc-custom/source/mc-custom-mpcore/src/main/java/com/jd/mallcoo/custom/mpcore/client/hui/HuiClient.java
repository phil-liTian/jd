package com.jd.mallcoo.custom.mpcore.client.hui;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.hui.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${hui.service.url:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface HuiClient {
    @POST("promotion/get")
    HuiBaseResponse<PromotionDetailResponse> promotionDetail(@Body PromotionDetailRequest request);

    /**
     * 获取列表
     * @param request
     * @return
     */
    @POST("Promotion/GetList")
    PromotionListResponse GetList(@Body PromotionListRequest request);

    /**
     * 获取活动列表
     * @param request
     * @return
     */
    @POST("Promotion/GetListWithTotal")
    PromotionListWithTotalResponse GetListWithTotal(@Body PromotionListWithTotalRequest request);
}
