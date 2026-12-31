package com.jd.mallcoo.custom.core.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.mall.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${mallv1.service.url:http://mall.service.mallcoo.cn/}")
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

    /**
     * 获取商场业态列表
     * @param request 请求参数，包含MallID
     * @return 业态列表
     */
    @POST("Mall/GetMallCategoryList")
    public ResponseModel<List<MallCategoryModel>> GetMallCategoryList(@Body GetMallCateListRequest request);


    @POST("/Shop/GetShopInfoByID")
    ResponseModel<GetShopInfoByIDModel> getShopInfoByID(@Body GetShopInfoByIDRequest request);

    /**
     * 获取商场业态列表
     * @param request
     * @return
     */
    @POST("/Mall/GetMallCategoryListV2")
    ResponseModel<List<MallCategoryV2Model>> getMallCategoryListV2(@Body GetMallCategoryListV2Request request);

    /**
     * 新增业态
     * @param request
     * @return
     */
    @POST("/Mall/InsertMallCategory")
    ResponseModel<MallCategoryV2Model> InsertMallCategory(@Body InsertMallCateRequest request);

    /**
     * 更新业态
     * @param request
     * @return
     */
    @POST("/Mall/UpdateMallCategory")
    ResponseModel<MallCategoryV2Model> UpdateMallCategory(@Body UpdateMallCateRequest request);

    @POST("Shop/GetShopList")
    ResponseModel<List<ShopInfoModel>> GetShopList(@Body GetShopListRequest request);

    @POST("Shop/GetShopPageList")
    ResponseModel<List<ShopInfoModel>> GetShopPageList(@Body GetShopPageListRequest request);
}
