package com.jd.paas.custom.api.core.client.custom;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.core.client.custom.dto.PersonalCheckRequest;
import com.jd.paas.custom.api.core.client.custom.dto.PersonalCheckResponse;
import com.jd.paas.custom.api.core.client.medal.dto.GrantMedalByMobileForOpenRequest;
import com.jd.paas.custom.api.core.client.medal.dto.GrantMedalByMobileForOpenResponse;
import com.jd.paas.custom.api.core.client.medal.dto.MedalBaseResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 16:33
 * @Desc paas定制客户端
 */
@RetrofitClient(baseUrl = "${paas.custom.service.url:http://paas-custom-service/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientPaasCustom {
    /**
     * 身份证实名认证
     * @param request
     * @return
     */
    @POST("PersonalCheck/Check")
    PersonalCheckResponse idCardCheck(@Body PersonalCheckRequest request);

}
