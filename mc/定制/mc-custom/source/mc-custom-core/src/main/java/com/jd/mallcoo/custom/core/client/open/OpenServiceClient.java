package com.jd.mallcoo.custom.core.client.open;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.dto.McBaseResponse;
import com.jd.mallcoo.custom.core.client.open.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${open.service.url:http://open.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface OpenServiceClient {

    @POST("Third/v1/GetThirdCode/ByShopID")
    McBaseResponse<List<GetThirdCodeRes>> GetThirdCodeByShopID(@Body GetThirdCodeByShopIDParam param);


    /**
     * 根据DevShopId查询猫酷商户id
     * @param param
     * @return
     */
    @POST("Third/v1/GetShopID/ByThirdCode")
    McBaseResponse<Long> GetShopIDByThirdCode(@Body GetShopIDByThirdCodeParam param);
    @POST("Developers/GetListExist")
    McBaseResponse<List<GetListExistResponse>> GetListExist(@Body GetListExistRequest param);
}
