package com.jd.mallcoo.mp.user.contract.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mp.user.contract.GetCrmSmsConfigRequest;
import com.jd.mallcoo.mp.user.contract.GetCrmSmsConfigResponse;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${crm.service.url}", poolName = "crm")
public interface CrmApi {
    @POST("getSmsSenderConfig")
    GetCrmSmsConfigResponse getSmsSenderConfig(@Body GetCrmSmsConfigRequest request);
}
