package com.jd.mallcoo.custom.core.client.common;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.common.dto.GetHolidayRequest;
import com.jd.mallcoo.custom.core.client.common.dto.GetHolidayResponse;
import com.jd.mallcoo.custom.core.client.dto.McBaseResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${common.service.url:http://common.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface CommonClient {

    @POST("Holiday/GetHoliday")
    McBaseResponse<GetHolidayResponse> GetHoliday(@Body GetHolidayRequest request);


}
