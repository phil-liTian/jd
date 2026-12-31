package com.jd.paas.custom.service.core.client.imssend;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.paas.custom.service.core.client.imssend.dto.GetConsumeRecordRequest;
import com.jd.paas.custom.service.core.client.imssend.dto.ResourceRecordUnitDto;
import com.jd.paas.custom.service.core.client.imssend.dto.ResponseListModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 14:24
 * @desc : IMS接口客户端
 */
@RetrofitClient(baseUrl = "${imssend.service.url:http://imssend.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ImsSendClient {
    @POST("api/TrackApi/GetConsumeRecords")
    public ResponseListModel<ResourceRecordUnitDto> GetConsumeRecords(@Body GetConsumeRecordRequest request);
}
