package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mall.service.MallGroupService;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.LoadingRoleRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RoleCheckDto;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RoleGroupDTO;
import com.jd.mallcoo.mp.user.enums.RoleTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.dao.MpUserDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.RoleDao;
import com.jd.mallcoo.mp.user.pmsn.core.domain.RolePageQuery;
import com.jd.mallcoo.mp.user.pojo.Role;
import lombok.NonNull;
import org.apache.commons.collections4.ListUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * @author damon
 * @date 2020-08-17
 */
@Service
public class RoleService {

   @Autowired
   private RoleDao roleDao;
   @Autowired
   private MpUserDao userDao;
   @Autowired
   private MallService mallService;
   @Autowired
   private MallGroupService mallGroupService;
   @Autowired
   private RoleVersionService roleVersionService;

   /**
    * 获取当前登录用户
    */
   private CMSUserDTO currentUser() {
      return AuthContextUtil.getCurrentUser();
   }

   /**
    * 通过角色id查询角色信息
    *
    * @param roleId 角色id
    * @return
    */
   public Role getRole(long roleId) {
      return roleDao.getRole(roleId);
   }

   /**
    * 通过角色名称查询角色信息
    *
    * @param roleName 角色名称
    * @return
    */
   public Role getRole(String roleName) {
      return roleDao.getRole(roleName);
   }

   /**
    * 分页查询角色集合
    *
    * @param roleType  角色类型
    * @param groupId   集团id
    * @param mallId    商场id
    * @param keyword   搜索关键字
    * @param pageIndex 页索引
    * @param pageSize  页大小
    * @return
    */
   public Pager<Role> listAllRoles(RoleTypeEnum roleType, Long groupId, Long mallId, String keyword, int pageIndex, int pageSize) {
      return roleDao.listAllRoles(roleType, groupId, mallId, keyword, pageIndex, pageSize);
   }

   /**
    * 分页查询角色集合（运营用户和集团用户）
    *
    * @param pageQuery 分页查询参数
    * @return
    */
   public Pager<Role> listOptionRoles(@NonNull RolePageQuery pageQuery) {
      return roleDao.listOptionRoles(pageQuery);
   }

   /**
    * 分页查询角色集合（其他用户）
    *
    * @param pageQuery 分页查询参数
    * @return
    */
   public Pager<Role> listOtherRoles(@NonNull RolePageQuery pageQuery) {
      return roleDao.listOtherRoles(pageQuery);
   }

   /**
    * 分页查询角色集合
    *
    * @param currentUser 当前登录用户
    * @param roleType    角色类型
    * @param groupId     集团id
    * @param mallId      商场id
    * @param keyword     搜索关键字
    * @param pageIndex   页索引
    * @param pageSize    页大小
    * @return
    */
   public Pager<Role> listRoles(@NonNull CMSUserDTO currentUser, RoleTypeEnum roleType, Long groupId, Long mallId, String keyword, int pageIndex, int pageSize) {
      // 内部用户可查询所有数据
      if (currentUser.getUserType().equals(UserTypeEnum.INNER_USER.getCode())) {
         return listAllRoles(roleType, groupId, mallId, keyword, pageIndex, pageSize);
      } else {
         return listOptionRoles(new RolePageQuery(roleType,currentUser.getUserType(), groupId, mallId, keyword, currentUser.getGroupIdList(), currentUser.getMallIdList(), currentUser.getRoleIdList(), pageIndex, pageSize));
      }
   }

   /**
    * 角色名称是否存在
    *
    * @param roleName 角色名称
    * @return
    */
   public boolean isExistName(@NonNull String roleName) {
      return roleDao.isExistName(roleName);
   }

   /**
    * 新增角色
    *
    * @param roleType      角色类型
    * @param name          角色名称
    * @param desc          角色描述
    * @param groupId       集团id
    * @param mallId        商场id
    * @param siteIds       角色拥有的站点id集合
    * @param permissionIds 角色拥有的权限id集合
    * @throws BizException
    */
   public Role insertRole(@NonNull RoleTypeEnum roleType, @NonNull String name, String desc,
                          Long groupId, Long mallId, @NonNull List<Integer> siteIds,
                          @NonNull List<Long> permissionIds, Long userId, String userName) throws BizException {
      if (isExistName(name)) {
         throw new BizException(ExceptionEnum.ROLE_NAME_EXIST);
      }
      Role role = new Role();
      role.setRoleType(roleType.getCode());
      role.setName(name);
      role.setDesc(desc);
      role.setGroupId(groupId);
      role.setMallId(mallId);
      role.setSiteIds(siteIds);
      role.setPermissionIdList(permissionIds);
      role.setCreateTime(LocalDateTime.now());
      role.setUpdateTime(LocalDateTime.now());
      role.setCmsUserId(userId);
      role.setCmsUserName(userName);
      role.setCreator(userName);
      role.setCreatorId(userId);
      role.setVersion(1);

      roleDao.insertRole(role);
      roleVersionService.recordCreate(role, currentUser());

      return role;
   }

