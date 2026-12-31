package com.jd.mallcoo.cardvoucher.mp.website.core;

import com.jd.mallcoo.cardvoucher.client.auth.AuthClient;
import com.jd.mallcoo.cardvoucher.client.auth.dto.request.*;
import com.jd.mallcoo.cardvoucher.client.auth.dto.response.*;
import com.jd.mallcoo.cardvoucher.enums.CodeEnum;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

/**
 * 登录检查工具类
 * 提供用户登录状态检查和权限验证相关的方法
 */
@Slf4j
@Component
public class CheckLoginUtil {

    @Autowired
    private AuthClient authClient;
//
//    /**
//     * 是否登录
//     *
//     * @return true-已登录，false-未登录
//     */
//    public boolean isLogin() {
//        return WebSiteAuth.isLogin();
//    }
//
//    /**
//     * 获取登录用户
//     *
//     * @return 登录用户信息
//     */
//    public CMSUserDTO getLoginUser() {
//        return WebSiteAuth.getLoginUser();
//    }
//
//    /**
//     * 获取用户token
//     *
//     * @return 用户token
//     */
//    public String getToken() {
//        return WebSiteAuth.getToken();
//    }

    /**
     * 根据ID查询用户
     *
     * @param userId 用户ID
     * @return 用户信息
     */
    public CMSUserDTO getUserByID(Long userId) {
//        GetCmsUserByIDRequest request = new GetCmsUserByIDRequest();
//        request.setUserId(userId);
        ResultVO<CMSUserDTO> result = authClient.getCmsUserByID(userId);
        if (result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null) {
            // 这里需要转换响应到CMSUserDTO，简化处理
            log.info("获取用户成功，userId: {}", userId);
            return result.data; // 简化处理，实际需要转换
        }
        log.warn("获取用户失败，userId: {}", userId);
        return null;
    }

    /**
     * 判断当前用户是否有权限（多个权限，满足任一即可）
     *
     * @param permissionName 权限列表
     * @return true-有权限，false-无权限
     */
    public boolean isHasPermission(String... permissionName) {
        String permissionStr = String.join(",", permissionName);
        HavePermissionRequest request = new HavePermissionRequest();
        request.setPermissionName(permissionStr);
        request.setSiteId(6);
        ResultVO<HavePermissionResponse> result = authClient.havePermission(request);
        return result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null && result.getData().getHasPermission();
    }

    /**
     * 判断指定用户是否有权限
     *
     * @param userID         用户ID
     * @param permissionName 权限名称
     * @param siteID         站点ID，默认为6
     * @return true-有权限，false-无权限
     */
    public boolean isAppointHasPermission(Long userID, String permissionName, Integer siteID) {
        if (siteID == null) {
            siteID = 6;
        }
        AppointHavePermissionRequest request = new AppointHavePermissionRequest();
        request.setUserId(userID);
        request.setPermissionName(permissionName.toString());
        request.setSiteId(siteID);
        ResultVO<Boolean> result = authClient.appointHavePermission(userID,permissionName,siteID);
        return result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null && result.getData().equals(true);
    }

    /**
     * 判断当前用户是否有权限（单个权限）
     *
     * @param permissionName 权限名称
     * @return true-有权限，false-无权限
     */
    public boolean isHasPermission(PermissionList permissionName) {
        return isHasPermission(permissionName);
    }

    /**
     * 根据权限名称获取名称列表
     *
     * @param permissionName 权限列表
     * @return 名称列表
     */
    public List<String> getNameListByPName(String... permissionName) {
        String permissionStr = String.join(",", (CharSequence[]) permissionName);
        GetNameListByPermissionNameRequest request = new GetNameListByPermissionNameRequest();
        request.setPermissionList(permissionStr);
        request.setSiteId(6);
        ResultVO<GetNameListByPermissionNameResponse> result = authClient.getNameListByPermissionName(request);
        if (result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null) {
            return result.getData().getUserNameList();
        }
        return new ArrayList<>();
    }

    /**
     * 判断用户是否超级管理员
     *
     * @param userId 用户ID
     * @param rid    角色ID，默认为0
     * @return true-是超级管理员，false-不是
     */
    public boolean isSupperAdmin(Long userId, Long rid) {
        if (rid == null) {
            rid = 0L;
        }
        IsSuperModelAdminRequest request = new IsSuperModelAdminRequest();
        request.setUserId(userId);
        request.setRoleId(rid);
        ResultVO<IsSuperModelAdminResponse> result = authClient.isSuperModelAdmin(request);
        return result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null && result.getData().getIsSuperAdmin();
    }

