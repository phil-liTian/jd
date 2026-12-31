package com.jd.mallcoo.mp.user.contract.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mp.user.contract.auth.AuthorityRequest;
import com.jd.mallcoo.mp.user.contract.auth.GetUserListByMIdRequest;
import com.jd.mallcoo.mp.user.contract.auth.ModifyUserInfoRequest;
import com.jd.mallcoo.mp.user.contract.auth.dto.*;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PlatformDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.*;

import java.util.List;
import java.util.Map;

@RetrofitClient(baseUrl = "${user.api.url}", poolName = "auth")
public interface AuthApi {

    @GET("user/get")
    ResultVO<CMSUserDTO> getUser(@Query("_token") String token);

    @GET("user/isEffective")
    ResultVO<Boolean> isEffective(@Query("_token") String token);

    @GET("user/getById")
    ResultVO<CMSUserDTO> getUserById(@Query("userId") String userId);

    @GET("user/getUserByName")
    ResultVO<CMSUserDTO> getUserByName(@Query("userName") String userName);

    @GET("user/getUserDetail")
    ResultVO<CMSUserDetailDTO> getUserDetailById(@Query("userId") String userId);

    @POST("user/getUserListByMId")
    ResultVO<BasePageModel<CMSUserDTO>> getUserListByMid(@Body GetUserListByMIdRequest request);

    @POST("user/cmsUserAdd")
    ResultVO<Long> cmsUserAdd(@Body CMSUserDTO user);

    @POST("user/cmsUserAdd2")
    ResultVO<Long> cmsUserAdd2(@Body CMSUserDTO user);

    @POST("user/modifyUserInfo")
    ResultVO<Boolean> modifyUserInfo(@Body ModifyUserInfoRequest request);

    @GET("user/clearToken")
    ResultVO<Boolean> logOut(@Query("_token") String token);

    @GET("user/isSuperAdmin")
    ResultVO<Boolean> isSuperAdmin(@Query("userId") String userId, @Query("roleId") String roleId);

    @GET("maintenance/getByMallId")
    ResultVO<Boolean> getMaintenanceByMallId(@Query("mallId") Long mallId);

    @GET("platform/getInfo")
    ResultVO<PlatformDTO> getPlatformInfo(@QueryMap Map<String, Long> options);

    @GET("permission/hasPermission")
    ResultVO<Boolean> hasPermission(@QueryMap Map<String, Object> options);

    @GET("permission/appointHasPermission")
    ResultVO<Boolean> appointHasPermission(@QueryMap Map<String, Object> options);

    @GET("permission/getUserPermission")
    ResultVO<List<PermissionDTO>> getUserPermission(@Query("_token") String token, @Query("siteId") long siteId);

    @POST("permission/getUserAuthorityListBySiteIdList")
    ResultVO<List<AuthorityDTO>> getUserAuthorityListBySiteIdList(@Body AuthorityRequest request, @Query("_token") String token);

    @POST("permission/getUserAuthorityList")
    ResultVO<List<AuthorityDTO>> getUserAuthorityList(@Body AuthorityRequest request, @Query("_token") String token);

    @POST("user/isDataControl")
    ResultVO<Boolean> isDataControl(@QueryMap Map<String, Object> options);

    @GET("scanCode/callBackScanMpUserCode")
    ResultVO<WeixinContentDTO> callBackScanMpUserCode();
}
