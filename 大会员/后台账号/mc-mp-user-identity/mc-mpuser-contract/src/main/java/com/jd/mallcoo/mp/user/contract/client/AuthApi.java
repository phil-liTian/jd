package com.jd.mallcoo.mp.user.contract.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mp.user.contract.*;
import com.jd.mallcoo.mp.user.contract.crm2.*;
import retrofit2.http.*;

import java.util.Map;

@RetrofitClient(baseUrl = "${user.api.url}", poolName = "auth")
public interface AuthApi {
    @GET("user/get")
    GetCMSUserResponse getUser(@Query("_token") String token);

    @GET("user/get")
    GetCMSUserResponseType getUser4Crm2(@Query("_token") String token);

    @POST("authConfig/getByTicket")
    ValidatePasswordResponse validatePassword(@Body ValidatePasswordRequest request);


    @POST("authConfig/getByTicket")
    ValidatePasswordResponseType validatePassword4Crm2(@Body ValidatePasswordRequest request);

    @GET("platform/getInfo")
    GetPlatformInfoResponse getPlatformInfo(@QueryMap Map<String, Long> options);

    @GET("platform/getInfo")
    GetPlatformInfoResponseType getPlatformInfo4Crm2(@QueryMap Map<String, Long> options);

    @GET("permission/appointHasPermission")
    GetPermissionResponse hasPermission(@QueryMap Map<String, Object> options);

    @GET("permission/appointHasPermission")
    GetPermissionResponseType hasPermission4Crm2(@QueryMap Map<String, Object> options);


    @POST("/permission/getuserpermission")
    GetPermissionByTokenResponseType getPermissionByToken(@Query("_token") String token,@Body GetPermissionByTokenRequestType request);

    @GET("user/isDataControl")
    boolean isDataControl(@QueryMap Map<String, Object> options);
}
