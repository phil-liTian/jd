package com.jd.mallcoo.cardvoucher.client.auth;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.ConditionalClientOnProperty;
import com.jd.mallcoo.cardvoucher.client.auth.dto.request.*;
import com.jd.mallcoo.cardvoucher.client.auth.dto.response.*;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Query;

/**
 * MP后台认证授权客户端
 * 对应C#: Mc.MPUserIdentity.AuthService.Client.AuthAPIClient
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${auth.service.url:http://auth.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
@ConditionalClientOnProperty(name = "auth.service.url")
public interface AuthClient {

    /**
     * 根据ID获取CMS用户
     * @return CMS用户信息
     */
    @POST("user/getById")
    ResultVO<CMSUserDTO> getCmsUserByID(@Query("userId") long userId);

    /**
     * 判断是否有权限
     * @param request 请求参数
     * @return 权限结果
     */
    @POST("Permission/HavePermission")
    ResultVO<HavePermissionResponse> havePermission(@Body HavePermissionRequest request);

    /**
     * 判断指定权限
     * @return 权限结果
     */
    @POST("permission/appointHasPermission")
    ResultVO<Boolean> appointHavePermission(@Query("userId") long userID,@Query("permissionName")String permissionName,@Query("siteID") int siteID);

    /**
     * 根据权限名获取用户名列表
     * @param request 请求参数
     * @return 用户名列表
     */
    @POST("Permission/GetNameListByPermissionName")
    ResultVO<GetNameListByPermissionNameResponse> getNameListByPermissionName(@Body GetNameListByPermissionNameRequest request);

    /**
     * 是否超级管理员
     * @param request 请求参数
     * @return 结果
     */
    @POST("User/IsSuperModelAdmin")
    ResultVO<IsSuperModelAdminResponse> isSuperModelAdmin(@Body IsSuperModelAdminRequest request);

    /**
     * 获取用户权限
     * @param request 请求参数
     * @return 用户权限
     */
    @POST("Permission/GetUserPermission")
    ResultVO<GetUserPermissionResponse> getUserPermission(@Body GetUserPermissionRequest request);

    /**
     * 用户名是否存在
     * @param request 请求参数
     * @return 结果
     */
    @POST("User/UserNameIsExists")
    ResultVO<UserNameIsExistsResponse> userNameIsExists(@Body UserNameIsExistsRequest request);

    /**
     * 根据用户名获取CMS用户
     * @param request 请求参数
     * @return CMS用户信息
     */
    @POST("CmsUser/GetCMSUserByName")
    ResultVO<GetCMSUserByNameResponse> getCMSUserByName(@Body GetCMSUserByNameRequest request);

    /**
     * 根据名称获取角色
     * @param request 请求参数
     * @return 角色信息
     */
    @POST("Role/GetRoleByName")
    ResultVO<GetRoleByNameResponse> getRoleByName(@Body GetRoleByNameRequest request);

    /**
     * 用户手机是否存在
     * @param request 请求参数
     * @return 结果
     */
    @POST("User/UserMobileIsExists")
    ResultVO<UserMobileIsExistsResponse> userMobileIsExists(@Body UserMobileIsExistsRequest request);

    /**
     * 插入CMS用户
     * @param request 请求参数
     * @return 结果
     */
    @POST("CmsUser/CmsUserInsert")
    ResultVO<CmsUserInsertResponse> cmsUserInsert(@Body CmsUserInsertRequest request);

    /**
     * 登出
     * @param request 请求参数
     * @return 结果
     */
    @POST("User/Logout")
    ResultVO<LogoutResponse> logout(@Body LogoutRequest request);
}