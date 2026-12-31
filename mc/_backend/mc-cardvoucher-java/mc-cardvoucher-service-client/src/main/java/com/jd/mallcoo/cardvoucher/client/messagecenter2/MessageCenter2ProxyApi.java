package com.jd.mallcoo.cardvoucher.client.messagecenter2;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.request.NodeSendMessageRequest;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.response.NodeSendMessageResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 调用「出向兼容代理服务」的消息中心 2.0 Retrofit 客户端。
 * <p>
 * 与直连消息中心的 {@link MessageCenter2Api} 平行：方法签名一致，但节点字段用 NodeID 形态 DTO，
 * baseUrl 指向出向代理。coupon2 内部统一使用 NodeID，由代理反查转换为消息中心老接口的 MallID 后转发。
 * 具体走直连还是走代理，由上层业务逻辑决定注入/调用哪个客户端。
 *
 * @author gelian
 * @date 2026/7/27
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${outbound.proxy.baseUrl:http://localhost:8082/}")
@Intercept(handler = TraceInterceptor.class)
public interface MessageCenter2ProxyApi {
    /**
     * 发送消息（NodeID 形态）。
     *
     * @param request 发送消息请求，节点字段用 NodeID
     * @return 发送消息响应
     */
    @POST("msg/send")
    ResultVO<NodeSendMessageResponse> sendMessage(@Body NodeSendMessageRequest request);
}
