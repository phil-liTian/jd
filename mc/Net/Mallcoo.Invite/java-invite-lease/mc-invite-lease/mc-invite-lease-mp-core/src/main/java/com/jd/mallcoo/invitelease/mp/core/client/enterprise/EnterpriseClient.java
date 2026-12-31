package com.jd.mallcoo.invitelease.mp.core.client.enterprise;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.invitelease.mp.core.client.base.BaseMcAPIResponse;
import com.jd.mallcoo.invitelease.mp.core.client.enterprise.dto.BusinessConfigUpdateStatusRequest;
import com.jd.mallcoo.invitelease.mp.core.client.enterprise.dto.BusinessConfigUpdateStatusResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 企微服务客户端
 * 对应 C# EnterpriseAPIClient
 */
@RetrofitClient(baseUrl = "${enterprise.service.url:http://enterprisewx.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface EnterpriseClient {

    /**
     * 变更企微配置状态
     * 对应 C# BusinessConfigUpdateStatus
     * @param request 企微配置状态更新请求
     * @return 响应结果
     */
    @POST("businessConfig/updateStatus")
    BaseMcAPIResponse<BusinessConfigUpdateStatusResponse> businessConfigUpdateStatus(@Body BusinessConfigUpdateStatusRequest request);
}