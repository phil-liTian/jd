package com.jd.mallcoo.tuan.service.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.service.core.client.request.GetUserBatchRequest;
import com.jd.mallcoo.tuan.service.core.client.response.UserBatchDicCModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${userc.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface UserApiClient {

    /**
     * 用户批量查询接口
     */
    @POST("User/GetUserBatch")
    ResultVO<UserBatchDicCModel> getUserBatch(@Body GetUserBatchRequest request);
}
