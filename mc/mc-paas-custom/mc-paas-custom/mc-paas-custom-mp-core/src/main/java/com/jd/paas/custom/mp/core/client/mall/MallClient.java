package com.jd.paas.custom.mp.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mall.contract.mpapi.GetMallInfoRequest;
import com.jd.paas.custom.mp.core.client.mall.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${mall.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MallClient {
    @POST("Shop/GetShopList")
    public MallResponseModel<List<ShopInfoModel>> GetShopList(@Body GetShopInfoRequest request);

    @POST("Mall/GetMallInfo")
    public MallResponseModel<MallInfoModel> GetMallInfo(@Body GetMallInfoRequest request);
}
