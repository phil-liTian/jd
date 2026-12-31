package com.jd.mallcoo.custom.core.client.bi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.bi.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${biopen.service.url: http://biopenapi-service.middleware/}", retryOnConnectionFailure = false)
@Intercept(handler = TraceInterceptor.class)
public interface BIOpenService {
    @POST("HadoopSQL/User/IsTagMatch")
    IsTagMatchResponse IsTagMatch(@Body IsTagMatchRequest request);

    /**
     * 查询会员标签
     * @param request
     * @return
     */
    @POST("Query/GetUserTags")
    UserTagsResponse GetUserTags(@Body UserTagsRequest request);


}
