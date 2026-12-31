package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.InsertRoleRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.RolePagerQueryRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.UpdateRoleRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RoleDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RolePermissionDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RoleSimpleDTO;
import com.jd.mallcoo.mp.user.enums.RoleTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionSimple;
import com.jd.mallcoo.mp.user.pmsn.core.service.PermissionService;
import com.jd.mallcoo.mp.user.pmsn.core.service.RoleService;
import com.jd.mallcoo.mp.user.pojo.Role;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 角色控制器
 *
 * @author damon
 * @date 2020-08-16
 */
@RestController
@RequestMapping("/role")
public class RoleController {

   @Autowired
   private RoleService roleService;

   @Autowired
   private PermissionService permissionService;

   @GetMapping("/{id}")
   public RoleDTO getRole(@PathVariable @Min(1) long id) {
      CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
      if (id == 1 && currentUser.getId() != 1) {
         // 非超级管理员用户不可编辑查看超级管理员角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      var userTypeEnum = UserTypeEnum.getEnum(currentUser.getUserType());
      Role role = roleService.getRole(id);
      if (role.getRoleType() == 1 && !userTypeEnum.isInnerUser()) {
         // 非内部用户不可编辑查看通用角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      if (role.getRoleType() == 2 && !(userTypeEnum.isGroupType() || userTypeEnum.isInnerUser())) {
         // 非集团层用户不可编辑查看集团角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      RoleDTO dto = ModelConverter.toVo(role, RoleDTO.class);
      setPermissions(role, dto);
      return dto;
   }

   private void setPermissions(Role role, RoleDTO dto) {
      if (role.getSiteIds() != null && role.getSiteIds().size() > 0) {
         List<RolePermissionDTO> rolePermissions = new ArrayList<>();
         if (role.getPermissionIds() != null && role.getPermissionIds().size() > 0) {
            List<PermissionSimple> permissions = permissionService.listSimplePermissions(role.getSiteIds());
            if (permissions != null && permissions.size() > 0) {
               for (Integer siteId : role.getSiteIds()) {
                  List<Long> permissionIds = permissions.stream().filter(it -> siteId.equals(it.getSiteId())
                          && role.getPermissionIds().contains(it.getId())).map(PermissionSimple::getId).collect(Collectors.toList());
                  RolePermissionDTO rolePermissionDTO = new RolePermissionDTO();
                  rolePermissionDTO.setSiteId(siteId);
                  rolePermissionDTO.setPermissionIds(permissionIds);
                  rolePermissions.add(rolePermissionDTO);
               }
            }
         }
         dto.setPermissions(rolePermissions);
      }
   }

   /**
    * 分页查询角色集合
    *
    * @param request 查询参数
    * @return
    */
   @CheckPermission(PermissionList.RoleList)
   @PostMapping("/list")
   public Pager<RoleSimpleDTO> listRoles(@RequestBody @Validated RolePagerQueryRequest request) {
      CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
      RoleTypeEnum roleType = Optional.ofNullable(request.getRoleType()).map(RoleTypeEnum::getEnum).orElse(null);
      Pager<Role> roles = roleService.listRoles(currentUser, roleType, request.getGroupId(), request.getMallId(), request.getKeyword(), request.getPageIndex(), request.getPageSize());

      List<RoleSimpleDTO> data = ModelConverter.toVos(roles.getData(), RoleSimpleDTO.class);
      Pager<RoleSimpleDTO> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), roles.getTotalCount(), data);

      return pager;
   }

   /**
    * 新增角色
    *
    * @param request 新增角色参数类
    * @throws BizException
    */
   @PostMapping("/insert")
   @CheckPermission(PermissionList.RoleEdit)
   public boolean insertRole(@RequestBody @Validated InsertRoleRequest request) throws BizException {
      CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
      var userTypeEnum = UserTypeEnum.getEnum(currentUser.getUserType());
      if (request.getRoleType() == 1 && !userTypeEnum.isInnerUser()) {
         // 非内部用户不可新增通用角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      if (request.getRoleType() == 2 && !(userTypeEnum.isGroupType() || userTypeEnum.isInnerUser())) {
         // 非集团层用户不可新增集团角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      if (RoleTypeEnum.MALL_GROUP.getCode() == request.getRoleType() && request.getGroupId() == null) {
         throw new BizException(ExceptionEnum.GROUP_ROLE_TYPE_MUST_HAVE_GROUP_ID);
      }
      if (RoleTypeEnum.MALL.getCode() == request.getRoleType() && request.getMallId() == null) {
         throw new BizException(ExceptionEnum.MALL_ROLE_TYPE_MUST_HAVE_MALL_ID);
      }

      RoleTypeEnum roleType = RoleTypeEnum.getEnum(request.getRoleType());
      roleService.insertRole(roleType, request.getName(), request.getDesc(),
              request.getGroupId(), request.getMallId(), request.getSiteIds(),
              request.getPermissionIds(), currentUser.getId(), currentUser.getName());
      return true;
   }

   /**
    * 更新角色
    *
    * @param id      角色id
    * @param request 更新角色参数类
    * @throws BizException
    */
   @PostMapping("/update/{id}")
   @CheckPermission(PermissionList.RoleEdit)
   public boolean updateRole(@PathVariable @Min(1) long id, @RequestBody @Validated UpdateRoleRequest request) throws BizException {
      CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
      if (id == 1 && currentUser.getId() != 1) {
         // 非超级管理员用户不可编辑超级管理员角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      var userTypeEnum = UserTypeEnum.getEnum(currentUser.getUserType());
      var role = roleService.getRole(id);
      if (role.getRoleType() == 1 && !userTypeEnum.isInnerUser()) {
         // 非内部用户不可编辑通用角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      if (role.getRoleType() == 2 && !(userTypeEnum.isGroupType() || userTypeEnum.isInnerUser())) {
         // 非集团层用户不可编辑集团角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      roleService.updateRole(id, request.getDesc(), request.getSiteIds(),
              request.getPermissionIds(), currentUser.getId(), currentUser.getName(),
              request.getGroupId(), request.getMallId());
      return true;
   }

   /**
    * 删除角色
    *
    * @param id 角色id
    * @throws BizException
    */
   @PostMapping("/delete/{id}")
   @CheckPermission(PermissionList.RoleEdit)
   public boolean deleteRole(@PathVariable @Min(1) long id) throws BizException {
      CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
      if (id == 1 && currentUser.getId() != 1) {
         // 非超级管理员用户不可编辑超级管理员角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      var userTypeEnum = UserTypeEnum.getEnum(currentUser.getUserType());
      var role = roleService.getRole(id);
      if (role.getRoleType() == 1 && !userTypeEnum.isInnerUser()) {
         // 非内部用户不可编辑通用角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      if (role.getRoleType() == 2 && !(userTypeEnum.isGroupType() || userTypeEnum.isInnerUser())) {
         // 非集团层用户不可编辑集团角色
         throw new BizException(ExceptionEnum.NO_PERMISSION);
      }
      roleService.deleteRole(id);
      return true;
   }
}
