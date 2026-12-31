package com.jd.mallcoo.service.core.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.common.apidto.ResponseModel;
import com.jd.mallcoo.common.apidto.user.request.GetUserBatchRequest;
import com.jd.mallcoo.common.apidto.user.request.UserGetRequest;
import com.jd.mallcoo.common.apidto.user.response.UserBatchDicCModel;
import com.jd.mallcoo.common.apidto.user.response.UserCModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 用户service客户端
 *
 * @author gelian
 * @date 2025/1/14
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${user.service.baseUrl:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface UserClient {
    /**
     * Get用户Async
     *
     * @return
     */
    @POST("User/GetUser")
    public ResponseModel<UserCModel> getUserAsync(@Body UserGetRequest request);

    /**
     * 用户批量查询接口
     *
     * @return
     */
    @POST("User/GetUserBatch")
    public ResponseModel<UserBatchDicCModel> getUserBatch(@Body GetUserBatchRequest request);
}
