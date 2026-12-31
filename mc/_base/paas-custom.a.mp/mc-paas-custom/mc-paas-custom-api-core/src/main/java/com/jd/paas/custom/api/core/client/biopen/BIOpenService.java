package com.jd.paas.custom.api.core.client.biopen;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.core.client.biopen.dto.UserTagsRequest;
import com.jd.paas.custom.api.core.client.biopen.dto.UserTagsResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author penghaiqing3
 * @Date 2025/7/8 15:04
 * @Desc TODO
 */
@RetrofitClient(baseUrl = "${biopen.service.url: http://biopenapi.service.mallcoo.cn/}", retryOnConnectionFailure = false)
@Intercept(handler = TraceInterceptor.class)
public interface BIOpenService {
    /**
     * 查询会员标签
     * @param request
     * @return
     */
    @POST("Query/GetUserTags")
    UserTagsResponse GetUserTags(@Body UserTagsRequest request);

}
