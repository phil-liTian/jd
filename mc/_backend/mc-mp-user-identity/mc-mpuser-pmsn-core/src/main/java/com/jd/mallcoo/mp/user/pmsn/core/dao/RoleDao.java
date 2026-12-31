package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.enums.RoleTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.RolePageQuery;
import com.jd.mallcoo.mp.user.pojo.Role;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;
import org.springframework.util.StringUtils;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 角色仓储
 *
 * @author damon
 * @date 2020-08-13
 */
@Component
public class RoleDao {
   private static final String ID = "id";
   private static final String MALL_ID = "MallID";
   private static final String GROUP_ID = "GroupID";
   private static final String PERMISSION_IDS = "PermissionIDList";
   private static final String SITE_IDS = "SiteIDList";
   private static final String ROLE_TYPE = "RoleType";
   private static final String ROLE_NAME = "Name";
   private static final String MALL_GROUP_ID = "MallGroupID";
   private static final String NAME = "Name";
   private static final String DESC = "Desc";
   private static final String UPDATOR = "Updator";
   private static final String UPDATOR_ID = "UpdatorID";
   private static final String UPDATE_TIME = "UpdateTime";
   private static final String STATUS = "Status";
   private static final String VERSION = "Version";

   /**
    * 默认排序
    */
   private static final Sort DEFAULT_SORT = Sort.by(Sort.Order.desc(ID));

   /**
    * 分页查询排序
    */
   private static final Sort PAGER_SORT_DESC = Sort.by(Sort.Direction.DESC, ROLE_TYPE, ID);

   private static final Sort PAGER_SORT_ASC = Sort.by(Sort.Direction.ASC, ROLE_TYPE, ID);

   @Autowired
   private MongoTemplate mongoTemplate;


   /**
    * 通过角色id集合统计角色数量
    *
    * @param roleIds 角色id集合
    * @return
    */
   public long countRoles(@NonNull List<Long> roleIds) {
      if (roleIds.isEmpty()) {
         return 0;
      }

      Query query = new Query(Criteria.where(ID).in(roleIds));
      long totalCount = mongoTemplate.count(query, Role.class);

      return totalCount;
   }

   /**
    * 通过角色id集合和权限id查询角色列表
    *
    * @param roleIds      角色id集合
    * @param permissionId 权限id
    * @return
    */
   public List<Role> listRolesByPermission(@NonNull List<Long> roleIds, long permissionId) {
      if (roleIds.isEmpty()) {
         return new ArrayList<>();
      }

      Pattern pattern = Pattern.compile("^.*" + permissionId + ".*$", Pattern.CASE_INSENSITIVE);
      Query query = new Query(Criteria.where(ID).in(roleIds).and(PERMISSION_IDS).regex(pattern));
      List<Role> roles = mongoTemplate.find(query, Role.class);

      return roles;
   }

   /**
    * 通过角色id集合查询包含的权限id集合
    *
    * @param roleIds 角色id集合
    * @return
    */
   public List<Long> listPermissionIds(@NonNull List<Long> roleIds) {
      if (roleIds.isEmpty()) {
         return new ArrayList<>();
      }

      Query query = new Query(Criteria.where(ID).in(roleIds));
      List<Role> roles = mongoTemplate.find(query, Role.class);

      if (roles.isEmpty()) {
         return new ArrayList<>();
      }

      ArrayList<Long> permissionIds = new ArrayList<Long>();
      roles.forEach(role -> {
         permissionIds.addAll(role.getPermissionIdList());
      });

      return permissionIds;
   }

   /**
    * 通过商场id查询角色集合
    *
    * @param mallId 商场id
    * @return
    */
   public List<Role> getRoleByIds(long mallId) {
      if (mallId < 0) {
         return new ArrayList<>();
      }

      Query query = new Query(Criteria.where(MALL_ID).is(mallId));
      query.with(DEFAULT_SORT);

      List<Role> roles = mongoTemplate.find(query, Role.class);

      return roles;
   }

