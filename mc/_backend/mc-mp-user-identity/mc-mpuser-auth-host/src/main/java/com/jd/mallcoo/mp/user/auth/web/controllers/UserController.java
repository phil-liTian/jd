package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mall.pojo.Mall;
import com.jd.mallcoo.mall.pojo.Shop;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mall.service.ShopService;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.auth.GetUserListByCompanyRequest;
import com.jd.mallcoo.mp.user.contract.auth.GetUserListByMIdRequest;
import com.jd.mallcoo.mp.user.contract.auth.ModifyCMSUserRequest;
import com.jd.mallcoo.mp.user.contract.auth.ModifyUserInfoRequest;
import com.jd.mallcoo.mp.user.contract.auth.dto.*;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserAddDTO;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.DataPermissionDTO;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.DataPermission;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.pojo.Role;
import com.jd.mallcoo.mp.user.service.*;
import lombok.NonNull;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;

@RestController
@RequestMapping("/user")
public class UserController {

    // region  服务引用
    @Autowired
    private UserService userService;

    @Autowired
    private RoleService roleService;

    @Autowired
    private MallService mallService;

    @Autowired
    private ShopService shopService;

    @Autowired
    private CmsUserService cmsUserService;

    @Autowired
    private AuthTokenService authTokenService;

    @Autowired
    private PermissionService permissionService;
    //endregion

    // region 插入供应商用户
    @RequestMapping(value = "/supplierUserInsert", method = {RequestMethod.GET, RequestMethod.POST})
    public CMSUserAddDTO supplierUserInsert(@RequestBody @NonNull CMSUserAddDTO cmsUser) throws BizException {
        userService.checkUserName(cmsUser.getName());
        long userId = userService.insertCmsUser(cmsUser);
        cmsUser.setId(userId);
        return cmsUser;
    }
    // endregion

    // region 角色名称查询角色
    @RequestMapping(value = "/getRoleByName", method = {RequestMethod.GET, RequestMethod.POST})
    public RoleDTO getRoleByName(@RequestParam("roleName") @NonNull String roleName) throws BizException {
        Role role = roleService.getRole(roleName);
        if (role == null) {
            throw new BizException(ExceptionEnum.ROLE_NOT_EXIST);
        }
        return ModelConverter.toVo(role, RoleDTO.class);
    }
    // endregion

    // region 根据ID查询名称(商家或商场)
    @RequestMapping(value = "/getNameById", method = {RequestMethod.GET, RequestMethod.POST})
    public String getNameById(@RequestParam(name = "mallId", required = false) Long mallId,
                              @RequestParam(name = "shopId", required = false) Long shopId) {
        return mallService.getNameById(mallId, shopId);
    }
    // endregion

    // region 后台用户列表查询
    @RequestMapping(value = "/getUserListByMId", method = {RequestMethod.GET, RequestMethod.POST})
    public BasePageModel<CMSUserDTO> getUserListByMId(@RequestBody @Validated GetUserListByMIdRequest request) throws BizException {

        Pager<CMSUser> users = userService.listUsers(request.getMallId(), request.getShopId(), request.getStatus(), request.getIdentityType(),
                request.getPageIndex(), request.getPageSize());

        if (users == null || users.getData() == null || users.getData().size() == 0) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        String mallName = mallService.getNameById(request.getMallId(), null);
        List<CMSUserDTO> list = ModelConverter.toVos(users.getData(), CMSUserDTO.class);
        if (!StringUtils.isEmpty(mallName)) {
            list.forEach(it -> it.setMallName(mallName));
        }
        BasePageModel<CMSUserDTO> model = new BasePageModel<>();
        model.setDataList(list);
        model.setTotalCount(users.getTotalCount());
        return model;
    }

    @RequestMapping(value = "/getUserListByCompany", method = {RequestMethod.POST})
    public List<CMSUserDTO> getUserListByCompany(@RequestBody @Validated GetUserListByCompanyRequest request) throws BizException {

        return userService.getUserListByCompany(request.getCompany(), request.getIdentityType());

    }
    // endregion

    // region  通过权限点查用户
    @RequestMapping(value = "/getListByMidAndPerName", method = {RequestMethod.GET, RequestMethod.POST})
    public List<CMSUserDTO> getListByMidAndPerName(@RequestParam("mid") long mid,
                                                   @RequestParam("siteID") int siteId,
                                                   @RequestParam(name = "perName", required = false) String perName) throws BizException {
        List<CMSUser> users = cmsUserService.getMallUserByMId(mid, siteId, perName);
        return buildGetUsersResponse(users);
    }
    // endregion

