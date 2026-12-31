package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mall.pojo.Mall;
import com.jd.mallcoo.mall.pojo.Shop;
import com.jd.mallcoo.mp.user.contract.dto.DataPermissionDTO;
import com.jd.mallcoo.mp.user.pojo.DataPermission;
import com.jd.mallcoo.mp.user.service.CmsUserService;
import com.jd.mallcoo.mall.service.MallShopService;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.DateUtils;
import com.jd.mallcoo.mp.user.contract.auth.*;
import com.jd.mallcoo.mp.user.contract.auth.dto.*;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PermissionDTO;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.pojo.Role;
import com.jd.mallcoo.mp.user.service.AuthTokenService;
import com.jd.mallcoo.mp.user.service.PermissionService;
import com.jd.mallcoo.mp.user.service.RoleService;
import com.jd.mallcoo.mp.user.service.UserService;
import lombok.NonNull;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 10:42
 */
@RestController
@RequestMapping("/user")
public class UserController {

   @Autowired
   private UserService userService;

   @Autowired
   private RoleService roleService;

   @Autowired
   private MallShopService mallShopService;

   @Autowired
   private CmsUserService cmsUserService;

   @Autowired
   private AuthTokenService authTokenService;

   @Autowired
   private PermissionService permissionService;

   @Value("${mallRoleId}")
   private String mallRoleId;

   private final Pattern NUMERIC_PATTERN = Pattern.compile("^[-\\+]?[\\d]*$");

   /**
    * 插入供应商用户
    *
    * @param cmsUser
    * @return
    */
   @RequestMapping(value = "/supplierUserInsert", method = {RequestMethod.GET, RequestMethod.POST})
   public CMSUserDTO supplierUserInsert(@RequestBody @NonNull CMSUserDTO cmsUser) throws BizException {
      checkUserName(cmsUser);
      Long userId = userService.insertCmsUser(cmsUser);
      cmsUser.setId(userId);
      return cmsUser;
   }

   /**
    * 判断用户名是否已经存在
    *
    * @param cmsUser
    * @throws BizException
    */
   private <T extends CMSUserDTO> void checkUserName(T cmsUser) throws BizException {
      CMSUser searchUser = userService.getUserByName(cmsUser.getName(), false);
      if (searchUser != null) {
         throw new BizException(ExceptionEnum.USER_NAME_EXIST);
      }
   }


   /**
    * @param cmsUser
    * @return
    */
   @RequestMapping(value = "/mallUserAdd", method = {RequestMethod.GET, RequestMethod.POST})
   public void mallUserAdd(@RequestBody @Validated MallUserDTO cmsUser) throws BizException {

      checkUserName(cmsUser);
      checkRoleConfig();

      List<Long> roleIdList = new ArrayList<>();
      roleIdList.add(Long.valueOf(mallRoleId));

      CMSUser user = new CMSUser();
      user.setUserType(UserTypeEnum.MALL_USER.getCode());
      user.setMallIdList(cmsUser.getMallIDList());
      user.setName(cmsUser.getName());
      user.setPassword(cmsUser.getUserAddPassword());
      user.setRoleIdList(roleIdList);

      userService.insertCmsUser(cmsUser);
   }

   private void checkRoleConfig() throws BizException {
      if (StringUtils.isEmpty(mallRoleId) || !isNumeric(mallRoleId)) {
         throw new BizException(ExceptionEnum.ROLE_CONFIG_MISSING);
      }
   }

   /**
    * 判断是否为整数
    *
    * @param str 传入字符串
    * @return
    */
   private boolean isNumeric(String str) {
      return NUMERIC_PATTERN.matcher(str).matches();
   }

   /**
    * 根据角色名称查询
    *
    * @param roleName
    * @return
    */
   @RequestMapping(value = "/getRoleByName", method = {RequestMethod.GET, RequestMethod.POST})
   public RoleDTO getRoleByName(@RequestParam("roleName") @NonNull String roleName) throws BizException {
      Role role = roleService.getRole(roleName);
      if (role != null) {
         return buildGetRoleByNameResponse(role);
      } else {
         throw new BizException(ExceptionEnum.ROLE_NOT_EXIST);
      }
   }

