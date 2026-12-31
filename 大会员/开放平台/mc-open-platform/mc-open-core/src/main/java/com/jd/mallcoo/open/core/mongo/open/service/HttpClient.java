package com.jd.mallcoo.open.core.mongo.open.service;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercepts;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.core.mongo.open.decoder.RetrofitErrorDecoder;
import com.jd.mallcoo.open.core.mongo.open.interceptor.TimeoutInterceptor;
import com.jd.mallcoo.open.core.mongo.open.interceptor.UniqueIdInterceptor;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Url;

import java.util.Map;

@RetrofitClient(baseUrl = "http://invoke/", poolName = "invoke", errorDecoder = RetrofitErrorDecoder.class,
        readTimeoutMs = 5000, connectTimeoutMs = 5000, writeTimeoutMs = 5000)
@Intercept(handler = TraceInterceptor.class)
@Intercept(handler = TimeoutInterceptor.class)
@Intercept(handler = UniqueIdInterceptor.class)
public interface HttpClient {

    /**
     * @Url 动态url参数，当指定@Url时，baseUrl无效
     */
    @POST
    Map invoke(@Url String url, @Body Map map);
}
