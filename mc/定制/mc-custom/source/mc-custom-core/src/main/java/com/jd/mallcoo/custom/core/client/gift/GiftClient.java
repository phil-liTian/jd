package com.jd.mallcoo.custom.core.client.gift;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;

import com.jd.mallcoo.custom.core.client.gift.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${custom.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface GiftClient {
    @POST("/api/gift/giftmanager/GetGiftCategoryList")
    GiftCategoryResponse GetGiftCategoryList(@Body GiftCategoryRequest request);

    @POST("/api/gift/GiftManager/GetGiftInfoList")
    GiftInfoListResponse GetList(@Body GiftInfoListRequest request);

    @POST("/api/gift/GiftManager/GetGiftInfoDetail")
    ResponseModel<GiftInfoDetailModel> GetGiftInfoDetail(@Body GiftInfoDetailRequest request);

    @POST("/api/gift/GiftManager/GiftOrderDetailByRefID")
    ResponseModel<GiftOrderDetailByRefIDResponse> GiftOrderDetailByRefID(@Body GiftOrderDetailByRefIDRequest request);


    @POST("/api/gift/GiftManager/GetGiftInfosByGiftInfoIdLst")
    ResponseModel<List<GetGiftInfosByGiftInfoIdLstResponse>> GetGiftInfosByGiftInfoIdLst(@Body GetGiftInfosByIDListRequest request);

}