   /**
    * 通过角色id集合和商场id集合查询角色集合
    *
    * @param roleIds 角色id集合
    * @param mallIds 商场id集合
    * @return
    */
   public List<Role> getRoleByIds(List<Long> roleIds, List<Long> mallIds) {
      Query query = new Query();
      if (roleIds != null && !roleIds.isEmpty() && mallIds != null && !mallIds.isEmpty()) {
         Criteria criteria = new Criteria().and(ID).in(roleIds);
         criteria.andOperator(new Criteria().and(MALL_ID).is(null).orOperator(new Criteria().and(MALL_ID).is(0)));
         criteria.orOperator(new Criteria().and(MALL_ID).in(mallIds));
         query.addCriteria(criteria);
      } else {
         if (roleIds != null && !roleIds.isEmpty()) {
            query.addCriteria(new Criteria().and(ID).in(roleIds));
         }
         if (mallIds != null && !mallIds.isEmpty()) {
            query.addCriteria(new Criteria().and(MALL_ID).in(mallIds));
         }
      }

      List<Role> roles = mongoTemplate.find(query, Role.class);

      return roles;
   }

   /**
    * 分页查询角色列集合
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
      Query query = buildCommonQuery(roleType, groupId, mallId, keyword);
      return getRoleByIds(pageIndex, pageSize, query, PAGER_SORT_ASC);
   }


   /**
    * 分页查询角色集合（运营用户和集团用户）
    *
    * @param pageQuery 分页查询参数
    * @return
    */
   public Pager<Role> listOptionRoles(@NonNull RolePageQuery pageQuery) {
      Query query = buildCommonQuery(pageQuery.getRoleType(), pageQuery.getGroupId(), pageQuery.getMallId(), pageQuery.getKeyword());

      Criteria criteria = new Criteria();
      if (UserTypeEnum.getEnum(pageQuery.getUserType()).isGroupType()) {
         criteria.orOperator(
                 Criteria.where(ROLE_TYPE).is(RoleTypeEnum.CURRENCY.getCode()).and(ID).in(pageQuery.getQueryableRoleIds()),
                 Criteria.where(ROLE_TYPE).is(RoleTypeEnum.MALL.getCode()).and(MALL_ID).in(pageQuery.getQueryableMallIds()),
                 Criteria.where(ROLE_TYPE).is(RoleTypeEnum.MALL_GROUP.getCode()).and(MALL_GROUP_ID).in(pageQuery.getQueryableGroupIds()));
      }else {
         criteria.orOperator(
                 Criteria.where(ROLE_TYPE).is(RoleTypeEnum.CURRENCY.getCode()).and(ID).in(pageQuery.getQueryableRoleIds()),
                 Criteria.where(ROLE_TYPE).is(RoleTypeEnum.MALL.getCode()).and(MALL_ID).in(pageQuery.getQueryableMallIds()),
                 Criteria.where(ROLE_TYPE).is(RoleTypeEnum.MALL_GROUP.getCode()).and(ID).in(pageQuery.getQueryableRoleIds()));
      }
      query.addCriteria(criteria);

      return getRoleByIds(pageQuery.getPageIndex(), pageQuery.getPageSize(), query, PAGER_SORT_ASC);
   }

   /**
    * 分页查询角色集合（其他用户）
    *
    * @param pageQuery 分页查询参数
    * @return
    */
   public Pager<Role> listOtherRoles(@NonNull RolePageQuery pageQuery) {
      Query query = buildCommonQuery(pageQuery.getRoleType(), pageQuery.getGroupId(), pageQuery.getMallId(), pageQuery.getKeyword());

      Criteria criteria = new Criteria();
      criteria.orOperator(
              Criteria.where(ROLE_TYPE).is(RoleTypeEnum.CURRENCY.getCode()).and(ID).in(pageQuery.getQueryableRoleIds()),
              Criteria.where(ROLE_TYPE).is(RoleTypeEnum.MALL.getCode()).and(MALL_ID).in(pageQuery.getQueryableMallIds()),
              Criteria.where(ROLE_TYPE).is(RoleTypeEnum.MALL_GROUP.getCode()).and(MALL_GROUP_ID).in(pageQuery.getQueryableGroupIds()));
      query.addCriteria(criteria);

      return getRoleByIds(pageQuery.getPageIndex(), pageQuery.getPageSize(), query, PAGER_SORT_ASC);
   }

