package com.jd.mallcoo.crm.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.crm.contract.response.dto.RiskSettingResultDTO;
import com.jd.mallcoo.crm.openapi.contract.RiskUserRecordInsertRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

/**
 * 风控中心api
 *
 * @author yuanchengman
 * @date 2020-12-14
 */
@RetrofitClient(baseUrl = "${crmrisk.api.url}", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000, poolName = "crmrisk")
//@Intercept(handler = TraceInterceptor.class, include = {"/**"})
public interface RiskControlApi {
    /**
     * 新增异常用户
     *
     * @param request
     * @return
     */
    @POST("/riskuser/insert")
    ResultVO<BizResult> insertRiskUser(@Body RiskUserRecordInsertRequest request);

    /**
     * 查询风控基础设置-集团层
     * @param groupId
     * @return
     */
    @GET("/getrisksetting")
    ResultVO<BizResult<RiskSettingResultDTO>> getRiskSetting(@Query("groupId") Long groupId);
}
