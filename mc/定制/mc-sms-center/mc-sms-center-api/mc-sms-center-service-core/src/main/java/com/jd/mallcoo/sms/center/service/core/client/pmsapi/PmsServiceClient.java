package com.jd.mallcoo.sms.center.service.core.client.pmsapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.sms.center.service.core.client.pmsapi.dto.GetByMallIdRequest;
import com.jd.mallcoo.sms.center.service.core.client.pmsapi.dto.MallOperateInfoDetailDTO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author liuxiaoqing45
 * @date 2024-03-12
 */
@RetrofitClient(baseUrl = "${pms.service.url:http://pms.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@Retry(maxRetries = 0)
public interface PmsServiceClient {
    /**
     * AnyMallCard
     * @param request
     * @return
     */
    @POST("operate/info/get")
    ResultVO<BizResult<MallOperateInfoDetailDTO>> getOperateInfo(@Body GetByMallIdRequest request);
}
