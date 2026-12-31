package com.jd.mallcoo.invoicecenter.api.core.client.thirdapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

/**
 * 调用其他项目接口示例，可自动映射
 *
 * @author mallcoo
 */
@RetrofitClient(baseUrl = "${3rdmallcard.service.url:http://3rdmallcard.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface TrdMallcardClient {
    @POST("Any/Invoke/V1")
    AnyResponse AnyMallCard(@Body AnyRequest request);
}