   private RoleDTO buildGetRoleByNameResponse(Role role) {
      RoleDTO dto = new RoleDTO();
      dto.setId(role.getId());
      dto.setCreateTime(DateUtils.asDate(role.getCreateTime()));
      dto.setCmsUserId(role.getCmsUserId());
      dto.setCmsUserName(role.getCmsUserName());
      dto.setDesc(role.getDesc());
      dto.setMallId(role.getMallId());
      dto.setName(role.getName());
      dto.setPermissionIdList(role.getPermissionIds());
      dto.setUpdateTime(DateUtils.asDate(role.getUpdateTime()));
      return dto;
   }


   /**
    * 根据ID查询名称(商家或商场)
    *
    * @param mallId 商场
    * @param shopId 商家
    * @return
    */
   @RequestMapping(value = "/getNameById", method = {RequestMethod.GET, RequestMethod.POST})
   public String getNameById(@RequestParam(name = "mallId", required = false) Long mallId,
                             @RequestParam(name = "shopId", required = false) Long shopId) {
      return mallShopService.getNameById(mallId, shopId);
   }

   /**
    * 后台用户列表查询
    *
    * @param request
    * @return
    */
   @RequestMapping(value = "/getUserListByMId", method = {RequestMethod.GET, RequestMethod.POST})
   public BasePageModel<CMSUserDTO> getUserListByMId(@RequestBody @NonNull GetUserListByMIdRequest request) throws BizException {
      Pager<CMSUser> users = userService.listUsers(request.getMallId(), request.getShopId(), request.getStatus(),
              request.getPageSize(), request.getPageIndex());
      if (users == null || users.getData() == null || users.getData().size() == 0) {
         throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
      }

      String mallName = mallShopService.getNameById(request.getMallId(), null);
      List<CMSUserDTO> list = ModelConverter.toVos(users.getData(), CMSUserDTO.class);
      if (!StringUtils.isEmpty(mallName)) {
         list.stream().forEach(it -> it.setMallName(mallName));
      }

      BasePageModel<CMSUserDTO> model = new BasePageModel<>();
      model.setDataList(list);
      model.setTotalCount(users.getTotalCount());
      return model;
   }


   /**
    * 通过权限点查用户
    *
    * @param mid
    * @param siteId
    * @param perName
    * @return
    */
   @RequestMapping(value = "/getListByMidAndPerName", method = {RequestMethod.GET, RequestMethod.POST})
   public List<CMSUserDTO> getListByMidAndPerName(@RequestParam("mid") long mid,
                                                  @RequestParam("siteID") int siteId,
                                                  @RequestParam(name = "perName", required = false) String perName) throws BizException {
      List<CMSUser> users = cmsUserService.getMallUserByMId(mid, siteId, perName);
      return buildGetUsersResponse(users);
   }


   /**
    * 根据用户名查询所有用户
    *
    * @param userName
    * @return
    */
   @RequestMapping(value = "/getAllUserByName", method = {RequestMethod.GET, RequestMethod.POST})
   public List<CMSUserDTO> getAllUserByName(@RequestParam("userName") @NonNull String userName) throws BizException {
      List<CMSUser> users = userService.getAllUserByName(userName);
      return buildGetUsersResponse(users);
   }


   /**
    * 获取登录用户信息
    *
    * @return
    */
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
      if (UserTypeEnum.getEnum(user.getUserType()).isGroupType()) {
         userService.syncUserOrganization(user);
      }
      var userDto = buildGetUserResponse(user);

      //region  查询并赋值用户数据权限
       DataPermission dataPermission = userService.getUserDataPermission(userId);
      if (dataPermission!=null)
      {
         try {
            var dataPermissionDto = ModelConverter.toVo(dataPermission, DataPermissionDTO.class);
            dataPermissionDto.setSensitiveFieldNameList(userService.getSensitiveFieldList(dataPermission.getSensitiveFieldList()));
            userDto.setDataPermission(dataPermissionDto);
         }catch(Exception e){
             //数据权限异常先不管
         }
      }
      // endregion

