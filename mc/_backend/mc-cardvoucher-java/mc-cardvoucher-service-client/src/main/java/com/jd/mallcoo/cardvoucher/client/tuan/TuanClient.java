package com.jd.mallcoo.cardvoucher.client.tuan;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.ConditionalClientOnProperty;
import com.jd.mallcoo.cardvoucher.client.tuan.dto.request.*;
import com.jd.mallcoo.cardvoucher.client.tuan.dto.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 团服务客户端
 * 对应C#: Mc.Tuan.Service.Client.APIClient
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${tuan.service.url:http://tuan.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name = "tuan.service.url")
public interface TuanClient {

    /**
     * 优惠券过期通知
     * @param request 请求参数
     * @return 通知结果
     */
    @POST("Coupon/CouponExpiredNotify")
    ResultVO<Integer> couponExpiredNotify(@Body CouponExpiredNotifyRequest request);
}