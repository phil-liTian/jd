package com.jd.mallcoo.crm.contract.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.GroupDTO;
import com.jd.mallcoo.crm.contract.response.dto.ProjectDTO;
import com.jd.mallcoo.crm.contract.response.dto.ResProjectDTO;
import com.jd.mallcoo.crm.contract.response.dto.ShopDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${crm.service.url}", poolName = "crm")
public interface CrmServiceClient {

    @POST("getGroups")
    ResultVO<BizResult<List<GroupDTO>>> getGroups(@Body GetGroupsRequest request);

    @POST("getProjectByGroupIds")
    ResultVO<BizResult<List<ProjectDTO>>> getProjectByGroupIds(@Body GetProjectByGroupIdsRequest request);

    @POST("getSingleProjectList")
    ResultVO<BizResult<List<ProjectDTO>>> getSingleProject(@Body GetSingleProjectRequest request);

    @POST("getAllMallList")
    ResultVO<BizResult<List<ResProjectDTO>>> getAllMallList();

    @POST("getMallListByIds")
    ResultVO<BizResult<List<ResProjectDTO>>> getMallListByIds(@Body GetMallListByIdsRequest request);

    @POST("getMallById")
    ResultVO<BizResult<ResProjectDTO>> getMallById(@Body GetMallByIdRequest request);

    @POST("getShopById")
    ResultVO<BizResult<ShopDTO>> getShopById(@Body GetShopByIdRequest request);

    @POST("getShopListByIds")
    ResultVO<BizResult<List<ShopDTO>>> getShopListByIds(@Body GetShopListByIdsRequest request);

    @POST("getShopListByMallIds")
    ResultVO<BizResult<List<ShopDTO>>> getShopListByMallIds(@Body GetShopListByMallIdsRequest request);
}
