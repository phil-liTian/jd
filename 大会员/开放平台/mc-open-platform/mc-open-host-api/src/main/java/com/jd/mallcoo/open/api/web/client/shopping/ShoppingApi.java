package com.jd.mallcoo.open.api.web.client.shopping;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.open.api.web.client.shopping.request.*;
import com.jd.mallcoo.open.api.web.client.shopping.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 电商服务API客户端
 * 对应C#中的 ShoppingMall.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${shopping.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface ShoppingApi {

    /**
     * 获取父级分类列表
     */
    @POST("Category/Parent/GetList")
    ResultVO<List<CategoryDTO>> getParentCategoryList(@Body GetParentCategoryRequest request);

    /**
     * 获取子级分类列表
     */
    @POST("Category/Children/GetList")
    ResultVO<List<CategoryDTO>> getChildrenCategoryList(@Body GetChildrenCategoryRequest request);

    /**
     * 获取商品列表 返回销售价最低的sku价格
     */
    @POST("Product/SumPriceLowest/GetList")
    ResultVO<List<ProductListDTO>> getListForSumPriceLowest(@Body GetProductListRequest request);

    /**
     * 获取商品详情 返回销售价最低的sku价格
     */
    @POST("Product/SumPriceLowest/GetDetail")
    ResultVO<ProductDTO> getDetailForSumPriceLowest(@Body GetDetailRequest request);

    /**
     * 获取商品详情微信小程序太阳码
     */
    @POST("Product/GetWxShortCode")
    ResultVO<WxShortCodeDTO> getWxShortCode(@Body GetWxShortCodeRequest request);

    /**
     * 获取商品活动价格
     */
    @POST("Product/Activity/Price")
    ResultVO<List<ActivityPriceDTO>> getProductActivityPrice(@Body GetActivityPriceRequest request);
}