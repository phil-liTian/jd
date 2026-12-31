package com.jd.mallcoo.crm.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.request.consume.ConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.openapi.contract.MaxAuditBonusRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.math.BigDecimal;
import java.util.List;

@RetrofitClient(baseUrl = "${crm.api.url}", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000, poolName = "crm")
//@Intercept(handler = TraceInterceptor.class, include = {"/**"})
public interface CrmServiceApi {

    @POST("changeUserMobile")
    ResultVO<BizResult<Boolean>> changeUserMobile(@Body ChangeUserMobileRequest request);

    @POST("changeUserMobileCheck")
    ResultVO<BizResult<Boolean>> changeUserMobileCheck(@Body ChangeUserMobileCheckRequest request);

    @POST("consume")
    ResultVO<BizResult<ConsumeDTO>> consume(@Body ConsumeRequest request);

    @POST("register")
    ResultVO<BizResult<MemberDTO>> register(@Body RegisterRequest request);

    @POST("updateUserInfo")
    ResultVO<BizResult<Boolean>> updateUserInfo(@Body UpdateUserInfoRequest request);

    @POST("modifyMemberBonus")
    ResultVO<BizResult<ModifyMemberBonusDTO>> modifyMemberBonus(@Body ModifyMemberBonusRequest request);

    /**
     * 退货退积分
     *
     * @param request
     * @return
     */
    @POST("returnConsume")
    ResultVO<BizResult<ReturnConsumeDTO>> returnConsume(@Body ReturnConsumeRequest request);

    /**
     * 异常积分审核
     *
     * @param request
     * @return
     */
    @POST("auditBonus")
    ResultVO<BizResult> auditBonus(@Body AuditBonusRequest request);

    /**
     * 获取异常消费积分可得到的最大积分
     *
     * @return
     */
    @POST("getMaxAuditBonus")
    ResultVO<BizResult<BigDecimal>> getMaxAuditBonus(@Body MaxAuditBonusRequest request);

    @POST("getProjectByGroupIds")
    ResultVO<BizResult<List<ProjectDTO>>> getProjectByGroupIds(@Body GetProjectByGroupIdsRequest request);

    /**
     * 消费积分作废
     *
     * @param request
     * @return
     */
    @POST("/consbonus/discard")
    ResultVO<BizResult> consumeDiscard(@Body com.jd.mallcoo.crm.contract.request.DiscardConsBonusHistoryRequest request);

    /**
     * 查询用户资料修改记录
     *
     * @param request
     * @return
     */
    @POST("/getUserInfoChangeHistory")
    ResultVO<BizResult<Page<UserInfoChangeHistoryDTO>>> getUserInfoChangeHistory(@Body GetUserInfoChangeHistoryRequest request);

    /**
     * 查询用户资料修改记录明细
     *
     * @param request
     * @return
     */
    @POST("/getUserInfoChangeItems")
    ResultVO<BizResult<Page<UserInfoChangeItemDTO>>> getUserInfoChangeItems(@Body GetUserInfoChangeItemRequest request);
}
