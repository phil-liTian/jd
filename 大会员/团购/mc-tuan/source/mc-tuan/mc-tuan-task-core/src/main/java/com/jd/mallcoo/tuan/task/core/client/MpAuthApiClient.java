package com.jd.mallcoo.tuan.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.task.core.client.response.CMSUserDTO;
import retrofit2.http.GET;
import retrofit2.http.Query;

@RetrofitClient(baseUrl = "${user.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MpAuthApiClient {

    /**
     * 发送
     */
    @GET("/user/getById")
    ResultVO<CMSUserDTO> getById(@Query("userId") Long userId);

}
