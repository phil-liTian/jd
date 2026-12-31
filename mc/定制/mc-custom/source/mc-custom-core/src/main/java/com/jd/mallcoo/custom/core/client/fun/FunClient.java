package com.jd.mallcoo.custom.core.client.fun;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.dto.McBaseResponse;
import com.jd.mallcoo.custom.core.client.fun.dto.UserAddChanceParam;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
@RetrofitClient(baseUrl = "${fun.service.url:http://fun.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface FunClient {
    @POST("Lottery/V1/Lottery/SendChance")
    McBaseResponse SendUserChance(@Body UserAddChanceParam request);
}
