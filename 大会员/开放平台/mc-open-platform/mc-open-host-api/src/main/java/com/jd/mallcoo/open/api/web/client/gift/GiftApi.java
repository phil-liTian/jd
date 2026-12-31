package com.jd.mallcoo.open.api.web.client.gift;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.gift.request.*;
import com.jd.mallcoo.open.api.web.client.gift.response.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 礼品服务API客户端
 */
@RetrofitClient(baseUrl = "${gift.service.url}")
@Intercept(handler = OpenApiSignInterceptor.class)
@Intercept(handler = TraceInterceptor.class)
public interface GiftApi {

    /**
     * 获取礼品分类列表
     */
    @POST("GiftManager/GetGiftCategoryList")
    ResultVO<List<GiftCategoryModel>> getCategoryList(@Body GiftCategoryRequest request);

    /**
     * 获取礼品列表
     */
    @POST("GiftManager/GetGiftInfoList")
    ResultVO<List<GiftInfoModel>> getList(@Body GiftInfoListRequest request);

    /**
     * 获取礼品详情
     */
    @POST("GiftManager/GetGiftInfoDetail")
    ResultVO<GiftDetailModel> get(@Body GiftInfoDetailRequest request);

    /**
     * 新增用户套餐限制
     */
    @POST("CouponPackage/AddUserPackageLimt")
    ResultVO<Void> addUserPackageLimit(@Body AddUserPackageLimitRequest request);
}