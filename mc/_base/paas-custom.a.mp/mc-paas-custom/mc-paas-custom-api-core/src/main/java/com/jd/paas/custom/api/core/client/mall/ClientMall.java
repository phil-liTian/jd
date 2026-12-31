package com.jd.paas.custom.api.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.core.client.mall.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${mall.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientMall {
    @POST("Mall/GetMallInfo")
    MallResponseModel<MallInfoModel> GetMallInfo(@Body GetMallInfoRequest request);

    @POST("Shop/GetShopInfo")
    MallResponseModel<ShopInfoModel> GetShopInfo(@Body GetShopInfoRequest request);
}
