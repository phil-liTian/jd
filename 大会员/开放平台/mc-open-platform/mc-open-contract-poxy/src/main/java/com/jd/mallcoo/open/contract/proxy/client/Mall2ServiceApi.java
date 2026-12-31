package com.jd.mallcoo.open.contract.proxy.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.dto.v1.ShopThirdCodeDTO;
import com.jd.mallcoo.open.contract.proxy.request.GetShopInfoRequest;
import com.jd.mallcoo.open.contract.proxy.request.GetThirdShopCodeRequest;
import com.jd.mallcoo.open.contract.proxy.response.ShopDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${mall.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface Mall2ServiceApi {

    /**
     * 获取商家详情信息
     */
    @POST("/shop/getShopInfo")
    ResultVO<BizResult<ShopDTO>> getShopInfo(@Body GetShopInfoRequest request);

    @POST("shop/getThirdShopCode")
    ResultVO<BizResult<ShopThirdCodeDTO>> getThirdShopCode(@Body GetThirdShopCodeRequest request);
}
