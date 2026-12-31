package com.jd.paas.custom.api.core.client.yueyun;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.core.client.usercenter.dto.BonusReplenishRequest;
import com.jd.paas.custom.api.core.client.yueyun.dto.*;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 16:57
 * @Desc 悦云crm
 */
@RetrofitClient(baseUrl = "${yueyuncrm.service.url:http://yueyuncrm-service/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientYueYunCrm {
    /**
     * 用户认证信息
     * @param request
     * @return
     */
    @POST("api/v1/member/getUnionMemberInfo")
    YueYunBaseResponse<UnionMemberInfoDto> getUnionMemberInfo(@Body UnionMemberInfoRequest request);

    /**
     * 更新姓名
     * @param request
     * @return
     */
    @POST("web/member/UpdateMemberInfo")
    YueYunBaseResponse<UpdateMemberNameDto> updateMemberName(@Body UpdateMemberNameRequest request);

    /**
     * 更新姓名
     * @param request
     * @return
     */
    @POST("api/v1/member/updatevalidated")
    YueYunBaseResponse updateMemberValidated(@Body UpdateMemberValidatedRequest request);

    /**
     * 消费积分
     * @param request
     * @return
     */
    @POST("api/v1/trade/tradeScore")
    YueYunBaseResponse<ConsumeBonusDto> tradeScore(@Body TradeScoreRequest request);

    /**
     * 积分补录
     * @param request
     * @return
     */
    @POST("api/v1/score/replenish")
    YueYunBaseResponse<ConsumeBonusDto> replenish(@Body BonusReplenishRequest request);
}
