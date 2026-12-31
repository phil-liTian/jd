package com.jd.mallcoo.mp.common.client.mall;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.mall.dto.request.*;
import com.jd.mallcoo.mp.common.client.mall.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 商场服务客户端
 * 对应 C#: Mc.Mall.Client.APIClient
 */
@RetrofitClient(baseUrl = "${mall.service.url:http://mall.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MallClient {

    /**
     * 获取系统功能选项列表
     */
    @POST("/Sysfunction/GetSysFuncOptionList")
    ResultVO<List<SysFuncOptionModel>> getSysFuncOptionList(@Body GetSysFuncOptionListRequest request);

    /**
     * 更新系统功能资源
     * 对应C#: UpdateSysfunctionRes，返回资源ID列表
     */
    @POST("Sysfunction/UpdateSysfunctionRes")
    ResultVO<List<Long>> updateSysfunctionRes(@Body UpdateSysfunctionResRequest request);

    /**
     * 获取系统功能资源列表
     */
    @POST("/Sysfunction/GetSysfunctionResList")
    ResultVO<List<SysfunctionResModel>> getSysfunctionResList(@Body GetSysfunctionResListRequest request);

    /**
     * 获取系统功能URL
     */
    @POST("Sysfunction/GetSysfunctionUrl")
    ResultVO<SysfunctionModel> getSysfunctionUrl(@Body GetSysfunctionUrlRequest request);

    /**
     * 获取系统功能URL列表
     */
    @POST("Sysfunction/GetSysfunctionUrlList")
    ResultVO<List<SysfunctionModel>> getSysfunctionUrlList(@Body GetSysfunctionUrlListRequest request);

    /**
     * 获取商场信息
     */
    @POST("Mall/GetMallInfo")
    ClientResponse<MallInfoModel> getMallInfo(@Body GetMallInfoRequest request);

    /**
     * 根据子集ID获取区域列表
     */
    @POST("Mall/GetRegionListBySubsetID")
    ClientResponse<List<RegionModel>> getRegionListBySubsetID(@Body GetRegionListRequest request);

    /**
     * 根据父ID获取区域列表
     */
    @POST("/Region/GetRegionListByParentID")
    ResultVO<List<RegionModel>> getRegionListByParentID(@Body GetRegionListRequest request);
}