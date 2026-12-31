package com.jdd.mallcoo.crm.risk.control.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PermissionDTO;
import com.jdd.mallcoo.risk.control.common.vo.ResultVO3;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-30
 */
@RetrofitClient(baseUrl = "${user.api.url}", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000)
//@Intercept(handler = TraceInterceptor.class, include = {"/**"})
public interface UserV2Api {
    /**
     * 通过token查询用户的信息
     *
     * @param token
     * @return
     */
    @GET("/user/get")
    ResultVO3<CMSUserDTO> getCurrentUser(@Query("_token") String token);

    /**
     * 查询权限列表
     *
     * @param token
     * @return
     */
    @POST("/Permission/GetUserPermission")
    ResultVO3<List<PermissionDTO>> getPermissions(@Query("_token") String token);
}
