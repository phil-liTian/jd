package com.jd.mallcoo.mp.user.auth.client.proxy;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.auth.AuthorityRequest;
import com.jd.mallcoo.mp.user.contract.auth.GetUserListByMIdRequest;
import com.jd.mallcoo.mp.user.contract.auth.ModifyUserInfoRequest;
import com.jd.mallcoo.mp.user.contract.auth.dto.*;
import com.jd.mallcoo.mp.user.contract.client.AuthApi;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PlatformDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import retrofit2.http.Query;

import javax.annotation.Resource;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

/**
 * @author zzc
 */
@Component
public class AuthApiClientProxy {

    private static final Logger logger = LoggerFactory.getLogger(AuthApiClientProxy.class);
    @Value("${site.id:0}")
    private Long defaultSiteId;

    @Resource
    private AuthApi authApi;

    //region 用户

    /**
     * 获取当前登录用户
     *
     * @param token 登录用户Token
     * @return 登录用户信息
     */
    public CMSUserDTO getUser(String token) {
        try {
            var response = authApi.getUser(token);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("getCMSUserErr", ex);
            return null;
        }
    }

    /**
     * 验证是否登录
     */
    public Boolean isLogin() {
        try {
            var response = authApi.isEffective(AuthContextUtil.getToken());
            return Optional.ofNullable(response).orElse(new ResultVO<>()).code == 1;
        } catch (Exception ex) {
            logger.error("isEffective", ex);
            return null;
        }
    }

    /**
     * 用户ID查询用户
     *
     * @param userId 用户Id
     * @return 用户信息
     */
    public CMSUserDTO getUserById(String userId) {
        try {
            var response = authApi.getUserById(userId);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("getUserById", ex);
            return null;
        }
    }

    /**
     * 用户名查询用户
     *
     * @param userName 用户名（账号）
     * @return 用户信息
     */
    public CMSUserDTO getUserByName(String userName) {
        try {
            var response = authApi.getUserByName(userName);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("getUserByName", ex);
            return null;
        }
    }

    /**
     * 查询用户详细信息
     *
     * @param userId 用户Id
     * @return 用户详细信息（包含角色、权限点）
     */
    public CMSUserDetailDTO getUserDetailById(String userId) {
        try {
            var response = authApi.getUserDetailById(userId);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("getUserDetailById", ex);
            return null;
        }
    }

    /**
     * 分页查询用户
     *
     * @param request 查询请求
     * @return 用户列表
     */
    public BasePageModel<CMSUserDTO> getUserListByMid(GetUserListByMIdRequest request) {
        try {
            var response = authApi.getUserListByMid(request);
            return Optional.ofNullable(response).orElse(new ResultVO<BasePageModel<CMSUserDTO>>()).data;
        } catch (Exception ex) {
            logger.error("getUserListBymid", ex);
            return null;
        }
    }

    /**
     * 新增用户
     *
     * @param user 新用户信息
     * @return 新用户Id
     */
    public Long cmsUserAdd(CMSUserDTO user) {
        try {
            var response = authApi.cmsUserAdd(user);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("cmsUserAdd", ex);
            return 0L;
        }
    }

    /**
     * 新增用户2
     *
     * @param user 新用户信息
     * @return 新用户Id
     */
    public Long cmsUserAdd2(CMSUserDTO user) {
        try {
            var response = authApi.cmsUserAdd2(user);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("cmsUserAdd2", ex);
            return 0L;
        }
    }

