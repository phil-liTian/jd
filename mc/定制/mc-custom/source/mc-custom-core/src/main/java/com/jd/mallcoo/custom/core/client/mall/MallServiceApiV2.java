package com.jd.mallcoo.custom.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.mall.dto.AddShopRequestV2Request;
import com.jd.mallcoo.custom.core.client.mall.dto.UpdateCategoryStatusRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.UpdateCategoryStatusResponse;
import com.jd.mallcoo.custom.core.client.mall.dto.UpdateShopInfoV2Request;
import com.jd.mallcoo.mallservice.contract.service.AddShopRequest;
import com.jd.mallcoo.mallservice.contract.service.dto.ShopSimDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.ApiOperation;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(
        baseUrl = "${mall.service.url}"
)
public interface MallServiceApiV2 extends com.jd.mallcoo.mallservice.contract.client.MallServiceApi {

    @ApiOperation("修改商家信息")
    @POST("shop/updateShopInfo")
    ResultVO<BizResult<ShopSimDTO>> updateShopInfoV2(@Body UpdateShopInfoV2Request var1);



    @ApiOperation("更新商场业态状态")
    @POST("/mall/category/updateCategoryStatus")
    ResultVO<BizResult<UpdateCategoryStatusResponse>> updateCategoryStatus(@Body UpdateCategoryStatusRequest var1);


    @ApiOperation("新增商家")
    @POST("shop/addShop")
    ResultVO<BizResult<ShopSimDTO>> addShopV2(@Body AddShopRequestV2Request var1);
}
