package com.jd.mallcoo.tuan.api.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.api.core.client.request.CheckVCodeRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetVCodeRequest;
import com.jd.mallcoo.tuan.api.core.client.request.RefundRequest;
import com.jd.mallcoo.tuan.api.core.client.response.GetVCodeModel;
import com.jd.mallcoo.tuan.api.core.client.response.RefundResponse;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${common.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface CommonApiClient {
    /**
     * 获取验证码
     */
    @POST("VCode/GetVCodeAsync")
    ResponseModel<GetVCodeModel> getVCode(@Body GetVCodeRequest request);

    /**
     * 服务端校验验证码
     */
    @POST("VCode/CheckVCodeSSAsync")
    ResponseModel<Integer> checkVCodeSS(@Body CheckVCodeRequest checkRequest);
}
