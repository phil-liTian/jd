package com.jd.paas.custom.service.core.client.yueyun;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.yueyun.dto.CheckRefundRequest;
import com.jd.paas.custom.service.core.client.yueyun.dto.CheckrefundDto;
import com.jd.paas.custom.service.core.client.yueyun.dto.RefundOnlyRequest;
import com.jd.paas.custom.service.core.client.yueyun.dto.YueYunBaseResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 16:57
 * @Desc 悦云crm
 */
@RetrofitClient(baseUrl = "${yueyuncrm.service.url:http://yueyuncrm-service/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientYueYunCrm {
    /**
     * 退货校验
     * @param request
     * @return
     */
    @POST("api/v1/score/checkrefund")
    YueYunBaseResponse<CheckrefundDto> checkRefund(@Body CheckRefundRequest request);

    /**
     * trade退货
     * @param request
     * @return
     */
    @POST("api/v1/score/refundonly")
    YueYunBaseResponse<String> refundOnly(@Body RefundOnlyRequest request);
}
