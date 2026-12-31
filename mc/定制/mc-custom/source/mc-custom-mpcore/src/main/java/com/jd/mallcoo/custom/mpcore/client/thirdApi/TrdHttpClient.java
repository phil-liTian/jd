package com.jd.mallcoo.custom.mpcore.client.thirdApi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${3rdHttp.service.url:http://3rdHttp.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface TrdHttpClient {

    @POST("Http/HttpRequest")
    ApiResult Any(@Body AnyHttpRequest param);
}
