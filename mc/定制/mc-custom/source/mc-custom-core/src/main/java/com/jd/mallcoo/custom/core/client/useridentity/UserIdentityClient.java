package com.jd.mallcoo.custom.core.client.useridentity;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.useridentity.dto.AvailableIdentityTypeDTO;
import com.jd.mallcoo.custom.core.client.useridentity.dto.AvailableIdentityTypeRequest;
import com.jd.mallcoo.custom.core.client.useridentity.dto.EffectiveIdentityDTO;
import com.jd.mallcoo.custom.core.client.useridentity.dto.EffectiveIdentityRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 用户身份服务客户端（C端）
 *
 * 调用 useridentity-service.core-usercenter 获取身份类型和用户有效身份
 */
@RetrofitClient(baseUrl = "${useridentity.service.url:http://useridentity-service.core-usercenter}")
@Intercept(handler = TraceInterceptor.class)
public interface UserIdentityClient {

    /**
     * 查询集团所有可用身份类型
     */
    @POST("/api/v1/identity/types/available")
    BizResult<List<AvailableIdentityTypeDTO>> getAvailableIdentityTypes(@Body AvailableIdentityTypeRequest request);

    /**
     * 按用户查询有效身份
     */
    @POST("/api/v1/identity/query/effective/by-user")
    BizResult<List<EffectiveIdentityDTO>> queryEffectiveIdentityByUser(@Body EffectiveIdentityRequest request);
}