    // region 根据用户名查询所有用户
    @RequestMapping(value = "/getAllUserByName", method = {RequestMethod.GET, RequestMethod.POST})
    public List<CMSUserDTO> getAllUserByName(@RequestParam("userName") @NonNull String userName) throws BizException {
        List<CMSUser> users = userService.getAllUserByName(userName);
        return buildGetUsersResponse(users);
    }
    // endregion

    // region  获取登录用户信息(_token)
    @RequestMapping(value = "/get", method = {RequestMethod.GET, RequestMethod.POST})
    public CMSUserDTO get(@RequestParam("_token") @Validated @NotBlank(message = "token为空") String token) throws BizException {
        long userId = authTokenService.getUserIdByToken(token);
        if (userId <= 0) {
            throw new BizException(ExceptionEnum.TOKEN_ERROR);
        }
        CMSUser user = userService.getUser(userId);
        if (user == null) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        // 同步组织架构信息
//        if (UserTypeEnum.getEnum(user.getUserType()).isGroupType()) {
//            userService.syncUserOrganization(user);
//        }
        var userDto = buildGetUserResponse(user);

        //region  查询并赋值用户数据权限
        DataPermission dataPermission = userService.getUserDataPermission(userId);
        if (dataPermission != null) {
            try {
                var dataPermissionDto = ModelConverter.toVo(dataPermission, DataPermissionDTO.class);
                dataPermissionDto.setSensitiveFieldNameList(userService.getSensitiveFieldList(dataPermission.getSensitiveFieldList()));
                userDto.setDataPermission(dataPermissionDto);
            } catch (Exception e) {
                //数据权限异常先不管
            }
        }
        // endregion

        return userDto;
    }
    // endregion

    // region 账号密码登录
    @RequestMapping(value = "/loginIn", method = {RequestMethod.GET, RequestMethod.POST})
    public CMSUserDTO loginIn(@NotBlank(message = "用户名不能为空") @RequestParam("userName") String userName,
                              @NotEmpty @RequestParam("pwd") String pwd) throws BizException {
        CMSUser user = userService.getUserByNameAndPwd(userName, pwd);
        if (user == null) {
            throw new BizException(ExceptionEnum.USERNAME_OR_PWD_ERROR);
        }
        return buildGetUserResponse(user);
    }
    // endregion

    @RequestMapping(value = "/getById", method = {RequestMethod.GET, RequestMethod.POST})
    public CMSUserDTO getById(@RequestParam("userId") @Min(1) long userId) throws BizException {
        CMSUser user = userService.getUser(userId);
        if (user == null) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        var userDto = buildGetUserResponse(user);
        //region  查询并赋值用户数据权限
        DataPermission dataPermission = userService.getUserDataPermission(userId);
        if (dataPermission != null) {
            var dataPermissionDto = ModelConverter.toVo(dataPermission, DataPermissionDTO.class);
            dataPermissionDto.setSensitiveFieldNameList(userService.getSensitiveFieldList(dataPermission.getSensitiveFieldList()));
            userDto.setDataPermission(dataPermissionDto);
        }
        // endregion
        return userDto;
    }
    // endregion

    // region 根据用户名称查询一个用户
    @RequestMapping(value = "/getUserByName", method = {RequestMethod.GET, RequestMethod.POST})
    public CMSUserDTO getUserByName(@RequestParam("userName") @NotBlank String userName) throws BizException {
        CMSUser user = userService.getUserByName(userName, false);
        if (user == null) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        return buildGetUserResponse(user);
    }
    // endregion

    // region  根据手机号查询所有用户
    @RequestMapping(value = "/getAllUserByMobile", method = {RequestMethod.GET, RequestMethod.POST})
    public List<CMSUserDTO> getAllUserByMobile(@RequestParam("mobile") @NotBlank String mobile) throws BizException {
        List<CMSUser> users = userService.getAllUserByMobile(mobile);
        return buildGetUsersResponse(users);
    }
    // endregion

