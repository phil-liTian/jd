package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base.AnyHttpRequest;
import com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base.ApiResult;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${3rdHttp.service.url:http://3rdHttp.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface TrdAnyClient {

    @POST("Http/HttpRequest")
    ApiResult Any(@Body AnyHttpRequest param);
}
