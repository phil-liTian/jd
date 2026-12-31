package com.jd.mallcoo.tuan.service.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.service.core.client.request.GetQuotaChanceInfoListRequest;
import com.jd.mallcoo.tuan.service.core.client.response.GetQuotaChanceInfoListResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${marketing.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MarketingApiClient {

    /**
     * 用户批量查询接口
     */
    @POST("quota/getQuotaChanceInfoList")
    ResultVO<GetQuotaChanceInfoListResponse> getGoodsLimitChanceActivityList(@Body GetQuotaChanceInfoListRequest request);
}
