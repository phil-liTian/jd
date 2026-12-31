package com.jd.mallcoo.custom.core.client.cmx;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.cmx.dto.AccountManagerDto;
import com.jd.mallcoo.custom.core.client.cmx.dto.GetAccountManagerByUserIdRequest;
import com.jd.mallcoo.custom.core.client.dto.BaseResponseModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:07
 * @desc : 客户经理
 */
@RetrofitClient(baseUrl = "${cmx.service.url:http://cmx-service-mallcoo-cn.mp/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientCmx {

    /**
     * 查询用户对应的客户经理
     * @param request
     * @return
     */
    @POST("CM/Manager/GetUserManager")
    BaseResponseModel<AccountManagerDto> GetUserManager(@Body GetAccountManagerByUserIdRequest request);

}