   /**
    * 更新角色
    *
    * @param roleId        角色id
    * @param desc          角色描述
    * @param siteIds       角色拥有的站点id集合
    * @param permissionIds 角色拥有的权限id集合
    * @throws BizException
    */
   public void updateRole(long roleId, String desc, @NonNull List<Integer> siteIds,
                          @NonNull List<Long> permissionIds, Long userId, String userName, Long groupId, Long mallId) throws BizException {
      Role role = roleDao.getRole(roleId);
      if (role == null) {
         throw new BizException(ExceptionEnum.ROLE_NOT_EXIST);
      }
      if (isSameContent(role, desc, siteIds, permissionIds, groupId, mallId)) {
         // 内容没有变化，不产生变更记录
         return;
      }

      // 存量角色第一次编辑时补一条编辑前的基线版本
      roleVersionService.ensureBaseline(role);

      Role updatedRole = roleDao.updateRole(roleId, desc, siteIds, permissionIds, userId, userName, groupId, mallId);
      roleVersionService.recordEdit(updatedRole, currentUser());
   }

   /**
    * 通过角色id删除角色
    *
    * @param roleId 角色id
    * @throws BizException
    */
   public void deleteRole(long roleId) throws BizException {
      roleDao.deleteRole(roleId);
      roleVersionService.deleteByRoleId(roleId);
   }

   /**
    * 判断本次编辑的内容与角色当前内容是否一致
    */
   private boolean isSameContent(Role role, String desc, List<Integer> siteIds, List<Long> permissionIds,
                                 Long groupId, Long mallId) {
      if (!Objects.equals(role.getDesc(), desc)) {
         return false;
      }
      if (!isSameElements(role.getSiteIds(), siteIds)) {
         return false;
      }
      if (!isSameElements(role.getPermissionIdList(), permissionIds)) {
         return false;
      }
      if (groupId != null && groupId > 0 && !Objects.equals(role.getGroupId(), groupId)) {
         return false;
      }
      if (mallId != null && mallId > 0 && !Objects.equals(role.getMallId(), mallId)) {
         return false;
      }

      return true;
   }

   private boolean isSameElements(List<?> source, List<?> target) {
      if (source == null || source.isEmpty()) {
         return target == null || target.isEmpty();
      }
      if (target == null) {
         return false;
      }

      return source.size() == target.size() && new HashSet<>(source).equals(new HashSet<>(target));
   }

   /**
    * 通过角色id集合查询角色列表
    *
    * @param roleIds 角色id集合
    * @return
    */
   public List<Role> listRoles(List<Long> roleIds) {
      return roleDao.getRoleByIds(roleIds);
   }