      return userDto;
   }

   private CMSUserDTO buildGetUserResponse(CMSUser user) {
      CMSUserDTO dto = ModelConverter.toVo(user, CMSUserDTO.class);
      if (user.getMallIdList() != null && user.getMallIdList().size() > 0) {
         List<Mall> mallList = mallShopService.getMallListByIds(user.getMallIdList());
         if (mallList != null) {
            String mallName = StringUtils.join(mallList.stream().map(Mall::getName).collect(Collectors.toList()).toArray(), ",");
            dto.setMallName(mallName);
         }
      }

      if (user.getShopIdList() != null && user.getShopIdList().size() > 0) {
         List<Shop> shopList = mallShopService.getShopListByIds(user.getShopIdList());
         if (shopList != null) {
            String shopName = StringUtils.join(shopList.stream().map(Shop::getName).collect(Collectors.toList()).toArray(), ",");
            dto.setShopName(shopName);
         }
      }
      return dto;
   }


   /**
    * 账号密码登录
    *
    * @param userName
    * @param pwd
    * @return
    */
   @RequestMapping(value = "/loginIn", method = {RequestMethod.GET, RequestMethod.POST})
   public CMSUserDTO loginIn(@NotBlank(message = "用户名不能为空") @RequestParam("userName") String userName,
                             @NotEmpty @RequestParam("pwd") String pwd) throws BizException {
      CMSUser user = userService.getUserByNameAndPwd(userName, pwd);
      if (user == null) {
         throw new BizException(ExceptionEnum.USERNAME_OR_PWD_ERROR);
      }
      return buildGetUserResponse(user);
   }


   /**
    * 根据用户ID查询用户信息
    *
    * @param userId
    * @return
    */
   @RequestMapping(value = "/getById", method = {RequestMethod.GET, RequestMethod.POST})
   public CMSUserDTO getById(@RequestParam("userId") @Min(1) long userId) throws BizException {
      CMSUser user = userService.getUser(userId);
      if (user == null) {
         throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
      }
       var userDto = buildGetUserResponse(user);
       //region  查询并赋值用户数据权限
       DataPermission dataPermission = userService.getUserDataPermission(userId);
       if (dataPermission!=null)
       {
           var dataPermissionDto = ModelConverter.toVo(dataPermission, DataPermissionDTO.class);
           userDto.setDataPermission(dataPermissionDto);
       }
       // endregion
       return userDto;
   }


   /**
    * 根据用户名称查询
    *
    * @param userName
    * @return
    */
   @RequestMapping(value = "/getUserByName", method = {RequestMethod.GET, RequestMethod.POST})
   public CMSUserDTO getUserByName(@RequestParam("userName") @NotBlank String userName) throws BizException {
      CMSUser user = userService.getUserByName(userName, false);
      if (user == null) {
         throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
      }
      return ModelConverter.toVo(user, CMSUserDTO.class);
   }

   /**
    * 根据手机号查询所有用户
    *
    * @param mobile
    * @return
    */
   @RequestMapping(value = "/getAllUserByMobile", method = {RequestMethod.GET, RequestMethod.POST})
   public List<CMSUserDTO> getAllUserByMobile(@RequestParam("mobile") @NotBlank String mobile) throws BizException {
      List<CMSUser> users = userService.getAllUserByMobile(mobile);
      return buildGetUsersResponse(users);
   }

   private List<CMSUserDTO> buildGetUsersResponse(List<CMSUser> users) throws BizException {
      if (users == null || users.size() == 0) {
         throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
      }
      return ModelConverter.toVos(users, CMSUserDTO.class);
   }


   /**
    * 插入数据
    *
    * @param cmsUser
    * @return
    */
   @RequestMapping(value = "/cmsUserAdd2", method = {RequestMethod.GET, RequestMethod.POST})
   public Long cmsUserAdd2(@RequestBody @NotNull CMSUserDTO cmsUser) throws BizException {
      Long uId = userService.insertCmsUser(cmsUser);
      if (uId <= 0) {
         throw new BizException(ExceptionEnum.USER_CREATE_FAILED);
      }
      return uId;
   }

   /**
    * 根据用户ID修改WeiXinOpenID
    *
    * @param uId          用户ID
    * @param weiXinOpenId weiXinOpenID
    * @param lastLoginIp  lastLoginIP
    */
   @RequestMapping(value = "/modifyWeiXinOpenId", method = {RequestMethod.GET, RequestMethod.POST})
   public void modifyWeiXinOpenId(@RequestParam("uId") @Min(1) long uId,
                                  @RequestParam("weiXinOpenId") @NotBlank String weiXinOpenId,
                                  @RequestParam("lastLoginIp") String lastLoginIp) {
      userService.modifyWeiXinOpenID(uId, weiXinOpenId, lastLoginIp);
   }

   /**
    * 根据用户ID查询用户详细信息，包含角色、权限信息
    *
    * @param userId
    * @return
    */
   @RequestMapping(value = "/getUserDetail", method = {RequestMethod.GET, RequestMethod.POST})
   public CMSUserDetailDTO getUserDetail(@RequestParam("userId") @Min(1) long userId) throws BizException {

      CMSUser user = userService.getUser(userId);
      if (user == null) {
         throw new BizException(ExceptionEnum.USER_NOT_EXIST);
      }
      CMSUserDetailDTO dto = ModelConverter.toVo(user, CMSUserDetailDTO.class);
      if (user.getRoleIdList() != null && user.getRoleIdList().size() > 0 && user.getRoleIdList().contains(1)) {
         dto.setSupperAdmin(true);
      } else {
         dto.setSupperAdmin(false);
      }

      //region 商场商户
      if (user.getMallIdList() != null && user.getMallIdList().size() > 0) {
         List<Mall> mallList = mallShopService.getMallListByIds(user.getMallIdList());
         if (mallList != null) {
            String mallName = StringUtils.join(mallList.stream().map(Mall::getName).collect(Collectors.toList()).toArray(), ",");
            dto.setMallName(mallName);
         }
      }

      if (user.getShopIdList() != null && user.getShopIdList().size() > 0) {
         List<Shop> shopList = mallShopService.getShopListByIds(user.getShopIdList());
         if (shopList != null) {
            String shopName = StringUtils.join(shopList.stream().map(Shop::getName).collect(Collectors.toList()).toArray(), ",");
            dto.setShopName(shopName);
         }
      }
      //endregion

      //region 权限角色
      if (user.getRoleIdList() != null && user.getRoleIdList().size() > 0) {
         List<Role> roleList = roleService.listRoles(user.getRoleIdList());
         if (roleList != null && roleList.size() > 0) {
            String roleName = StringUtils.join(roleList.stream().map(Role::getName).collect(Collectors.toList()).toArray(), ",");
            dto.setRoleName(roleName);
         }
         List<Long> permissionIdList = new ArrayList<>();
         for (Role role : roleList) {
            if (role.getPermissionIds() != null) {
               permissionIdList.addAll(role.getPermissionIds());
            }
         }
         List<Permission> permissionList = permissionService.getPermissionList(permissionIdList, 0);
         if (permissionList != null && permissionList.size() > 0) {
            dto.setPermissionList(ModelConverter.toVos(permissionList, PermissionDTO.class));
         }
      }
      //endregion
       // region  查询并赋值用户数据权限
       DataPermission dataPermission = userService.getUserDataPermission(userId);
       if (dataPermission!=null)
       {
           var dataPermissionDto = ModelConverter.toVo(dataPermission, DataPermissionDTO.class);
           dto.setDataPermission(dataPermissionDto);
       }
       // endregion

      return dto;
   }

   /**
    * 判断Token是否有效
    *
    * @param token
    */
   @RequestMapping(value = "/isEffective", method = {RequestMethod.GET, RequestMethod.POST})
   public void isEffective(@RequestParam("_token") @NotBlank String token) throws BizException {
      if (authTokenService.getUserIdByToken(token) < 1) {
         throw new BizException(ExceptionEnum.TOKEN_ERROR);
      }
   }

   /**
    * 判断是否超级用户
    *
    * @param userId 用户ID
    * @param roleId 角色ID
    * @return
    */
   @RequestMapping(value = "/isSuperAdmin", method = {RequestMethod.GET, RequestMethod.POST})
   public void isSuperAdmin(@RequestParam("userId") @Min(1) long userId,
                            @RequestParam("roleId") Long roleId) throws BizException {
      if (!cmsUserService.isSuperAdmin(userId, roleId)) {
         throw new BizException(ExceptionEnum.USER_NOT_SUPER_ADMIN);
      }
   }

   /**
    * 判断手机号是否存在
    *
    * @param mobile
    * @return
    */
   @RequestMapping(value = "/isUserMobileExists", method = {RequestMethod.GET, RequestMethod.POST})
   public void isUserMobileExists(@RequestParam("mobile") @NotBlank String mobile) throws BizException {
      if (!userService.isUserMobileExists(mobile)) {
         throw new BizException(ExceptionEnum.MOBILE_NOT_EXISTS);
      }
   }

   /**
    * 判断用户名是否存在
    *
    * @param userName
    */
   @RequestMapping(value = "/isUserNameExist", method = {RequestMethod.GET, RequestMethod.POST})
   public void isUserNameExist(@RequestParam("userName") @NotBlank String userName) throws BizException {
      if (null == userService.getUserByName(userName, false)) {
         throw new BizException(ExceptionEnum.USER_NOT_EXIST);
      }
   }

    /**
     * 判断用户数据权限对某业务数据是否受限接口
     */
    @RequestMapping(value = "/isDataControl", method = {RequestMethod.GET, RequestMethod.POST})
    public boolean isDataControl(@RequestParam("userId") long userId,@RequestParam("businessId") int businessId) throws BizException {
       return userService.isDataControl(userId,businessId);
    }

   /**
    * 清除Token
    */
   @RequestMapping(value = "/clearToken", method = {RequestMethod.GET, RequestMethod.POST})
   public void clearToken(@RequestParam("_token") @NotBlank String token) throws BizException {
      if (!authTokenService.clearAuthToken(token, 0, 1)) {
         throw new BizException(ExceptionEnum.TOKEN_CLEAR_FAILED);
      }
   }

   /**
    * 修改用户快捷方式
    *
    * @param shortcuts
    * @return
    */
   @RequestMapping(value = "/modifyShortcuts", method = {RequestMethod.GET, RequestMethod.POST})
   public void modifyShortcuts(@RequestBody @NotNull ShortcutsDTO shortcuts) {
      cmsUserService.modifyShortcuts(shortcuts);
   }

   /**
    * 修改用户信息
    *
    * @param request
    * @param token
    */
   @RequestMapping(value = "/modifyUserInfo", method = {RequestMethod.GET, RequestMethod.POST})
   public void modifyUserInfo(@RequestBody ModifyUserInfoRequest request,
                              @RequestParam("_token") @NotBlank String token) throws BizException {
      long userId = getUserId(token);
      if (!doModifyUserInfo(request, userId)) {
         throw new BizException(ExceptionEnum.MODIFY_USER_INFO_FAILED);
      }
   }

   private long getUserId(String token) throws BizException {
      long userId = authTokenService.getUserIdByToken(token);
      if (userId <= 0) {
         throw new BizException(ExceptionEnum.TOKEN_ERROR);
      }
      CMSUser user = userService.getUser(userId);
      if (user == null) {
         throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
      }
      return userId;
   }

   private Boolean doModifyUserInfo(@RequestBody ModifyUserInfoRequest request, long userId) {
      //1：修改用户图像，2：用户真是姓名修改，3：用户手机号修改
      switch (request.getParaType()) {
         case 1:
            return cmsUserService.modifyAvatar(userId, request.getParaValue());
         case 2:
            return cmsUserService.modifyRealName(userId, request.getParaValue());
         case 3:
         default:
            return false;
      }
   }

   /**
    * 修改用户信息(手机号与真实姓名)
    *
    * @param request
    */
   @RequestMapping(value = "/modifyCmsUser", method = {RequestMethod.GET, RequestMethod.POST})
   public void modifyCmsUser(@RequestBody ModifyCMSUserRequest request) throws BizException {
      if (!cmsUserService.modifyRealNameAPhone(request.getUserId(), request.getMobile(), request.getRealName())) {
         throw new BizException(ExceptionEnum.MODIFY_USER_INFO_FAILED);
      }
   }
}
