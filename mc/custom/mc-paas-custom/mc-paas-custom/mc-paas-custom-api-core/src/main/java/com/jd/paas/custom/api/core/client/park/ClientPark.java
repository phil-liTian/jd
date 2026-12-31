package com.jd.paas.custom.api.core.client.park;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.core.client.mall.dto.MallResponseModel;
import com.jd.paas.custom.api.core.client.park.dto.GetFreeSpaceNumByMallIDRequest;
import com.jd.paas.custom.api.core.client.park.dto.GetFreeSpaceNumByMallIDResponse;
import com.jd.paas.custom.api.core.client.park.dto.ParkInfoDto;
import com.jd.paas.custom.api.core.client.park.dto.ParkResponseModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${park.service.url:http://park.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientPark {
   //
    @POST("park/GetFreeSpaceNumByMallID")
    ParkResponseModel<List<GetFreeSpaceNumByMallIDResponse>> GetFreeSpaceNumByMallID(@Body GetFreeSpaceNumByMallIDRequest request);

    @POST("Park/List")
    MallResponseModel<List<ParkInfoDto>> GetParkList(@Body BaseMallIdRequest request);
}
