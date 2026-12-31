package com.jd.paas.custom.service.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.mall.dto.GetShopInfoRequest;
import com.jd.paas.custom.service.core.client.mall.dto.ShopInfoModel;
import com.jd.paas.custom.service.core.client.user.dto.UserBaseResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author penghaiqing3
 * @Date 2025/3/3 11:52
 * @Desc TODO
 */
@RetrofitClient(baseUrl = "${mall.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientMall {
    @POST("Shop/GetShopInfo")
    public UserBaseResponse<ShopInfoModel> GetShopInfo(@Body GetShopInfoRequest request);
}
