package com.jd.mallcoo.open.api.web.client.ims;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.ims.request.GetConsumeRecordsRequest;
import com.jd.mallcoo.open.api.web.client.ims.response.GetConsumeRecordsResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * IMS服务API客户端
 * 对应C#中的 Mc.IMS.Client.ServiceClient
 */
@RetrofitClient(baseUrl = "${ims.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface IMSApi {

    /**
     * 获取消费记录
     */
    @POST("api/TrackApi/GetConsumeRecords_ForOpen")
    GetConsumeRecordsResponse getConsumeRecords(@Body GetConsumeRecordsRequest request);
}