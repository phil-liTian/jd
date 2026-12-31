package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.auth.AuthClient;
import com.jd.mallcoo.mp.common.client.auth.dto.request.HavePermissionRequest;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.auth.AuthorityRequest;
import com.jd.mallcoo.mp.user.contract.auth.dto.PermissionDTO;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;

import java.util.*;

/**
 * 基础控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.BaseController
 *
 * @author mallcoo
 */
public abstract class BaseController {

    protected static final Logger logger = LoggerFactory.getLogger(BaseController.class);

    @Autowired
    private AuthApiClientProxy authApiClientProxy;

    /**
     * 获取当前用户身份
     *
     * @return 用户身份上下文
     */
    protected CMSUserDTO getCurrentUser() {
        return AuthContextUtil.getCurrentUser();
    }


    /**
     * 获取当前登录用户ID
     *
     * @return 用户ID
     */
    protected Long getCurrentUserId() {
        CMSUserDTO identity = getCurrentUser();
        if (identity != null ) {
            return identity.getId();
        }
        return null;
    }

    /**
     * 获取当前登录用户名
     *
     * @return 用户名
     */
    protected String getCurrentUserName() {
        CMSUserDTO identity = getCurrentUser();
        if (identity != null) {
            return identity.getName();
        }
        return null;
    }

    /**
     * 获取当前登录用户昵称
     *
     * @return 用户昵称
     */
    protected String getCurrentUserNickName() {
        CMSUserDTO identity = getCurrentUser();
        if (identity != null) {
            String nickName = identity.getNickName();
            return nickName != null && !nickName.isEmpty() ? nickName : identity.getName();
        }
        return null;
    }

    /**
     * 获取当前商场ID
     *
     * @return 商场ID
     */
    protected Long getCurrentMallId() {
        CMSUserDTO identity = getCurrentUser();
        if (identity != null) {
            return CollectionUtils.isEmpty(identity.getMallIdList())?
                    0L:identity.getMallIdList().get(0);
        }
        return 0L;
    }

    /**
     * 获取当前用户可管理的商场ID列表
     *
     * @return 商场ID列表
     */
    protected List<Long> getCurrentUserMallIDList() {
        CMSUserDTO identity = getCurrentUser();
        if (identity != null) {
            return identity.getMallIdList();
        }
        return new ArrayList<>();
    }

    /**
     * 判断当前用户是否为店铺用户
     * 注意：具体实现需根据实际CMSUserDTO结构确认
     *
     * @return 是否为店铺用户
     */
    protected boolean isShopUser() {
        // 店铺用户Type可能是2
        return isUserType(2);
    }

    /**
     * 判断当前用户是否为商场平台用户
     * 注意：具体实现需根据实际CMSUserDTO结构确认
     *
     * @return 是否为商场平台用户
     */
    protected boolean isMallPlatform() {
        // 商场平台用户Type可能是1
        return isUserType(1);
    }

    /**
     * 判断当前用户是否为指定类型
     *
     * @param userType 用户类型
     * @return 是否为指定类型
     */
    private boolean isUserType(Integer userType) {
        CMSUserDTO identity = getCurrentUser();
        if (identity != null) {
            Integer currentType = identity.getUserType();
            return currentType != null && currentType.equals(userType);
        }
        return false;
    }

    /**
     * 判断当前用户是否为内部用户
     *
     * @return 是否为内部用户
     */
    protected boolean isInnerUser() {
        CMSUserDTO identity = getCurrentUser();
        if (identity != null) {
            return identity.getUserType() == 1;
        }
        return false;
    }

    /**
     * 判断当前用户是否为超级管理员
     *
     * @return 是否为超级管理员
     */
    protected boolean isSuperAdmin() {
        CMSUserDTO identity = getCurrentUser();
        if (identity != null) {
            return identity.isSupperAdmin();
        }
        return false;
    }

    /**
     * 检查当前用户是否有指定权限
     *
     * @param permission 权限标识
     * @return 是否有权限
     */
    protected boolean hasPermission(String permission) {
        // 超级管理员拥有所有权限
        if (isSuperAdmin()) {
            return true;
        }
        
        CMSUserDTO identity = getCurrentUser();
        if (identity != null) {
            return authApiClientProxy.appointHasPermission(identity.getId()+"", permission, null);
        }
        return false;
    }

    /**
     * 返回成功的ApiResponse
     *
     * @param data 数据
     * @param <T>  数据类型
     * @return ApiResponse
     */
    protected <T> ApiResponse<T> success(T data) {
        return ApiResponse.success(data);
    }

    /**
     * 返回失败的ApiResponse
     *
     * @param message 错误消息
     * @param <T>     数据类型
     * @return ApiResponse
     */
    protected <T> ApiResponse<T> fail(String message) {
        return ApiResponse.fail(message);
    }

    /**
     * 返回失败的ApiResponse
     *
     * @param code    错误码
     * @param message 错误消息
     * @param <T>     数据类型
     * @return ApiResponse
     */
    protected <T> ApiResponse<T> fail(int code, String message) {
        return ApiResponse.fail(code, message);
    }
}
