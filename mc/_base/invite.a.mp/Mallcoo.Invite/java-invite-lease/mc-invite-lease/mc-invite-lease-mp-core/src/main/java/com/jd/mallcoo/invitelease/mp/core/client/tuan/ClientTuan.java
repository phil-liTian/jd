package com.jd.mallcoo.invitelease.mp.core.client.tuan;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.invitelease.mp.core.client.base.BaseMcAPIResponse;
import com.jd.mallcoo.invitelease.mp.core.client.tuan.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;

import java.util.List;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${tuan.service.url:http://tuan.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface ClientTuan {
    /**
     *根据TuanIds获取团购列表
     * @param request
     * @return
     */
    @POST("Tuan/GetTuanListByIds")
    BaseMcAPIResponse<TuanListResult> GetTuanListByIds(@Body GetTuanListByIdsRequest request);

    /**
     * 团购分类
     * @return
     */
    @POST("Tuan/GetCategorys")
    BaseMcAPIResponse<List<CategoryResult>> GetCategorys(@Body GetCategorysRequest request);

    /**
     * 添加营销活动用户额外购买机会
     * @return
     */
    @POST("Tuan/AddUserExtraBuyChance")
    BaseMcAPIResponse AddUserExtraBuyChance(@Body AddUserBuyChanceRequest request);

    /**
     * 获取团购限时活动列表
     * @param request
     * @return
     */
    @POST("Tuan/GetGoodsLimitChanceActivityList")
    BaseMcAPIResponse<GetGoodsLimitActivityListResponse> GetGoodsLimitChanceActivityList(@Body GetGoodsLimitActivityListRequest request);
}
