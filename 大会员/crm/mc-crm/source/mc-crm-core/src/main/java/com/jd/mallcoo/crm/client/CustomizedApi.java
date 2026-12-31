package com.jd.mallcoo.crm.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.crm.client.vo.GetUpgradeRulesDTO;
import com.jd.mallcoo.crm.client.vo.GetUpgradeRulesRequest;
import com.jd.mallcoo.crm.openapi.contract.RiskUserAuditHistoryInsertRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.hibernate.validator.constraints.URL;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Url;

@RetrofitClient(baseUrl = "http://openapiext.crm.mallcoo.cn", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000)
public interface CustomizedApi {

    @POST
    ResultVO<BizResult<GetUpgradeRulesDTO>> getUpgradeRules(@Url String url, @Body GetUpgradeRulesRequest request);

    @POST("member/GetUpgradeRules")
    ResultVO<BizResult<GetUpgradeRulesDTO>> getUpgradeRules(@Body GetUpgradeRulesRequest request);
}