   /**
    * 角色分组查询
    *
    * @param request 查询请求
    * @return 角色分组实体
    */
   public RoleGroupDTO loadingRole(LoadingRoleRequest request) {
      RoleGroupDTO roleModel = new RoleGroupDTO();
      //当前用户角色
      List<Long> currentUserRoles = currentUser().getRoleIdList();
      //编辑用户角色
      List<Long> editUserRoles = new ArrayList<>();
      if (request.getEditUserId() != null && request.getEditUserId() > 0) {
         var editUser = this.userDao.getEditUserByID(request.getEditUserId());
         if (editUser != null) {
            editUserRoles = editUser.getRoleIdList();
         }
      }
      // region 内部用户直接返回所有通用角色
      if (currentUser().getUserType() == UserTypeEnum.INNER_USER.getCode()) {
         var currencyRole = roleDao.getCurrencyRole();
         roleModel.setCurrencyRole(convertDto(currencyRole, null, editUserRoles));
         return roleModel;
      }
      //endregion

      // region 其他用户限制范围查询

      //关联角色ID  = 当前用户角色 ∪ 编辑用户角色(复制账号除外)
      List<Long> selectRoleIds = ListUtils.union(currentUserRoles, editUserRoles);
      if (request.isCopy()) {
         selectRoleIds = currentUserRoles;
      }
      // 关联商场ID
      var groups = mallService.getMallListByIds(request.getMallIds());
      request.setMallGroupIds(new ArrayList<>());
      for (var group : groups) {
         request.getMallGroupIds().add(group.getGroupId());
      }
      List<Role> currencyRole = null;
      List<Role> mallGroupRole = null;
      List<Role> mallRole = null;
      //运营用户查询所有通用角色、带入集团ID查询所有集团角色、带入商场ID查询所有商场角色
      if (currentUser().getUserType() == UserTypeEnum.OPERATION_USER.getCode()){
         //通用角色
         currencyRole = roleDao.getCurrencyRole();
         //集团角色
         mallGroupRole = roleDao.getMallGroupRole(request.getMallGroupIds());
         //商场角色
         mallRole = roleDao.getMallRole(request.getMallIds());
      }
      // 集团用户 - 带入角色ID查询通用角色，带入集团ID查询所有集团角色、带入商场ID查询所有商场角色
      if (currentUser().getUserType() == UserTypeEnum.MALL_GROUP_USER.getCode()) {
         //通用角色
         currencyRole = roleDao.getCurrencyRole(selectRoleIds);
         //集团角色
         mallGroupRole = roleDao.getMallGroupRole(request.getMallGroupIds());
         //商场角色
         mallRole = roleDao.getMallRole(request.getMallIds());
      }
      // 单商场、多商场用户使用相同的角色范围规则
      if (currentUser().getUserType() == UserTypeEnum.MALL_USER.getCode()
              || currentUser().getUserType() == UserTypeEnum.GROUP_MALL_USER.getCode()) {
         //通用角色
         currencyRole = roleDao.getCurrencyRole(selectRoleIds);
         //集团角色
         mallGroupRole = roleDao.getRoleByIds(selectRoleIds, request.getMallGroupIds(), RoleTypeEnum.MALL_GROUP);
         //商场角色
         mallRole = roleDao.getMallRole(request.getMallIds());
      }

      if (currencyRole != null && !currencyRole.isEmpty()) {
         var containsRoleIds = currentUserRoles;
         if (currentUser().getUserType() == UserTypeEnum.OPERATION_USER.getCode()) {
            containsRoleIds = null;
         }
         roleModel.setCurrencyRole(convertDto(currencyRole, containsRoleIds, editUserRoles));
      }
      if (mallGroupRole != null && !mallGroupRole.isEmpty()) {
         var containsRoleIds = currentUserRoles;
         if (currentUser().getUserType() == UserTypeEnum.OPERATION_USER.getCode() || currentUser().getUserType() == UserTypeEnum.MALL_GROUP_USER.getCode()) {
            containsRoleIds = null;
         }
         var mallGroupRoleHash = mallGroupRole.stream().collect((Collectors.groupingBy(Role::getGroupId)));
         for (Map.Entry<Long, List<Role>> entry : mallGroupRoleHash.entrySet()) {
            var mallGroup = mallGroupService.getMallGroup(entry.getKey());
            roleModel.getMallGroupRole().put("[" + mallGroup.getId() + "]" + mallGroup.getName(), convertDto(entry.getValue(), containsRoleIds, editUserRoles));
         }
      }
      if (mallRole != null && !mallRole.isEmpty()) {
         var mallRoleHash = mallRole.stream().collect((Collectors.groupingBy(Role::getMallId)));
         for (Map.Entry<Long, List<Role>> entry : mallRoleHash.entrySet()) {
            var mall = mallService.getMallInfo(entry.getKey());
            roleModel.getMallRole().put("[" + mall.getId() + "]" + mall.getName(), convertDto(entry.getValue(), null, editUserRoles));
         }
      }
      // endregion

      return roleModel;
   }

   // 角色属性赋值
   public List<RoleCheckDto> convertDto(List<Role> roles, List<Long> containsRoleIds, List<Long> editRoleIds) {
      var result = ModelConverter.toVos(roles, RoleCheckDto.class);
      for (RoleCheckDto dto : result) {
         //containsRoleIds为空，角色可操作
         if (containsRoleIds == null || containsRoleIds.size() == 0) {
            dto.setEnable(true);
         }
         //containsRoleIds不为空，在范围内的角色可操作  其他角色不可操作
         else if (containsRoleIds.contains(dto.getId())) {
            dto.setEnable(true);
         }
         //编辑用户的所拥有的角色，赋予check属性
         if (editRoleIds != null && editRoleIds.size() > 0 && editRoleIds.contains(dto.getId())) {
            dto.setCheck(true);
         }
      }
      return result;
   }
}
