package com.jd.mallcoo.open.api.web.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.api.web.client.mall.request.MallApplicationRequest;
import com.jd.mallcoo.open.api.web.client.mall.request.GetMallCateListRequest;
import com.jd.mallcoo.open.api.web.client.mall.request.GetMallCateListV2Request;
import com.jd.mallcoo.open.api.web.client.mall.request.InsertMallCateRequest;
import com.jd.mallcoo.open.api.web.client.mall.request.UpdateMallCateRequest;
import com.jd.mallcoo.open.api.web.client.mall.request.UpdateMallCategoryListRequest;
import com.jd.mallcoo.open.api.web.client.mall.response.MallApplicationResponse;
import com.jd.mallcoo.open.api.web.client.mall.response.MallCategoryModel;
import com.jd.mallcoo.open.api.web.model.mall.AddShopFieldRequest;
import com.jd.mallcoo.open.api.web.model.mall.AddShopFieldResponse;
import com.jd.mallcoo.open.api.web.model.mall.GetShopInfoRequest;
import com.jd.mallcoo.open.api.web.model.mall.GetShopListRequest;
import com.jd.mallcoo.open.api.web.model.mall.GetShopPageListRequest;
import com.jd.mallcoo.open.api.web.model.mall.MallCategoryV2Model;
import com.jd.mallcoo.open.api.web.model.mall.ShopInfoResponse;
import com.jd.mallcoo.open.api.web.model.mall.ShopModelRequest;
import com.jd.mallcoo.open.api.web.model.mall.UpdateShopFieldRequest;
import com.jd.mallcoo.open.api.web.model.mall.UpdateShopFieldResponse;
import com.jd.mallcoo.open.api.web.model.mall.UpdateShopListRequest;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * Mall服务API客户端
 */
@RetrofitClient(baseUrl = "${mall.service.url}", poolName = "mallservice")
@Intercept(handler = TraceInterceptor.class)
public interface MallApi {

    /**
     * 获取商户列表
     */
    @POST("Shop/GetShopList")
    ResultVO<List<ShopInfoResponse>> getShopList(@Body GetShopListRequest request);

    /**
     * 获取商户分页列表
     */
    @POST("Shop/GetShopPageList")
    ResultVO<List<ShopInfoResponse>> getShopPageList(@Body GetShopPageListRequest request);

    /**
     * 获取商户信息
     */
    @POST("Shop/GetShopInfo")
    ResultVO<ShopInfoResponse> getShopInfo(@Body GetShopInfoRequest request);

    /**
     * 更新商户列表
     */
    @POST("Shop/UpdateShopList")
    ResultVO<Void> updateShopList(@Body UpdateShopListRequest request);

    /**
     * 更新商户字段
     */
    @POST("Shop/UpdateShopField")
    ResultVO<Void> updateShopField(@Body ShopModelRequest request);

    /**
     * 新增商户
     */
    @POST("Shop/AddShopField")
    ResultVO<AddShopFieldResponse> addShopField(@Body AddShopFieldRequest request);

    /**
     * 更新商户字段 V2
     */
    @POST("Shop/UpdateShopFieldV2")
    ResultVO<UpdateShopFieldResponse> updateShopFieldV2(@Body UpdateShopFieldRequest request);

    /**
     * 获取商场业态列表
     */
    @POST("Mall/GetMallCategoryList")
    ResultVO<List<MallCategoryModel>> getMallCategoryList(@Body GetMallCateListRequest request);

    /**
     * 获取商场业态列表V2
     */
    @POST("Mall/GetMallCategoryListV2")
    ResultVO<List<MallCategoryV2Model>> getMallCategoryListV2(@Body GetMallCateListV2Request request);

    /**
     * 更新商场业态列表
     */
    @POST("Mall/UpdateMallCategoryList")
    ResultVO<Void> updateMallCategoryList(@Body UpdateMallCategoryListRequest request);

    /**
     * 新增商场业态
     */
    @POST("Mall/InsertMallCategory")
    ResultVO<MallCategoryV2Model> insertMallCategory(@Body InsertMallCateRequest request);

    /**
     * 更新商场业态
     */
    @POST("Mall/UpdateMallCategory")
    ResultVO<MallCategoryV2Model> updateMallCategory(@Body UpdateMallCateRequest request);

    /**
     * 创建商场申请工单
     */
    @POST("Mall/CreateMallApplication")
    ResultVO<MallApplicationResponse> createMallApplication(@Body MallApplicationRequest request);
}
