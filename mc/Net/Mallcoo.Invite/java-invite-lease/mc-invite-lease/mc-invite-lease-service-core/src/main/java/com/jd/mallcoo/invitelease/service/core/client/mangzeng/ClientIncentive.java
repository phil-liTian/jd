package com.jd.mallcoo.invitelease.service.core.client.mangzeng;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.invitelease.service.core.client.base.BaseMcAPIResponse;
import com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto.*;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 满赠规则客户端接口
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
@RetrofitClient(baseUrl = "${incentive.service.url:http://incentive.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientIncentive {
    
    /**
     * 获取满赠规则列表，支持分页
     * @param request 获取满赠规则基本信息列表入参查询DTO
     * @return 满赠规则基本信息列表DTO
     */
    @POST("IncentiveRule/V1/GetRuleInfoList")
    BaseMcAPIResponse<GetRuleInfoListResponse> GetRuleInfoList(@Body GetRuleInfoListRequest request);

    /**
     * 单次发放用户额外参与机会
     * @param request 发放额外参与机会入参DTO
     * @return 发放用户额外参与机会接口返回值DTO
     */
    @POST("ExtraChance/V1/SendChance")
    BaseMcAPIResponse<SendChanceResponse> SendChance(@Body SendChanceRequest request);
}
