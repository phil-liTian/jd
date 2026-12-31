package com.jd.mallcoo.custom.mpcore.client.gift;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${custom.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface GiftClient {
    @POST("/api/gift/giftmanager/GetGiftCategoryList")
    GiftCategoryResponse GetGiftCategoryList(@Body GiftCategoryRequest request);

    @POST("/api/gift/GiftManager/GetGiftInfoList")
    GiftInfoListResponse GetList(@Body GiftInfoListRequest request);

    @POST("/api/gift/GiftManager/GetGiftInfoDetail")
    ResponseModel<GiftInfoDetailModel> GetGiftInfoDetail(@Body GiftInfoDetailRequest request);

    /**
     * 查询列表
     * @param request
     * @return
     */
    @POST("/api/gift/GiftManager/GetGiftList")
    GiftListResponse GetGiftList(@Body GiftListRequest request);

    /**
     * 查询详情
     * @param request
     * @return
     */
    @POST("/api/gift/GiftManager/GetGiftDetail")
    GiftDetailResponse GetGiftDetail(@Body GiftDetailRequest request);
}
