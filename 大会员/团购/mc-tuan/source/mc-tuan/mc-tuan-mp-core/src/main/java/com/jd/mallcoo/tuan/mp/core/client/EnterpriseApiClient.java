package com.jd.mallcoo.tuan.mp.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.mp.core.client.request.GetByMallIdRequest;
import com.jd.mallcoo.tuan.mp.core.client.request.BusinessConfigUpdateStatusRequest;
import com.jd.mallcoo.tuan.mp.core.client.response.BusinessConfigGetMallAuthorizeModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${enterprisewx.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface EnterpriseApiClient {

    /**
     * 根据配置ID更新状态
     */
    @POST("businessConfig/updateStatus")
    ResultVO<BizResult<Void>> businessConfigUpdateStatus(@Body BusinessConfigUpdateStatusRequest param);

    /**
     * 根据配置ID更新状态
     */
    @POST("businessConfig/getMallAuthorize")
    ResultVO<BizResult<BusinessConfigGetMallAuthorizeModel>> getMallAuthorize(@Body GetByMallIdRequest updateParam);
}
