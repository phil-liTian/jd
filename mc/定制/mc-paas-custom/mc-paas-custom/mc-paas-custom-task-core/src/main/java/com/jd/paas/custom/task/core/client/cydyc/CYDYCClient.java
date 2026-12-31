package com.jd.paas.custom.task.core.client.cydyc;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.task.core.client.cydyc.dto.CYDYCMQActivityNotifyRequest;
import com.jd.paas.custom.task.core.client.cydyc.dto.CYDYCMQActivityTicketNotifyRequest;
import com.jd.paas.custom.task.core.client.cydyc.dto.CYDYCMQActivityTicketRefundNotifyRequest;
import org.springframework.web.bind.annotation.RequestBody;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
@RetrofitClient(baseUrl = "${custom.paas.service.url: https://paas.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface CYDYCClient {

    @POST("/CYDYC/activitySignNotify")
    BizResult<Boolean> activitySignNotify(@Body CYDYCMQActivityTicketNotifyRequest request);

    @POST("/CYDYC/activityCancelNotify")
    BizResult<Boolean> activityCancelNotify(@Body CYDYCMQActivityTicketRefundNotifyRequest request);

    @POST("/CYDYC/activityNotify")
    BizResult<Boolean> activityNotify(@Body CYDYCMQActivityNotifyRequest request);

    @POST("/pos/coupon/refresh-verify-status")
    BizResult refreshCouponVerifyRule();
}
