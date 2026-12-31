package com.jd.paas.custom.api.core.client.medal;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.core.client.medal.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${medal.service.url:http://medal.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientMedal {

    /**
     * 根据手机号颁发指定勋章
     *
     * @param request
     * @return
     */
    @POST("Medal/grantMedalByMobileForOpen")
    MedalBaseResponse<GrantMedalByMobileForOpenResponse> grantMedalByMobile(@Body GrantMedalByMobileForOpenRequest request);

    /**
     * 根据手机号删除指定勋章
     *
     * @param request
     * @return
     */
    @POST("Medal/delUserMedalForOpen")
    MedalBaseResponse DelUserMedal(@Body DelMedalByMobileForOpenRequest request);
}
