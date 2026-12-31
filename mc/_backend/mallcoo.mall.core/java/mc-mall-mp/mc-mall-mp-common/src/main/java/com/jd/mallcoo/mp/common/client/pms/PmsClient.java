package com.jd.mallcoo.mp.common.client.pms;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.pms.dto.request.UpdateMallRequest;
import com.jd.mallcoo.mp.common.client.pms.dto.response.UpdateMallResponse;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * PMS服务客户端
 * 对应 C#: Mallcoo.PMS.Client.APIClient
 */
@RetrofitClient(baseUrl = "${pms.service.url:http://pms.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface PmsClient {

    /**
     * 更新商场信息
     * @param request 更新商场请求
     * @return 更新结果
     */
    @POST("PMS/UpdateMall")
    ClientResponse<UpdateMallResponse> updateMall(@Body UpdateMallRequest request);
}