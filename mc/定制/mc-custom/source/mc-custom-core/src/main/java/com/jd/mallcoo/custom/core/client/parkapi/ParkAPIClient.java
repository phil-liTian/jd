package com.jd.mallcoo.custom.core.client.parkapi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.core.client.parkapi.dto.GetUserInfoByPlateNoRequest;
import com.jd.mallcoo.custom.core.client.parkapi.dto.GetUserInfoByPlateNoResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${park.api.url:https://m-t.mallcoo.cn/api/park/}")
@Intercept(handler = TraceInterceptor.class)
public interface ParkAPIClient {


    @POST("BindCar/GetUserInfoByPlateNo")
    CustomBaseResponse<GetUserInfoByPlateNoResponse> getUserInfoByPlateNo(@Body GetUserInfoByPlateNoRequest param);

}
