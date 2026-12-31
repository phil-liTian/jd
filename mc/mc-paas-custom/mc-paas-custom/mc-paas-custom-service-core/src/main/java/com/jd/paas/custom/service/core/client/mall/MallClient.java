package com.jd.paas.custom.service.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.service.core.client.mall.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${mall.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MallClient {
    @POST("Mall/GetMallInfo")
    public ResponseModel<MallInfoModel> GetMallInfo(@Body GetMallInfoRequest request);

    @POST("Mall/GetMallInfoList")
    public ResponseModel<List<MallInfoSimModel>> GetMallInfoList(@Body GetMallInfoListRequest request);

    @POST("Shop/GetShopInfo")
    public ResponseModel<ShopInfoModel> GetShopInfo(@Body GetShopInfoRequest request);

    //
    // 摘要:
    //     根据商户ID集合，获取其对应的商户基本信息集合【异步】
    //
    // 参数:
    //   request:
    @POST("Shop/GetShopListByIDs")
    public ResponseModel<GetShopListByIDsResponse> GetShopListByIDs(@Body GetShopListByIDsRequest request);

    @POST("/Region/GetRegionListByName")
    public ResponseModel<List<RegionModel>> GetRegionListByName(@Body GetRegionListByNameRequest request);

    @POST("/Region/GetRegionListBySubsetID")
    public ResponseModel<List<RegionModel>> GetRegionListBySubsetID(@Body GetRegionListBySubsetIDRequest request);

    @POST("/Mall/GetGroupMallList")
    public ResponseModel<MallInfoSimpleListModel> GetGroupMallList(@Body GetGroupMallRequest request);

}
