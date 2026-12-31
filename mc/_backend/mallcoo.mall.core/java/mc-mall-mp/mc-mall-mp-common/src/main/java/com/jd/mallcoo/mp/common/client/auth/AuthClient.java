package com.jd.mallcoo.mp.common.client.auth;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.auth.dto.request.*;
import com.jd.mallcoo.mp.common.client.auth.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 认证服务客户端
 * 对应 C#: MPUserIdentity.AuthService.Client.AuthAPIClient
 */
@RetrofitClient(baseUrl = "${auth.service.url:http://auth.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface AuthClient {

    /**
     * 根据ID获取CMS用户
     */
    @POST("Auth/GetCmsUserByID")
    ClientResponse<CmsUserModel> getCmsUserByID(@Body GetCmsUserByIDRequest request);

    /**
     * 检查权限
     */
    @POST("Auth/HavePermission")
    ClientResponse<Boolean> havePermission(@Body HavePermissionRequest request);

    /**
     * 检查是否为超级管理员
     */
    @POST("Auth/IsSuperModelAdmin")
    ClientResponse<Boolean> isSuperModelAdmin(@Body IsSuperModelAdminRequest request);

    /**
     * 获取用户权限
     */
    @POST("Auth/GetUserPermission")
    ClientResponse<List<PermissionModel>> getUserPermission(@Body GetUserPermissionRequest request);

    /**
     * 检查用户名是否存在
     */
    @POST("Auth/UserNameIsExists")
    ClientResponse<Boolean> userNameIsExists(@Body UserNameIsExistsRequest request);

    /**
     * 根据名称获取CMS用户
     */
    @POST("Auth/GetCMSUserByName")
    ClientResponse<CmsUserModel> getCMSUserByName(@Body GetCMSUserByNameRequest request);

    /**
     * 根据名称获取所有CMS用户
     */
    @POST("Auth/GetAllCMSUserByName")
    ClientResponse<List<CmsUserModel>> getAllCMSUserByName(@Body GetAllCMSUserByNameRequest request);

    /**
     * 根据手机号获取所有CMS用户
     */
    @POST("Auth/GetAllCMSUserByMobile")
    ClientResponse<List<CmsUserModel>> getAllCMSUserByMobile(@Body GetAllCMSUserByMobileRequest request);

    /**
     * 根据名称获取角色
     */
    @POST("Auth/GetRoleByName")
    ClientResponse<RoleModel> getRoleByName(@Body GetRoleByNameRequest request);

    /**
     * 检查手机号是否存在
     */
    @POST("Auth/UserMobileIsExists")
    ClientResponse<Boolean> userMobileIsExists(@Body UserMobileIsExistsRequest request);

    /**
     * 插入CMS用户
     */
    @POST("Auth/CmsUserInsert")
    ClientResponse<Boolean> cmsUserInsert(@Body CmsUserInsertRequest request);

    /**
     * 登出
     */
    @POST("Auth/Logout")
    ClientResponse<Boolean> logout(@Body LogoutRequest request);
}