   /**
    * 构建通用查询条件
    *
    * @param roleType 角色类型
    * @param groupId  集团id
    * @param mallId   商场id
    * @param keyword  搜索关键字
    * @return
    */
   private Query buildCommonQuery(RoleTypeEnum roleType, Long groupId, Long mallId, String keyword) {
      Query query = new Query();

      if (roleType != null) {
         query.addCriteria(Criteria.where(ROLE_TYPE).is(roleType.getCode()));
      }
      if (groupId != null && groupId > 0) {
         query.addCriteria(Criteria.where(MALL_GROUP_ID).is(groupId));
      }
      if (mallId != null && mallId > 0) {
         query.addCriteria(Criteria.where(MALL_ID).is(mallId));
      }
      if (!StringUtils.isEmpty(keyword)) {
         Pattern pattern = Pattern.compile("^.*" + keyword + ".*$", Pattern.CASE_INSENSITIVE);
         query.addCriteria(Criteria.where(NAME).regex(pattern));

         //Criteria criteria =new Criteria().orOperator(Criteria.where(NAME).regex(pattern),Criteria.where(DESC).regex(pattern));
         //query.addCriteria(criteria);
      }
      return query;
   }

   /**
    * 分页查询角色集合
    *
    * @param pageIndex 页索引
    * @param pageSize  页大小
    * @param query     查询条件
    * @param sort      排序
    * @return
    */
   private Pager<Role> getRoleByIds(int pageIndex, int pageSize, Query query, Sort sort) {
      long totalCount = mongoTemplate.count(query, Role.class);
      if (totalCount == 0) {
         return new Pager<>(pageIndex, pageSize, totalCount, new ArrayList<>());
      }

      query.limit(pageSize).skip((pageIndex - 1) * pageSize).with(sort);
      List<Role> roles = mongoTemplate.find(query, Role.class);

      return new Pager<>(pageIndex, pageSize, totalCount, roles);
   }

   /**
    * 查询通用角色集合
    *
    * @return
    */
   public List<Role> listCurrencyRoles() {
      Query query = new Query(Criteria.where(ROLE_TYPE).is(RoleTypeEnum.CURRENCY.getCode()));
      query.with(DEFAULT_SORT);
      List<Role> roles = mongoTemplate.find(query, Role.class);

      return roles;
   }

   /**
    * 查询有效角色集合
    *
    * @return
    */
   public List<Role> getRoleByIds() {
      Query query = new Query().with(DEFAULT_SORT);
      List<Role> roles = mongoTemplate.find(query, Role.class);

      return roles;
   }

   /**
    * 角色名称是否存在
    *
    * @param roleName 角色名称
    * @return
    */
   public boolean isExistName(@NonNull String roleName) {
      Query query = new Query(Criteria.where(ROLE_NAME).is(roleName));
      boolean exist = mongoTemplate.exists(query, Role.class);

      return exist;
   }

   /**
    * 角色名称是否存在
    *
    * @param roleName       角色名称
    * @param excludedRoleId 排除的角色id，该角色对应的角色名称不参与判断
    * @return
    */
   public boolean isExistName(@NonNull String roleName, long excludedRoleId) {
      Query query = new Query(Criteria.where(ROLE_NAME).is(roleName).and(ID).ne(excludedRoleId));
      boolean exist = mongoTemplate.exists(query, Role.class);

      return exist;
   }

   /**
    * 通过角色id查询角色信息
    *
    * @param roleId 角色id
    * @return
    */
   public Role getRole(long roleId) {
      Role role = mongoTemplate.findById(roleId, Role.class);

      return role;
   }

   /**
    * 通过角色名称查询角色信息
    *
    * @param roleName 角色名称
    * @return
    */
   public Role getRole(@NonNull String roleName) {
      Query query = new Query(Criteria.where(ROLE_NAME).is(roleName));
      Role role = mongoTemplate.findOne(query, Role.class);

      return role;
   }

