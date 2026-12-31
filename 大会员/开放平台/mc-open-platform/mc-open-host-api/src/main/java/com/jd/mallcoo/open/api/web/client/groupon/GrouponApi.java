package com.jd.mallcoo.open.api.web.client.groupon;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.groupon.request.*;
import com.jd.mallcoo.open.api.web.client.groupon.response.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 团购服务API客户端
 * 对应C#中的 Mc.Tuan.Service.Client.APIClient
 */
@RetrofitClient(baseUrl = "${groupon.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface GrouponApi {

    /**
     * 获取团购分类列表
     */
    @POST("Tuan/GetCategorys")
    ResultVO<List<GrouponCategoryDto>> getCategorys(@Body GetCategoryListRequest request);

    /**
     * 获取团购列表
     */
    @POST("Tuan/GetList")
    ResultVO<GetTuanListResponse> getList(@Body GetTuanListRequest request);

    /**
     * 获取团购详情
     */
    @POST("Tuan/GetTuan")
    ResultVO<TuanDetailModel> getTuan(@Body TuanDetailRequest request);

    /**
     * 增加用户额外购买机会
     */
    @POST("Tuan/AddUserExtraBuyChance")
    ResultVO<Void> addUserExtraBuyChance(@Body AddUserBuyChanceRequest request);
}