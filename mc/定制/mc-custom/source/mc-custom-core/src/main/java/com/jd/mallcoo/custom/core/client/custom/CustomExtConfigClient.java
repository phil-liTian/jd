package com.jd.mallcoo.custom.core.client.custom;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.GetBIReportRequest;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigDto;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${customExtConfig.service.url: http://custom.service.mallco.cn/}", retryOnConnectionFailure = false)
@Intercept(handler = TraceInterceptor.class)
public interface CustomExtConfigClient {

    @POST("/MallExtentionConfig/GetMallExtentionConfig")
    CustomBaseResponse<GetMallExtentionConfigDto> GetMallExtentionConfig(@Body GetMallExtentionConfigRequest request);

    @POST("/BI/GetBIReport")  //echo -e "183.134.18.34\tm.mallcoo.cn" >> /etc/hosts
    CustomBaseResponse<List<Object>> getBIReport(@Body GetBIReportRequest request);
}
