package com.jd.mallcoo.mp.common.client.shopping;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.shopping.response.CategoryCustomerModel;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.request.*;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

import java.util.List;

@RetrofitClient(baseUrl = "${shopping.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ShoppingClient {

    @GET("Chosen/GetProductChosenCategory")
    ResultVO<List<CategoryCustomerModel>> getProductChosenCategory(@Query("mallId") Long mallId);

    /**
     * 获取商品精选分类
     * @param request 分类请求
     * @return 精选分类列表
     */
    @POST("ShoppingMall/GetProductChosenCategory")
    ClientResponse<List<ProductChosenCategoryModel>> getProductChosenCategory(@Body GetProductChosenCategoryRequest request);

    /**
     * 获取分类精选
     * @param request 分类请求
     * @return 分类精选列表
     */
    @GET("Category/GetCustomerCategory")
    ResultVO<List<CategoryChosenModel>> getCategoryChosen(@Query("mallId") Long mallId);

    /**
     * 获取商户列表
     * 对应C#: MallShopApi/GetShopList
     */
    @POST("MallShopApi/GetShopList")
    ClientResponse<List<MallShopResponse>> getShopList(@Body MallShopRequest request);

    /**
     * 获取商品库列表
     * 对应C#: MallProductApi/GetProductChangels
     */
    @POST("MallProductApi/GetProductChangels")
    ClientResponse<List<ProductChannelResponse>> getProductChannels(@Body ProductChannelRequest request);

    /**
     * 获取商品列表
     * 对应C#: MallProductApi/GetProductList
     */
    @POST("MallProductApi/GetProductList")
    ClientResponse<PageData<ShoppingProductResponse>> getProductList(@Body ShoppingProductRequest request);

}
