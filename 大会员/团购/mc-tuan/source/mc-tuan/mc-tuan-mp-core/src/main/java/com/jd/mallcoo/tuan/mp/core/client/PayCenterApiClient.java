package com.jd.mallcoo.tuan.mp.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.mp.core.client.request.*;
import com.jd.mallcoo.tuan.mp.core.client.response.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${paycenter.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface PayCenterApiClient {

    /**
     * 异步查询支持的支付渠道列表
     */
    @POST("PayChannel/GetPayChannelSupportList")
    ResponseModel<GetPayChannelSupportListResponse> getPayChannelSupportList(@Body GetPayChannelSupportListRequest param);

    /**
     * 退款请求接口
     */
    @POST("Combine/CreateRefund/")
    ResponseModel<RefundResponse> refund(@Body NewRefundRequest request);

    /**
     * 退款请求接口
     */
    @POST("Refund/CreateRefund/")
    ResponseModel<RefundResponse> refund(@Body RefundRequest request);


    /**
     * 异步获取商场平台支付渠道
     */
    @POST("PayAccount/GetMallPlatformPayChannel")
    ResponseModel<MallPlatformPayChannelResult> getMallPlatformPayChannel(@Body MallPlatformPayChannelRequest request);

    @POST("PayAccount/GetPlatformMallPayAccounts/")
    ResponseModel<PlatformMallPayAccountResult> getPlatformMallPayAccounts(@Body PlatformMallPayAccountRequest request);
}
