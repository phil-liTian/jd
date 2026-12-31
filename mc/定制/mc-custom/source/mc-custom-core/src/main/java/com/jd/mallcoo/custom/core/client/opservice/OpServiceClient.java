package com.jd.mallcoo.custom.core.client.opservice;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.opservice.dto.BaseWXAPIResponse;
import com.jd.mallcoo.custom.core.client.opservice.dto.GetBaseUserInfoRequest;
import com.jd.mallcoo.custom.core.client.opservice.dto.GetBaseUserInfoResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${op.service.url:http://op.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface OpServiceClient {
    @POST("WX/WXAPI/GetBaseUserInfo")
    BaseWXAPIResponse<GetBaseUserInfoResponse> GetBaseUserInfo(@Body GetBaseUserInfoRequest param);
}
