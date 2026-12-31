package com.jd.paas.custom.api.core.client.trdHttp;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.core.client.trdHttp.dto.AnyHttpRequest;
import com.jd.paas.custom.api.core.client.trdHttp.dto.ApiResult;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${3rdHttp.service.url:http://3rdHttp.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientTrdHttp {

    @POST("Http/HttpRequest")
    ApiResult Any(@Body AnyHttpRequest param);
}
