package com.jd.mallcoo.open.contract.proxy.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.contract.proxy.request.GetMemberRequest;
import com.jd.mallcoo.open.contract.proxy.request.GetUserRequest;
import com.jd.mallcoo.open.contract.proxy.response.UserInfoDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 会员服务
 */
@RetrofitClient(baseUrl = "${user.service.url}", poolName = "userService")
@Intercept(handler = TraceInterceptor.class)
public interface UserServiceApi {

    /**
     * 获取用户信息
     */
    @POST("/User/GetUserForOpen")
    ResultVO<UserInfoDTO> getUserForOpen(@Body GetUserRequest request);

    /**
     * 获取会员信息
     */
    @POST("/CRMSync/GetMemberState")
    ResultVO<UserInfoDTO> getMember(@Body GetMemberRequest request);

    /**
     * 获取用户信息
     */
    @POST("/User/GetUser")
    ResultVO<UserInfoDTO> getUser(@Body GetUserRequest request);

}
