package com.jd.mallcoo.invitelease.api.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.invitelease.api.core.client.mall.dto.*;
import com.jd.mallcoo.invitelease.api.core.client.mall.dto.ResponseModel;
import com.jd.mallcoo.invitelease.api.core.client.mall.dto.ShopSimDTO;
import com.jd.mallcoo.mallservice.contract.client.MallServiceApi;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import io.swagger.annotations.ApiOperation;
import retrofit2.http.Body;
import retrofit2.http.POST;


@RetrofitClient(baseUrl = "${mall.service.url:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface Mall2Client extends MallServiceApi {

    @POST("shop/addShop")
    public ResponseModel<BizResult<ShopSimDTO>> AddShop(@Body AddShopRequest request);

    @POST("shop/updateShopInfo")
    public ResponseModel<BizResult<ShopSimDTO>> UpdateShopInfo(@Body UpdateShopRequest request);


    @ApiOperation("修改商家信息")
    @POST("shop/updateShopInfo")
    ResultVO<BizResult<com.jd.mallcoo.mallservice.contract.service.dto.ShopSimDTO>> updateShopInfoV2(@Body UpdateShopInfoV2Request var1);



    @ApiOperation("更新商场业态状态")
    @POST("/mall/category/updateCategoryStatus")
    ResultVO<BizResult<UpdateCategoryStatusResponse>> updateCategoryStatus(@Body UpdateCategoryStatusRequest var1);


}


