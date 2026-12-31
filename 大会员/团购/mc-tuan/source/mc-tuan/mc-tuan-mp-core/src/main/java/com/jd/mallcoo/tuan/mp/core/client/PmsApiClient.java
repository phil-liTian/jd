package com.jd.mallcoo.tuan.mp.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.mp.core.client.request.GetMaintRequest;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${pms.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface PmsApiClient {

    /**
     * 校验维保状态
     */
    @POST("maint/check")
    ResultVO<BizResult<Void>> check(@Body GetMaintRequest request);
}