    // region  buildGetUserResponse
    private CMSUserDTO buildGetUserResponse(CMSUser user) {
        CMSUserDTO dto = ModelConverter.toVo(user, CMSUserDTO.class);
        if (user.getMallIdList() != null && user.getMallIdList().size() > 0) {
            List<Mall> mallList = mallService.getMallListByIds(user.getMallIdList());
            if (mallList != null) {
                String mallName = StringUtils.join(mallList.stream().map(Mall::getName).toArray(), ",");
                dto.setMallName(mallName);
            }
        }
        if (user.getShopIDList() != null && user.getShopIDList().size() > 0) {
            List<Shop> shopList = shopService.getShopList(user.getShopIDList());
            if (shopList != null) {
                String shopName = StringUtils.join(shopList.stream().map(Shop::getName).toArray(), ",");
                dto.setShopName(shopName);
            }
        }
        return dto;
    }

    private List<CMSUserDTO> buildGetUsersResponse(List<CMSUser> users) throws BizException {
        if (users == null || users.size() == 0) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        return ModelConverter.toVos(users, CMSUserDTO.class);
    }
    // endregion

    // region 新增用户
    @RequestMapping(value = "/cmsUserAdd", method = {RequestMethod.GET, RequestMethod.POST})
    public Long cmsUserAdd(@RequestBody @NotNull CMSUserAddDTO cmsUser) throws BizException {
        userService.checkUserName(cmsUser.getName());
        long uId = userService.insertCmsUser(cmsUser);
        if (uId <= 0) {
            throw new BizException(ExceptionEnum.USER_CREATE_FAILED);
        }
        return uId;
    }
    // endregion

    // region 新增用户2【新增用户默认激活】
    @RequestMapping(value = "/cmsUserAdd2", method = {RequestMethod.POST})
    public Long cmsUserAdd2(@RequestBody @NotNull CMSUserAddDTO cmsUser) throws BizException {
        userService.checkUserName(cmsUser.getName());
        long uId = userService.insertCmsUser2(cmsUser);
        if (uId <= 0) {
            throw new BizException(ExceptionEnum.USER_CREATE_FAILED);
        }
        return uId;
    }
    // endregion

    // region  修改用户微信ID
    @RequestMapping(value = "/modifyWeiXinOpenId", method = {RequestMethod.GET, RequestMethod.POST})
    public void modifyWeiXinOpenId(@RequestParam("uId") @Min(1) long uId,
                                   @RequestParam("weiXinOpenId") @NotBlank String weiXinOpenId,
                                   @RequestParam("lastLoginIp") String lastLoginIp) {
        userService.modifyWeiXinOpenID(uId, weiXinOpenId, lastLoginIp);
    }
    // endregion

    // region从查询用户详细信息（包含角色、权限）
    @RequestMapping(value = "/getUserDetail", method = {RequestMethod.GET, RequestMethod.POST})
    public CMSUserDetailDTO getUserDetail(@RequestParam("userId") @Min(1) long userId) throws BizException {
        CMSUser user = userService.getUser(userId);
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        CMSUserDetailDTO dto = ModelConverter.toVo(user, CMSUserDetailDTO.class);
        dto.setSupperAdmin(user.getRoleIdList() != null && user.getRoleIdList().size() > 0 && user.getRoleIdList().contains(1L));
        //region 商场商户名称查询
        if (user.getMallIdList() != null && user.getMallIdList().size() > 0) {
            List<Mall> mallList = mallService.getMallListByIds(user.getMallIdList());
            if (mallList != null) {
                String mallName = StringUtils.join(mallList.stream().map(Mall::getName).toArray(), ",");
                dto.setMallName(mallName);
            }
        }

        if (user.getShopIDList() != null && user.getShopIDList().size() > 0) {
            List<Shop> shopList = shopService.getShopList(user.getShopIDList());
            if (shopList != null) {
                String shopName = StringUtils.join(shopList.stream().map(Shop::getName).toArray(), ",");
                dto.setShopName(shopName);
            }
        }
        //endregion
        //region 权限角色查询
        if (user.getRoleIdList() != null && user.getRoleIdList().size() > 0) {
            List<Role> roleList = roleService.listRoles(user.getRoleIdList());
            if (roleList != null && roleList.size() > 0) {
                String roleName = StringUtils.join(roleList.stream().map(Role::getName).toArray(), ",");
                dto.setRoleName(roleName);

                List<Long> permissionIdList = new ArrayList<>();
                for (Role role : roleList) {
                    if (role != null && role.getPermissionIdList() != null) {
                        permissionIdList.addAll(role.getPermissionIdList());
                    }
                }
                List<Permission> permissionList = permissionService.getPermissionList(permissionIdList, 0);
                if (permissionList != null && permissionList.size() > 0) {
                    dto.setPermissionList(ModelConverter.toVos(permissionList, PermissionDTO.class));
                }
            }
        }
        //endregion
        // region 数据权限查询
        DataPermission dataPermission = userService.getUserDataPermission(userId);
        if (dataPermission != null) {
            var dataPermissionDto = ModelConverter.toVo(dataPermission, DataPermissionDTO.class);
            dto.setDataPermission(dataPermissionDto);
        }
        // endregion
        return dto;
    }
    // endregion

