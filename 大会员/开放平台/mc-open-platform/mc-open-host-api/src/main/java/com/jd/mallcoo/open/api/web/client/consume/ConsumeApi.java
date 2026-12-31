package com.jd.mallcoo.open.api.web.client.consume;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.consume.request.ConsumeRequest;
import com.jd.mallcoo.open.api.web.client.consume.request.ConsumeRequestV2;
import com.jd.mallcoo.open.api.web.client.consume.response.ConsumeResultModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 消费API客户端
 */
@RetrofitClient(baseUrl = "${consume.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface ConsumeApi {

    /**
     * 消费数据提交
     */
    @POST("Spend/Consume")
    ResultVO<ConsumeResultModel> consume(@Body ConsumeRequest request);

    /**
     * 消费数据提交 V2
     */
    @POST("Spend/ConsumeV2")
    ResultVO<ConsumeResultModel> consumeV2(@Body ConsumeRequestV2 request);
}