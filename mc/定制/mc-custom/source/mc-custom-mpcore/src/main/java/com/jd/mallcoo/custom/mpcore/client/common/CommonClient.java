package com.jd.mallcoo.custom.mpcore.client.common;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.common.dto.GetHolidayRequest;
import com.jd.mallcoo.custom.mpcore.client.common.dto.GetHolidayResponse;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMpAPIResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${common.service.url:http://common.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface CommonClient {

    @POST("Holiday/GetHoliday")
    BaseMpAPIResponse<GetHolidayResponse> GetHoliday(@Body GetHolidayRequest request);


}