    /**
     * 获取用户权限列表
     *
     * @return 权限列表
     */
    public List<PermissionsModel> getUserPermission() {
        GetUserPermissionRequest request = new GetUserPermissionRequest();
        request.setSiteId(6);
        ResultVO<GetUserPermissionResponse> result = authClient.getUserPermission(request);
        if (result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null) {
            // 这里需要转换响应到PermissionsModel列表，简化处理
            return new ArrayList<>();
        }
        return new ArrayList<>();
    }

    /**
     * 判断用户名是否存在
     *
     * @param userName 用户名
     * @return true-存在，false-不存在
     */
    public boolean isUserNameExists(String userName) {
        UserNameIsExistsRequest request = new UserNameIsExistsRequest();
        request.setUserName(userName);
        ResultVO<UserNameIsExistsResponse> result = authClient.userNameIsExists(request);
        return result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null && result.getData().getExists();
    }

    /**
     * 根据用户名查询用户
     *
     * @param userName 用户名
     * @return 用户信息
     */
    public CMSUserDTO getUserByName(String userName) {
        GetCMSUserByNameRequest request = new GetCMSUserByNameRequest();
        request.setUserName(userName);
        ResultVO<GetCMSUserByNameResponse> result = authClient.getCMSUserByName(request);
        if (result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null) {
            // 这里需要转换响应到CMSUserDTO，简化处理
            log.info("获取用户成功，userName: {}", userName);
            return null; // 简化处理，实际需要转换
        }
        log.warn("获取用户失败，userName: {}", userName);
        return null;
    }

    /**
     * 根据角色名称查询
     *
     * @param roleName 角色名称
     * @return 角色信息
     */
    public RoleModel getRoleByName(String roleName) {
        GetRoleByNameRequest request = new GetRoleByNameRequest();
        request.setRoleName(roleName);
        ResultVO<GetRoleByNameResponse> result = authClient.getRoleByName(request);
        if (result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null) {
            RoleModel roleModel = new RoleModel();
            roleModel.setId(result.getData().getRoleId());
            roleModel.setRoleName(result.getData().getRoleName());
            return roleModel;
        }
        return null;
    }

    /**
     * 用户手机号是否存在
     *
     * @param mobile 手机号
     * @return true-存在，false-不存在
     */
    public boolean userMobileIsExists(String mobile) {
        UserMobileIsExistsRequest request = new UserMobileIsExistsRequest();
        request.setMobile(mobile);
        ResultVO<UserMobileIsExistsResponse> result = authClient.userMobileIsExists(request);
        return result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null && result.getData().getExists();
    }

    /**
     * 判断用户是否有商场权限
     *
     * @param mallID 商场ID
     * @param user   用户信息，如果为null则获取当前登录用户
     * @return true-有权限，false-无权限
     */
//    public boolean checkCurrentUserHasMallPermission(Long mallID, CMSUserDTO user) {
//        boolean flag = false;
//        if (user == null) {
//            user = getLoginUser();
//        }
//        if (mallID != null && mallID > 0) {
//            if (user.getIdentityType() == com.jd.mallcoo.mp.user.auth.enums.CMSUserType.InnerUser ||
//                (user.getMallIDList() != null && user.getMallIDList().contains(mallID))) {
//                flag = true;
//            }
//        }
//        return flag;
//    }

    /**
     * 新增用户
     *
     * @param cmsUser 用户信息
     * @return true-成功，false-失败
     */
    public boolean cmsUserInsert(CMSUserDTO cmsUser) {
        CmsUserInsertRequest request = new CmsUserInsertRequest();
        // 这里需要设置请求参数，简化处理
        ResultVO<CmsUserInsertResponse> result = authClient.cmsUserInsert(request);
        return result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null && result.getData().getSuccess();
    }

    /**
     * 登出
     *
     * @return true-成功，false-失败
     */
    public boolean logout() {
        LogoutRequest request = new LogoutRequest();
        // 这里需要设置请求参数，简化处理
        ResultVO<LogoutResponse> result = authClient.logout(request);
        return result != null && result.getCode() == CodeEnum.SUCCESS.getCode() && result.getData() != null && result.getData().getSuccess();
    }

    /**
     * 权限模型（占位符，实际应引用正确的类）
     */
    public static class PermissionsModel {
        private String permissionName;
        private String permissionCode;

        public String getPermissionName() {
            return permissionName;
        }

        public void setPermissionName(String permissionName) {
            this.permissionName = permissionName;
        }

        public String getPermissionCode() {
            return permissionCode;
        }

        public void setPermissionCode(String permissionCode) {
            this.permissionCode = permissionCode;
        }
    }

    /**
     * 角色模型（占位符，实际应引用正确的类）
     */
    public static class RoleModel {
        private Long id;
        private String roleName;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getRoleName() {
            return roleName;
        }

        public void setRoleName(String roleName) {
            this.roleName = roleName;
        }
    }
}
