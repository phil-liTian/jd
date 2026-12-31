package com.jd.mallcoo.custom.mpcore.client.custom;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${customExtConfig.service.url: http://custom.service.mallco.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface CustomExtConfigClient {

    @POST("/MallExtentionConfig/GetMallExtentionConfig")
    CustomBaseResponse<GetMallExtentionConfigDto> GetMallExtentionConfig(@Body GetMallExtentionConfigRequest request);


    @POST("/MallExtentionConfig/AddMallExtentionConfig")
    CustomBaseResponse<Boolean> AddMallExtentionConfig(@Body AddMallExtentionConfigRequest request);



    @POST("/XiDiGangBI/GetCouponVerificationBIData")
    CustomBaseResponse<Boolean> GetCouponVerificationBIData(@Body GetCouponVerificationBIDataRequest request);


}
