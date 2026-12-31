package com.jd.mallcoo.invitelease.api.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.invitelease.api.core.client.mall.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${mallv1.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MallClient {
    @POST("Mall/GetMallInfo")
    public ResponseModel<MallInfoModel> GetMallInfo(@Body GetMallInfoRequest request);

    @POST("Shop/GetBatchShops")
    public ResponseModel<BatchShopsModel> GetBatchShops(@Body GetBatchShopsRequest request);

    @POST("Shop/GetShopListByIDs")
    public ResponseModel<GetShopListByIDsResponse> GetShopListByIDs(@Body GetShopListByIDsRequest request);


    @POST("Shop/GetShopInfo")
    public ResponseModel<ShopInfoModel> GetShopInfo(@Body GetShopInfoRequest request);

    @POST("Shop/GetShopList")
    public ResponseModel<List<ShopInfoModel>> GetShopList(@Body GetShopInfoRequest request);

    /**
     * 获取业态
     * @param request
     * @return
     */
    @POST("Mall/GetMallCategoryList")
    public ResponseModel<List<MallCategoryModel>> GetMallCategoryList(@Body GetMallCateListRequest request);

    /**
     * 获取业态V2
     * @param request
     * @return
     */
    @POST("Mall/GetMallCategoryListV2")
    public ResponseModel<List<MallCategoryV2Model>>  GetMallCategoryListV2(@Body GetMallCategoryListV2 request);

    /**
     * 获取集团商场列表
     * @param request
     * @return
     */
    @POST("/Mall/GetGroupMallList")
    public ResponseModel<MallInfoSimpleModelList> GetGroupMallList(@Body GetGroupMallRequest request);

    @POST("/Mall/GetAllMallList")
    ResponseModel<List<GetMallListModel>> getMallList();

    /**
     * 获取省市区
     * @param request
     * @return
     */
    @POST("/Region/GetRegionListByParentID")
    ResponseModel<List<RegionModel>> getRegionListByParentID(@Body GetRegionSubSetRequest request);
}