   /**
    * 新增角色信息
    *
    * @param role 要保存的角色实体
    */
   public void insertRole(@NonNull Role role) {
      mongoTemplate.insert(role);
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
   public Role updateRole(long roleId, String desc, @NonNull List<Integer> siteIds,
                          @NonNull List<Long> permissionIds, Long userId, String userName, Long groupId, Long mallId) throws BizException {
      Query query = new Query(Criteria.where(ID).is(roleId));
      Update update = new Update()
              .set(DESC, desc)
              .set(SITE_IDS, siteIds)
              .set(PERMISSION_IDS, permissionIds)
              .set(UPDATOR, userName)
              .set(UPDATOR_ID, userId)
              .set(UPDATE_TIME, LocalDateTime.now())
              .inc(VERSION, 1);
      if (groupId != null && groupId > 0) {
         update.set(MALL_GROUP_ID, groupId);
      }
      if (mallId != null && mallId > 0) {
         update.set(MALL_ID, mallId);
      }

      Role updatedRole = mongoTemplate.findAndModify(query, update, FindAndModifyOptions.options().returnNew(true), Role.class);
      if (updatedRole == null) {
         throw new BizException(ExceptionEnum.ROLE_NOT_EXIST);
      }

      return updatedRole;
   }

   /**
    * 还原角色到指定版本（全量覆盖描述、站点、权限点、集团/商场归属）
    * <p>
    * 版本号条件放在更新条件里，保证并发编辑时只有一个请求能还原成功。
    *
    * @param roleId          角色id
    * @param expectedVersion 期望的当前版本号，用于乐观锁校验
    * @param roleType        角色类型
    * @param desc            角色描述
    * @param siteIds         站点id集合
    * @param permissionIds   权限点id集合（已过滤掉不存在的权限点）
    * @param groupId         集团id
    * @param mallId          商场id
    * @param userId          操作人id
    * @param userName        操作人账号
    * @return 还原后的角色
    * @throws BizException
    */
   public Role restoreRole(long roleId, int expectedVersion, int roleType, String desc,
                           @NonNull List<Integer> siteIds, @NonNull List<Long> permissionIds,
                           Long groupId, Long mallId, Long userId, String userName) throws BizException {
      Query query = new Query(Criteria.where(ID).is(roleId));
      if (expectedVersion > 0) {
         query.addCriteria(Criteria.where(VERSION).is(expectedVersion));
      } else {
         // 存量角色没有 Version 字段，等价于 0
         query.addCriteria(new Criteria().orOperator(
                 Criteria.where(VERSION).is(0),
                 Criteria.where(VERSION).exists(false)));
      }

      Update update = new Update()
              .set(DESC, desc)
              .set(SITE_IDS, siteIds)
              .set(PERMISSION_IDS, permissionIds)
              .set(UPDATOR, userName)
              .set(UPDATOR_ID, userId)
              .set(UPDATE_TIME, LocalDateTime.now())
              .inc(VERSION, 1);
      if (roleType == RoleTypeEnum.MALL_GROUP.getCode() && groupId != null) {
         update.set(MALL_GROUP_ID, groupId);
         update.unset(MALL_ID);
      } else if (roleType == RoleTypeEnum.MALL.getCode() && mallId != null) {
         update.set(MALL_ID, mallId);
         update.unset(MALL_GROUP_ID);
      } else {
         update.unset(MALL_GROUP_ID);
         update.unset(MALL_ID);
      }

      Role updatedRole = mongoTemplate.findAndModify(query, update, FindAndModifyOptions.options().returnNew(true), Role.class);
      if (updatedRole == null) {
         // 角色被并发修改或删除，版本号已不是期望值
         throw new BizException(ExceptionEnum.ROLE_VERSION_CONFLICT);
      }

      return updatedRole;
   }

   /**
    * 通过角色id删除角色
    *
    * @param roleId 角色id
    * @throws BizException
    */
   public void deleteRole(@Min(1) long roleId) throws BizException {
      Query query = new Query(Criteria.where(ID).is(roleId));
      Role role = mongoTemplate.findAndRemove(query, Role.class);
      if (role == null) {
         throw new BizException(ExceptionEnum.ROLE_NOT_EXIST);
      }
   }


   /**
    * 查询所有的通用角色 内部用户专用
    */
   public List<Role> getCurrencyRole() {
      Query query = new Query(Criteria.where(ROLE_TYPE).is(1).and("_id").ne(1));
      query.with(DEFAULT_SORT);
      return mongoTemplate.find(query, Role.class);
   }

   /**
    * 查询所有的通用角色 运营用户专用
    *
    * @param roleIds 角色Id范围
    */
   public List<Role> getCurrencyRole(List<Long> roleIds) {
      Query query = new Query(Criteria.where(ROLE_TYPE).is(1).and(ID).in(roleIds));
      query.with(DEFAULT_SORT);
      return mongoTemplate.find(query, Role.class);
   }

   /**
    * 角色ID查询
    *
    * @param roleIds  角色ID限制范围
    * @param mIds     所属组织ID（商场或集团）
    * @param roleType 角色类型
    */
   public List<Role> getRoleByIds(List<Long> roleIds, List<Long> mIds, RoleTypeEnum roleType) {
      if (roleIds == null || roleIds.isEmpty()) {
         return null;
      }
      Criteria criteria = Criteria.where(ID).in(roleIds);
      if (roleType == RoleTypeEnum.MALL_GROUP) {
         criteria.and(ROLE_TYPE).is(roleType.getCode()).and(MALL_GROUP_ID).in(mIds);
      } else if (roleType == RoleTypeEnum.MALL) {
         criteria.and(ROLE_TYPE).is(roleType.getCode()).and(MALL_ID).in(mIds);
      } else {
         return null;
      }
      Query query = new Query(criteria);
      query.with(DEFAULT_SORT);
      return mongoTemplate.find(query, Role.class);
   }

   /**
    * 角色ID查询
    *
    * @param roleIds 角色ID限制范围
    */
   public List<Role> getRoleByIds(List<Long> roleIds) {
      if (roleIds == null || roleIds.isEmpty()) {
         return null;
      }
      Query query = new Query(Criteria.where(ID).in(roleIds));
      query.with(DEFAULT_SORT);
      return mongoTemplate.find(query, Role.class);
   }

   /**
    * 集团ID查询集团角色
    *
    * @param mallGroupIds 集团ID列表
    */
   public List<Role> getMallGroupRole(@NotNull List<Long> mallGroupIds) {
      if (mallGroupIds == null || mallGroupIds.isEmpty()) {
         return null;
      }
      Query query = new Query(Criteria.where(ROLE_TYPE).is(RoleTypeEnum.MALL_GROUP.getCode()).and(MALL_GROUP_ID).in(mallGroupIds));
      query.with(DEFAULT_SORT);
      return mongoTemplate.find(query, Role.class);
   }

   /**
    * 商场ID查询商场角色
    *
    * @param mallIds 商场ID列表
    */
   public List<Role> getMallRole(List<Long> mallIds) {
      if (mallIds == null || mallIds.isEmpty()) {
         return null;
      }
      Query query = new Query(Criteria.where(ROLE_TYPE).is(RoleTypeEnum.MALL.getCode()).and(MALL_ID).in(mallIds));
      query.with(DEFAULT_SORT);
      return mongoTemplate.find(query, Role.class);
   }

   /**
    * 更新角色的权限、菜单、应用关联
    */
   public void updateRolePermission(Long roleId, List<Long> permissionIds, List<String> menuIds, List<String> appIds) {
      Query query = new Query(Criteria.where(ID).is(roleId));
      Update update = new Update()
              .set(PERMISSION_IDS, permissionIds)
              .set("MenuIDList", menuIds)
              .set("AppIDList", appIds)
              .set(UPDATE_TIME, LocalDateTime.now());
      mongoTemplate.updateFirst(query, update, Role.class);
   }
}
