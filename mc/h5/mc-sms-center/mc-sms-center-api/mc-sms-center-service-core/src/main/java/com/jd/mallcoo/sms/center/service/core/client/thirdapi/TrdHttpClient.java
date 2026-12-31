package com.jd.mallcoo.sms.center.service.core.client.thirdapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.AnyHttpRequest;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.ApiResult;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.WatchContractsDto;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.WatchContractsRequest;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author liuxiaoqing45
 * @date 2024-02-23
 */
@RetrofitClient(baseUrl = "${3rdHttp.service.url:http://3rdHttp.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface TrdHttpClient {

    @POST("Http/HttpRequest")
    ApiResult<String> Any(@Body AnyHttpRequest param);

    /**
     * 获取监控通知
     * @param param
     * @return
     */
    @POST("Common/WatchContracts")
    ApiResult<WatchContractsDto> WatchContracts(@Body WatchContractsRequest param);
}
