package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.DesUtil;
import com.jd.mallcoo.mp.user.common.utils.ExcelUtils;
import com.jd.mallcoo.mp.user.contract.GetUserDetailRequest;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.*;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.*;
import com.jd.mallcoo.mp.user.enums.PayTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.CMSUserExport;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.mp.user.pmsn.core.domain.UserChange;
import com.jd.mallcoo.mp.user.pmsn.core.service.RoleService;
import com.jd.mallcoo.mp.user.pmsn.core.service.UserService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import javax.validation.constraints.NotNull;
import java.io.IOException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Objects;
import java.util.Optional;

/**
 * 用户账号控制器
 *
 * @author xyy
 * @date 2020-09-02
 */
@RestController
@RequestMapping({"/account"})
public class AccountController {

    @Autowired
    private UserService userService;

    @Autowired
    private RoleService roleService;

    private final String DES_KEY = "1q2w#E$R";

    /**
     * 查询当前登录用户信息
     *
     * @return CMSUserDTO
     */
    @PostMapping("/get/curr")
    public CMSUserDTO getCurrentUser() {
        return AuthContextUtil.getCurrentUser();
    }

    /**
     * 更新当前用户昵称、头像
     */
    @PostMapping("/update/basic")
    public boolean updateBasic(@RequestBody @Validated UpdateUserBasicRequest request) throws BizException {
        return userService.updateBasic(request);
    }

    /**
     * 查询一个用户
     */
    @PostMapping("/get")
    public UserDetailDTO getById(@RequestBody @Validated GetUserDetailRequest request) {
        var id = request.getUserId();
        var name = request.getUserName();
        var user = userService.getUserByIdAndName(id, name);
        return user;
    }

    /**
     * 分页查询用户列表
     */
    @PostMapping({"/get/list"})
    @CheckPermission(value = {PermissionList.CMSUserList})
    public Pager<UserSimpleDTO> getList(@RequestBody @Validated GetUserListRequest request) {
        return userService.getUserPage(request);
    }

    /**
     * 查询当前用户可访问的用户类型的集合
     */
    @PostMapping({"/get/usertypes"})
    @CheckPermission(value = {PermissionList.CMSUserList, PermissionList.CMSUserEdit, PermissionList.CMSUserAdd})
    public List<UserTypeSimpleDTO> getAvailableUserTypes() {
        return userService.getAvailableUserTypes(false);
    }

    /**
     * 查询当前用户可操作用户类型的集合
     */
    @PostMapping({"/get/usertypes/option"})
    @CheckPermission(value = {PermissionList.CMSUserList, PermissionList.CMSUserEdit, PermissionList.CMSUserAdd})
    public List<UserTypeSimpleDTO> getAvailableOptionUserTypes() {
        return userService.getAvailableUserTypes(true);
    }

    /**
     * 用户导出
     *
     * @author xyy
     * @date 2020-09-02
     */
    @RequestMapping({"/export"})
    @CheckPermission(value = {PermissionList.CMSUserList})
    public void export(HttpServletRequest request, HttpServletResponse response) throws BizException, IOException {

        var list = userService.getUserExport(request.getParameter("mid"),
                request.getParameter("sid"),
                request.getParameter("status"),
                request.getParameter("userType"),
                request.getParameter("keyword"));
        var fileName = String.format("账号信息表_%s", LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")));
        var sheetName = "账号信息";
        ExcelUtils.exportToExcel(response, fileName, sheetName, list, CMSUserExport.class);
    }

    /**
     * 批量开户
     *
     * @param request 开设账号参数
     */
    @PostMapping("/add/batch")
    @CheckPermission({PermissionList.CMSUserAdd})
    public int batchInsert(@RequestBody @Validated BatchInsertUserRequest request) throws BizException {
        return userService.batchInsert(request);
    }

    /**
     * 新增用户
     *
     * @param request 开设账号参数
     */
    @PostMapping("/add")
    @CheckPermission({PermissionList.CMSUserAdd})
    public long addUser(@RequestBody @Validated UpdateUserRequest request) throws BizException {
        UserChange userInsert = new UserChange(request);
        return userService.addUser(userInsert);
    }

    /**
     * 更新用户
     *
     * @param request 要更新的用户参数
     */
    @PostMapping(value = "/update")
    @CheckPermission({PermissionList.CMSUserEdit})
    public boolean updateUser(@RequestBody @Validated UpdateUserRequest request) throws BizException {
        if (request.getId() == null) {
            throw new BizException(ExceptionEnum.USER_ID_ISNULL);
        }
        UserChange userUpdate = new UserChange(request);
        userUpdate.setId(request.getId());
        return userService.updateUser(userUpdate);
    }

    /**
     * 修改密码
     */
    @PostMapping("/update/pwd")
    public boolean updatePassword(@RequestBody @Validated UpdatePasswordRequest request) throws BizException {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        return userService.updatePassword(user.getId(), Objects.requireNonNull(DesUtil.decrypt(DES_KEY, request.getOldPwd())),
                DesUtil.decrypt(DES_KEY, request.getNewPwd()));
    }

    /**
     * 更新用户激活状态
     */
    @PostMapping("/update/activation")
    @CheckPermission({PermissionList.CMSUserEdit})
    public boolean updateActivation(@RequestBody @Validated UpdateUserBasicRequest request) {
        if (request.getIsActivation() == null) {
            request.setIsActivation(2);
        }
        return userService.updateIsActivation(request.getUserId(), request.getIsActivation());
    }

    /**
     * 冻结解冻用户
     */
    @PostMapping("/update/status")
    @CheckPermission({PermissionList.CMSUserEdit})
    public boolean updateStatus(@RequestBody @Validated UpdateUserBasicRequest request) throws BizException {
        if (request.getStatus() == null) {
            request.setStatus(1);
        }
        return userService.updateStatus(request.getUserId(), request.getStatus());
    }

    /**
     * 删除用户
     */
    @PostMapping("/delete")
    @CheckPermission({PermissionList.CMSUserEdit})
    public boolean deleteUser(@RequestBody @Validated UpdateUserBasicRequest request) {
        return userService.deleteUser(request.getUserId());
    }

    /**
     * 加载角色
     */
    @PostMapping("/role/loading")
    @CheckPermission({PermissionList.CMSUserEdit, PermissionList.CMSUserAdd})
    public RoleGroupDTO loadingRole(@RequestBody LoadingRoleRequest request) {
        return roleService.loadingRole(request);
    }

    /**
     * 解绑authkey
     */
    @PostMapping({"/unbindauthkey"})
    @CheckPermission({PermissionList.CMSUserEdit})
    public Boolean unbindAuthKey(@RequestBody @Validated UpdateUserBasicRequest request) throws BizException {
        return userService.unbindAuthKey(request.getUserId());
    }
}
