package com.jd.mallcoo.tuan.task.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.task.core.client.request.AsyncShareOrderRequest;
import com.jd.mallcoo.tuan.task.core.client.request.GetPayChannelSupportListRequest;
import com.jd.mallcoo.tuan.task.core.client.request.RefundRequest;
import com.jd.mallcoo.tuan.task.core.client.request.SharingFinishOrderRequest;
import com.jd.mallcoo.tuan.task.core.client.response.AsyncShareOrderResult;
import com.jd.mallcoo.tuan.task.core.client.response.GetPayChannelSupportListResponse;
import com.jd.mallcoo.tuan.task.core.client.response.RefundResponse;
import com.jd.mallcoo.tuan.task.core.client.response.SharingFinishOrderResult;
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
     * 创建异步分账订单
     */
    @POST("Sharing/AsyncCreateShareOrder")
    ResponseModel<AsyncShareOrderResult> asyncCreateShareOrder(@Body AsyncShareOrderRequest request);

    /**
     * 查询单次提现的明细数据
     */
    @POST("Sharing/SharingFinishOrder")
    ResponseModel<SharingFinishOrderResult> sharingFinishOrder(@Body SharingFinishOrderRequest finishRequest);

    /**
     * 退款请求接口
     */
    @POST("Refund/CreateRefund/")
    ResponseModel<RefundResponse> refund(@Body RefundRequest request);
}
