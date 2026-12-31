package com.jd.paas.custom.api.core.client.op;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.core.client.op.dto.BaseWXAPIResponse;
import com.jd.paas.custom.api.core.client.op.dto.GetMiniAccessTokenRequest;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 11:38
 * @Desc op 客户端
 */
@RetrofitClient(baseUrl = "${op.service.url:http://op.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientOpService {
    @POST("Wx/WxMini/GetMiniAccessToken")
    BaseWXAPIResponse<String> GetMiniAccessToken(@Body GetMiniAccessTokenRequest param);
}
