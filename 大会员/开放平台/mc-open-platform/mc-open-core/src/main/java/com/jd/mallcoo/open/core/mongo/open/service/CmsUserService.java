package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.mp.user.auth.AuthHelper;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.open.contract.proxy.client.UserServiceApi;
import com.jd.mallcoo.open.contract.proxy.request.GetMemberRequest;
import com.jd.mallcoo.open.contract.proxy.request.GetUserRequest;
import com.jd.mallcoo.open.contract.proxy.response.UserInfoDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.servlet.http.HttpServletRequest;

/**
 * 用户服务
 *
 * @author zhangzhiheng19
 */
@Service
public class CmsUserService {

    /**
     * 后台用户服务
     */
    @Autowired
    private AuthApiClientProxy authApiClientProxy;

    /**
     * C端用户服务
     */
    @Autowired
    private UserServiceApi userService;

    /**
     * 获取后台用户，根据token信息获取用户信息
     *
     * @param request
     * @return
     */
    public CMSUserDTO getCmsUserByToken(HttpServletRequest request) {

        String token = AuthHelper.getToken(request);
        if (StringUtils.isBlank(token)) {
            return null;
        }

        return authApiClientProxy.getUser(token);
    }

    /**
     * 获取后台用户，根据token信息获取用户信息
     *
     * @param token
     * @return
     */
    public CMSUserDTO getCmsUserByToken(String token) {

        if (StringUtils.isBlank(token)) {
            return null;
        }

        return authApiClientProxy.getUser(token);
    }

    /**
     * 获取后台用户，根据用户id信息获取用户信息
     *
     * @param userId
     * @return
     */
    public CMSUserDTO getCmsUserById(String userId) {

        return authApiClientProxy.getUserById(userId);
    }

    /**
     * 根据项目id和用户id获取用户
     *
     * @param mallId
     * @param userId
     * @return
     */
    public UserInfoDTO getUserForOpen(Long mallId, Long userId) {

        GetUserRequest getUserForOpenRequest = new GetUserRequest();
        getUserForOpenRequest.setUserId(userId);
        getUserForOpenRequest.setMallId(mallId);
        var userForOpenResult = userService.getUserForOpen(getUserForOpenRequest);
        if (userForOpenResult == null || userForOpenResult.code != 1) {
            return null;
        }

        var userForOpen = userForOpenResult.data;
        return userForOpen;
    }

    /**
     * 根据项目id和用户id获取用户
     *
     * @param mallId
     * @param userId
     * @return
     */
    public UserInfoDTO getUser(Long mallId, Long userId) {

        GetUserRequest getUserRequest = new GetUserRequest();
        getUserRequest.setUserId(userId);
        getUserRequest.setMallId(mallId);
        var resultVO = userService.getUser(getUserRequest);
        if (resultVO == null || resultVO.code != 1) {
            return null;
        }

        var userInfoDTO = resultVO.data;
        return userInfoDTO;
    }

    /**
     * 根据项目id和token获取用户
     *
     * @param token
     * @return
     */
    public UserInfoDTO getUserByToken(String token) {

        GetMemberRequest getMemberRequest = new GetMemberRequest();
        getMemberRequest.setToken(token);
        var resultVO = userService.getMember(getMemberRequest);
        if (resultVO == null || resultVO.code != 1) {
            return null;
        }

        return resultVO.data;
    }

}
