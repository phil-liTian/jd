package com.jd.mallcoo.custom.mpcore.client.shopping;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.shopping.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
@RetrofitClient(baseUrl = "${shopping.service.url:http://shopping.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ShoppingClient {

    /**
     * 根据Ids查询商品信息
     * @param request
     * @return
     */
    @POST("Product/GetDetailList")
    McBaseResponse<List<GetProductDetailDto>> GetDetailList(@Body GetDetailListRequest request);

    /**
     * 获取商场商户列表
     * @param request
     * @return
     */
    @POST("Mall/Shop/GetList")
    McBaseResponse<List<GetShopInfoDto>> GetShopList(@Body GetShopListRequest request);


    /**
     * 获取商品集合（返回spu）
     * @param request
     * @return
     */
    @POST("/Product/GetSpuList")
    McBaseResponse<GetProductListResponse> GetProductList(@Body GetProductListRequest request);

    /**
     * 获取一级分类
     * @param request
     * @return
     */
    @POST("/Category/Parent/GetList")
    McBaseResponse<List<CategoryDto>> GetParentCategoryList(@Body GetParentCategoryList request);

}

