package com.jd.mallcoo.cardvoucher.client.open;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.open.dto.request.NodeAddNotifyRequest;
import com.jd.mallcoo.cardvoucher.contract.OpenAPIResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 调用「出向兼容代理服务」的开放平台 Retrofit 客户端。
 * <p>
 * 方法签名与开放平台老接口一致，但节点字段用 NodeID 形态 DTO，baseUrl 指向出向代理。
 * coupon2 内部统一使用 NodeID，由代理反查转换为开放平台老接口的 MallID 后转发。
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${outbound.proxy.baseUrl:http://localhost:8082/}")
@Intercept(handler = TraceInterceptor.class)
public interface OpenServiceProxyClient {

    /**
     * 通知入队（NodeID 形态）：经代理服务把 nodeIDList 反查转换为 mallIdList 后转发。
     *
     * @param request 请求参数，节点字段用 NodeID
     * @return 是否成功
     */
    @POST("Notify/AddQueue")
    OpenAPIResponse<Boolean> addQueue(@Body NodeAddNotifyRequest request);
}
