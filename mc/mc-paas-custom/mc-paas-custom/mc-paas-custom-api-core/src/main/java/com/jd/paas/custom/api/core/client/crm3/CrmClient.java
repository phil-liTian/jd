package com.jd.paas.custom.api.core.client.crm3;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.api.core.client.crm3.dto.CrmResponseModel;
import com.jd.paas.custom.api.core.client.crm3.dto.ExperienceCardGrantRequest;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * crm3
 */
@RetrofitClient(baseUrl = "${crm3.service.url:http://crm3.api.mp-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface CrmClient {
    /**
     * 发卡
     * @param request
     * @return
     */
    @POST("/experience/card/grant")
    CrmResponseModel<BizResult<Boolean>> grant(@Body ExperienceCardGrantRequest request);

    /**
     * 撤回发卡
     * @param request
     * @return
     */
    @POST("/experience/card/revoke")
    CrmResponseModel<BizResult<Boolean>> revoke(@Body ExperienceCardGrantRequest request);


}