    /**
     * 更新用户信息
     *
     * @param request 更新请求
     */
    public boolean modifyUserInfo(ModifyUserInfoRequest request) {
        try {
            var response = authApi.modifyUserInfo(request);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).code == 1;
        } catch (Exception ex) {
            logger.error("modifyUserInfo", ex);
            return false;
        }
    }

    /**
     * 退出登录
     */
    public boolean logOut() {
        try {
            var response = authApi.logOut(AuthContextUtil.getToken());
            return Optional.ofNullable(response).orElse(new ResultVO<>()).code == 1;
        } catch (Exception ex) {
            logger.error("logOut", ex);
            return false;
        }
    }

    /**
     * 判断用户是否超级管理员或运营管理员
     *
     * @param userId 用户Id
     * @param roleId 判断超管传1  判断运营管理员传2
     */
    public boolean isSuperAdmin(@Query("userId") String userId, @Query("roleId") String roleId) {
        try {
            var response = authApi.isSuperAdmin(userId, roleId);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).code == 1;
        } catch (Exception ex) {
            logger.error("isSuperAdmin", ex);
            return false;
        }
    }
    //endregion

    /**
     * 判断商场维保信息
     *
     * @param mallId 商场ID
     * @return true维保正常  false维保到期
     */
    public boolean getMaintenanceByMallId(Long mallId) {
        try {
            var response = authApi.getMaintenanceByMallId(mallId);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).code == 1;
        } catch (Exception ex) {
            logger.error("getMaintenanceByMallId", ex);
            return false;
        }
    }

    /**
     * 查询平台信息
     *
     * @param shopId  商户id
     * @param mallId  商场id
     * @param groupId 集团id
     * @return 平台信息
     */
    public PlatformDTO getPlatformInfo(long shopId, long mallId, long groupId) {
        Map<String, Long> map = new HashMap<>();
        map.put("shopId", shopId);
        map.put("mallId", mallId);
        map.put("mgroupId", groupId);
        PlatformDTO platform = null;
        try {
            var response = authApi.getPlatformInfo(map);
            platform = Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("getPlatformInfoErr", ex);
        }
        return platform;
    }

    /**
     * 判断用户否有权限
     *
     * @param token          用户Token
     * @param permissionName 权限名称
     */
    public boolean hasPermission(String token, String permissionName, String siteId) {
        Map<String, Object> map = new HashMap<>(3);
        map.put("_token", token);
        map.put("permissionName", permissionName);
        map.put("siteId", getSiteId(siteId));
        try {
            var response = authApi.hasPermission(map);
            response = Optional.ofNullable(response).orElse(new ResultVO<>());
            return response.code.equals(1);
        } catch (Exception ex) {
            logger.error("hasPermissionErr", ex);
            return false;
        }
    }

    /**
     * 判断指定用户否有权限
     *
     * @param userId         用户Id
     * @param permissionName 权限名称
     */
    public boolean appointHasPermission(String userId, String permissionName, String siteId) {
        Map<String, Object> map = new HashMap<>(3);
        map.put("userId", userId);
        map.put("permissionName", permissionName);
        map.put("siteId", getSiteId(siteId));
        try {
            var response = authApi.appointHasPermission(map);
            response = Optional.ofNullable(response).orElse(new ResultVO<>());
            return response.code.equals(1) && response.data.equals(true);
        } catch (Exception ex) {
            logger.error("hasPermissionErr", ex);
            return false;
        }
    }

    /**
     * 查询用户所拥有的权限点
     *
     * @param siteId 所属站点 可传0
     * @return 权限点列表
     */
    public List<PermissionDTO> getUserPermission(String siteId) {
        try {
            var response = authApi.getUserPermission(AuthContextUtil.getToken(), getSiteId(siteId));
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("getUserPermission", ex);
            return null;
        }
    }

    public List<AuthorityDTO> getUserAuthorityListBySiteIdList(AuthorityRequest request) {
        try {
            var response = authApi.getUserAuthorityListBySiteIdList(request, AuthContextUtil.getToken());
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("getUserAuthorityListBySiteIdList", ex);
            return null;
        }
    }

    public List<AuthorityDTO> getUserAuthorityList(AuthorityRequest request) {
        try {
            var response = authApi.getUserAuthorityListBySiteIdList(request, AuthContextUtil.getToken());
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("getUserAuthorityList", ex);
            return null;
        }
    }

    public boolean isDataControl(long userId, int businessId) {
        try {
            Map<String, Object> map = new HashMap<>();
            map.put("userId", userId);
            map.put("businessId", businessId);
            var response = authApi.isDataControl(map);
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("isDataControl", ex);
            return false;
        }
    }

    public WeixinContentDTO callBackScanMpUserCode() {
        try {
            var response = authApi.callBackScanMpUserCode();
            return Optional.ofNullable(response).orElse(new ResultVO<>()).data;
        } catch (Exception ex) {
            logger.error("callBackScanMpUserCode", ex);
            return null;
        }
    }

    private Long getSiteId(String siteId) {
        if (StringUtils.isBlank(siteId)) {
            return defaultSiteId;
        }
        try {
            return Long.valueOf(siteId);
        } catch (Exception ex) {
            return defaultSiteId;
        }
    }
}
