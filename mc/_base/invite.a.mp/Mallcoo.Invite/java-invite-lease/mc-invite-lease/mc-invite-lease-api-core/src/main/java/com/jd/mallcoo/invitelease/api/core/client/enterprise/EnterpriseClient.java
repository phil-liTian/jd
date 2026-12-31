package com.jd.mallcoo.invitelease.api.core.client.enterprise;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.invitelease.api.core.client.base.BaseMcAPIResponse;
import com.jd.mallcoo.invitelease.api.core.client.enterprise.dto.*;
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

    /**
     * 根据猫酷用户ID和二维码配置ID取企微用户信息
     * 对应 C# CheckMcUserIsFollower
     * @param request 企微查询商场开通权限请求参数
     * @return 企微用户信息响应
     */
    @POST("corpUser/checkMcUserIsFollower")
    BaseMcAPIResponse<CheckMcUserIsFollowerResponse> checkMcUserIsFollower(@Body CheckMcUserIsFollowerRequest request);

    /**
     * 根据二维码配置ID获取企微配置状态
     * 对应 C# GetBusinessConfig
     * @param request 企微配置查询请求
     * @return 企微配置响应
     */
    @POST("businessConfig/getConfig")
    BaseMcAPIResponse<GetBusinessConfigResponse> getBusinessConfig(@Body GetBusinessConfigRequest request);
}