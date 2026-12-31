package com.jd.mallcoo.crm.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.crm.client.vo.RiskCheckResult;
import com.jd.mallcoo.crm.client.vo.RiskSettingResult;
import com.jd.mallcoo.crm.client.vo.RiskUserInsertRequest;
import com.jd.mallcoo.crm.openapi.contract.RiskCheckRequest;
import com.jd.mallcoo.crm.openapi.contract.RiskUserRecordInsertRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

import java.util.List;

/**
 * 风控中心api
 *
 * @author yuanchengman
 * @date 2020-12-22
 */
@RetrofitClient(baseUrl = "${crmrisk.api.url}", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000, poolName = "crmrisk")
//@Intercept(handler = TraceInterceptor.class, include = {"/**"})
public interface CrmRiskApi {
    /**
     * 新增异常用户（进入待审核列表）
     *
     * @param request
     * @return
     */
    @POST("/riskuseraudithistory/insert")
    ResultVO<BizResult> insertRiskUser(@Body RiskUserInsertRequest request);

    /**
     * 异常检查（开卡、消费、积分等）
     *
     * @param request
     * @return
     */
    @POST("/riskcheck")
    ResultVO<BizResult<RiskCheckResult>> riskCheck(@Body RiskCheckRequest request);

    /**
     * 查询风控基础设置-集团层
     * @param groupId
     * @return
     */
    @GET("/getrisksetting")
    ResultVO<BizResult<RiskSettingResult>> getRiskSetting(@Query("groupId") Long groupId);

    /**
     * 新增异常用户
     *
     * @param request
     * @return
     */
    @POST("/riskuser/insert")
    ResultVO<BizResult> riskuserInsert(@Body RiskUserRecordInsertRequest request);
}
