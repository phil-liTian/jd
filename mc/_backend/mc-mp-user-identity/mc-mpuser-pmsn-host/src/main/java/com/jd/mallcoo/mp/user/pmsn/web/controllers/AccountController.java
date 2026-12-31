package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mall.contract.client.MPServiceClient;
import com.jd.mallcoo.mall.contract.service.GetBasicDataByCodeRequest;
import com.jd.mallcoo.mall.contract.service.dto.BasicDataDTO;
import com.jd.mallcoo.mall.service.WeakPwdService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.filters.IgnoreCheckStatus;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.ExcelUtils;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.*;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RoleGroupDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.UserDetailDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.UserSimpleDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.UserTypeSimpleDTO;
import com.jd.mallcoo.mp.user.pmsn.core.domain.CMSUserExport;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.mp.user.pmsn.core.domain.UserChange;
import com.jd.mallcoo.mp.user.pmsn.core.service.*;
import com.jd.mallcoo.mp.user.pmsn.innerauth.service.ThirdUserService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.apache.poi.ss.usermodel.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.stream.Collectors;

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
    private OpenUserService openUserService;

    @Autowired
    private RoleService roleService;

    @Autowired
    private ThirdUserService thirdUserService;

    @Autowired
    private CommonService commonService;

    @Autowired
    private WeakPwdService weakPwdService;

    @Autowired
    private MPServiceClient mpServiceClient;

    @Autowired
    private AuthTokenService authTokenService;

    private final String DES_KEY = "1q2w#E$R";
    private final String SESSION_COOKIE_NAME = "mp_session";

    /**
     * 查询当前登录用户信息
     *
     * @return CMSUserDTO
     */
    @IgnoreCheckStatus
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
    public void export(HttpServletRequest request, HttpServletResponse response) throws BizException, IOException {

        var list = userService.getUserExport(request.getParameter("mid"),
                request.getParameter("sid"),
                request.getParameter("status"),
                request.getParameter("flag"),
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
    public HashMap<String, Object> batchInsert(@RequestBody @Validated BatchInsertUserRequest request) throws BizException {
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
        userService.updateUser(userUpdate);
        if (StringUtils.isNotBlank(request.getPassword())) {
            authTokenService.clearAuthToken("", userUpdate.getId(), 1);
            userService.clearOpenId(userUpdate.getId());
        }
        return true;
    }

    /**
     * 修改密码
     */
    @PostMapping("/update/pwd")
    public boolean updatePassword(HttpServletRequest servletRequest, HttpServletResponse servletResponse,
                                  @RequestBody @Validated UpdatePasswordRequest request) throws BizException {

        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        userService.updatePassword(user.getId(), request.getOldPwd(), request.getNewPwd());
        userService.clearOpenId(user.getId());
        authTokenService.clearAuthToken("", user.getId(), 1);
        userService.removeSessionInCookie(servletResponse);
        return true;
    }

    @PostMapping("/getPasswordKey")
    public List<String> getPasswordKey() throws Exception {
        GetBasicDataByCodeRequest request = new GetBasicDataByCodeRequest();
        request.setCode("26");
        var result = mpServiceClient.getBasicData(request);
        if (result.code == 1) {
            return result.data.data.stream().map(x -> x.getName()).collect(Collectors.toList());
        } else {
            return new ArrayList<>();
        }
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
    public BizResult<Boolean> updateStatus(@RequestBody @Validated UpdateUserBasicRequest request) throws BizException {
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
        var deleteOk = userService.deleteUser(request.getUserId());
        if (deleteOk) {
            try {
                thirdUserService.deleteUser(request.getUserId());
                return true;
            } catch (Exception e) {

            }
        }
        return deleteOk;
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
     * 导出开户二维码
     */
    @GetMapping("exportOpenUser")
    @CheckPermission({PermissionList.CMSUserList})
    public void exportOpenUser(HttpServletRequest request, HttpServletResponse response) throws Exception {
        openUserService.exportOpenUser(request, response, request.getParameter("mallId"), request.getParameter("userId"), request.getParameter("guid"));
    }

    @PostMapping("/weakpwd")
    public void importWeakPwd(MultipartFile file) throws Exception {

        List<String> wekPwdList = new ArrayList<>();
        Workbook workbook = WorkbookFactory.create(file.getInputStream());
        Sheet sheet = workbook.getSheet("Sheet1");
        int num = sheet.getLastRowNum();
        for (int i = 0; i <= num; i++) {
            Row row = sheet.getRow(i);
            Cell c = row.getCell(0);
            wekPwdList.add(c.toString());
        }
        weakPwdService.importWeakPwd(wekPwdList);
    }

    /**
     * 查询项目是否存在弱密码账户
     */
    @PostMapping({"/hasWeak"})
    public boolean getHasWeakAccount(@RequestBody @Validated GetMallBasicRequest request) throws BizException {
        return userService.getHasWeakAccount(request);
    }

    /**
     * 解绑authkey
     */
    @PostMapping({"/unbindauthkey"})
    @CheckPermission({PermissionList.CMSUserEdit})
    public Boolean unbindAuthKey(@RequestBody @Validated UpdateUserBasicRequest request) throws BizException {
        return userService.unbindAuthKey(request.getUserId());
    }

    /**
     * 查询隐私字段列表
     *
     * @return 隐私字段列表
     * @throws BizException
     */
    @PostMapping({"/getSensitiveFieldList"})
    @CheckPermission({PermissionList.CMSUserEdit})
    public List<BasicDataDTO> getSensitiveFieldList() throws BizException {
        return userService.getSensitiveFieldList();
    }
}