    // region  判断Token是否有效
    @RequestMapping(value = "/isEffective", method = {RequestMethod.GET, RequestMethod.POST})
    public void isEffective(@RequestParam("_token") @NotBlank String token) throws BizException {
        if (authTokenService.getUserIdByToken(token) < 1) {
            throw new BizException(ExceptionEnum.TOKEN_ERROR);
        }
    }
    // endregion

    // region 判断是否超级用户
    @RequestMapping(value = "/isSuperAdmin", method = {RequestMethod.GET, RequestMethod.POST})
    public void isSuperAdmin(@RequestParam("userId") @Min(1) long userId,
                             @RequestParam("roleId") Long roleId) throws BizException {
        if (!cmsUserService.isSuperAdmin(userId, roleId)) {
            throw new BizException(ExceptionEnum.USER_NOT_SUPER_ADMIN);
        }
    }
    // endregion

    // region  判断手机号是否存在
    @RequestMapping(value = "/isUserMobileExists", method = {RequestMethod.GET, RequestMethod.POST})
    public void isUserMobileExists(@RequestParam("mobile") @NotBlank String mobile) throws BizException {
        if (!userService.isUserMobileExists(mobile)) {
            throw new BizException(ExceptionEnum.MOBILE_NOT_EXISTS);
        }
    }

    // endregion

    // region  判断用户名是否存在
    @RequestMapping(value = "/isUserNameExist", method = {RequestMethod.GET, RequestMethod.POST})
    public boolean isUserNameExist(@RequestParam("userName") @NotBlank String userName) throws BizException {
        var user = userService.getUserByName(userName, false);
        return user != null;
    }
    // endregion

    // region 判断用户数据权限对某业务数据是否受限接口
    @RequestMapping(value = "/isDataControl", method = {RequestMethod.GET, RequestMethod.POST})
    public boolean isDataControl(@RequestParam("uid") long userId, @RequestParam("businessId") int businessId) throws BizException {
        return userService.isDataControl(userId, businessId);
    }
    // endregion

    // region  清除Token
    @RequestMapping(value = "/clearToken", method = {RequestMethod.GET, RequestMethod.POST})
    public void clearToken(@RequestParam("_token") @NotBlank String token) throws BizException {
        if (!authTokenService.clearAuthToken(token, 0, 1)) {
            throw new BizException(ExceptionEnum.TOKEN_CLEAR_FAILED);
        }
    }
    // endregion

    // region 修改用户快捷方式
    @RequestMapping(value = "/modifyShortcuts", method = {RequestMethod.GET, RequestMethod.POST})
    public void modifyShortcuts(@RequestBody @NotNull ShortcutsDTO shortcuts) {
        cmsUserService.modifyShortcuts(shortcuts);
    }
    // endregion

    // region  修改用户信息
    @RequestMapping(value = "/modifyUserInfo", method = {RequestMethod.GET, RequestMethod.POST})
    public void modifyUserInfo(@RequestBody ModifyUserInfoRequest request) throws BizException {
        CMSUser user = userService.getUser(request.getUserId());
        if (user == null) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        if (request.getParaType() == 1) {
            cmsUserService.modifyAvatar(user.getId(), request.getParaValue());
        }
        if (request.getParaType() == 2) {
            cmsUserService.modifyRealName(user.getId(), request.getParaValue());
        }
    }
    // endregion

    // region  修改用户信息(手机号与真实姓名)
    @RequestMapping(value = "/modifyCmsUser", method = {RequestMethod.GET, RequestMethod.POST})
    public void modifyCmsUser(@RequestBody ModifyCMSUserRequest request) throws BizException {
        if (!cmsUserService.modifyRealNameAPhone(request.getUserId(), request.getMobile(), request.getRealName())) {
            throw new BizException(ExceptionEnum.MODIFY_USER_INFO_FAILED);
        }
    }


    // endregion
}
