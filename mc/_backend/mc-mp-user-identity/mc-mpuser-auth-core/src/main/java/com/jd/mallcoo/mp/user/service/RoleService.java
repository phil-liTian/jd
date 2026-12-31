package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.dao.RoleDao;
import com.jd.mallcoo.mp.user.domain.RolePageQuery;
import com.jd.mallcoo.mp.user.enums.RoleTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.Role;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.ConcurrentHashMap;

/**
 * @author damon
 * @date 2020-08-17
 */
@Service
public class RoleService {

    @Value("${need.roleIds:}")
    private String needRoleIds;

    @Autowired
    private RoleDao roleDao;



    private final Map<Long, String> roleIdCache = new ConcurrentHashMap<>();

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
    public Pager<Role> listAllRoles(@NonNull RoleTypeEnum roleType, Long groupId, Long mallId, String keyword, int pageIndex, int pageSize) {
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
    public Pager<Role> listRoles(@NonNull CMSUser currentUser, RoleTypeEnum roleType, Long groupId, Long mallId, String keyword, int pageIndex, int pageSize) {
        // 内部用户可查询所有数据
        if (UserTypeEnum.INNER_USER.getCode() == currentUser.getUserType()) {
            return listAllRoles(roleType, groupId, mallId, keyword, pageIndex, pageSize);
        }

        // 运营用户可查管辖商场的商场角色/管辖集团对应的集团角色 和分配给自己的通用角色
        if (UserTypeEnum.OPERATION_USER.getCode() == currentUser.getUserType()) {
            List<Long> queryableGroupIds = new ArrayList<>();
            List<Long> queryableMallIds = new ArrayList<>();
            if (!CollectionUtils.isEmpty(currentUser.getMallIdList())) {

                // TODO query from other service
                queryableGroupIds = null;
                queryableMallIds = currentUser.getMallIdList();
            }

            return listOptionRoles(new RolePageQuery(roleType, groupId, mallId, keyword, queryableGroupIds, queryableMallIds, currentUser.getRoleIdList(), pageIndex, pageSize));
        }

        // 集团用户只可查管辖商场的商场角色/管辖集团对应的集团角色  和所有分配给自己的通用角色
        if (UserTypeEnum.MALL_GROUP_USER.getCode() == currentUser.getUserType()) {
            return listOptionRoles(new RolePageQuery(roleType, groupId, mallId, keyword, currentUser.getGroupIdList(), currentUser.getMallIdList(), currentUser.getRoleIdList(), pageIndex, pageSize));
        }

        // 其他用户只可查商场角色 和分配给自己的集团角色/通用角色
        List<Long> otherQueryableMallIds = new ArrayList<>();
        if (!CollectionUtils.isEmpty(currentUser.getMallIdList())) {
            otherQueryableMallIds = currentUser.getMallIdList();
        }

        RolePageQuery pageQuery = new RolePageQuery(roleType, groupId, mallId, keyword, otherQueryableMallIds, currentUser.getRoleIdList(), pageIndex, pageSize);

        return listOtherRoles(pageQuery);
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
    public void insertRole(@NonNull RoleTypeEnum roleType, @NonNull String name, String desc, Long groupId, Long mallId, @NonNull List<Integer> siteIds, @NonNull List<Long> permissionIds) throws BizException {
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
        // TODO creator creatorId updator updatorId

        roleDao.insertRole(role);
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
    public void updateRole(long roleId, String desc, @NonNull List<Integer> siteIds, @NonNull List<Long> permissionIds) throws BizException {
        roleDao.updateRole(roleId, desc, siteIds, permissionIds);
    }

    /**
     * 通过角色id删除角色
     *
     * @param roleId 角色id
     * @throws BizException
     */
    public void deleteRole(long roleId) throws BizException {
        roleDao.deleteRole(roleId);
    }

    /**
     * 通过角色id集合查询角色列表
     *
     * @param roleIds 角色id集合
     * @return
     */
    public List<Role> listRoles(List<Long> roleIds) {
        return roleDao.listRoles(roleIds);
    }

    public List<Long> getRoleIdsByRoleName() {
        List<Long> roleIds = new ArrayList<>();
        for (String s : needRoleIds.split(",")) {
            Long roleId = Long.parseLong(s);
            roleIds.add(roleId);
        }
        return roleIds;
    }

    public List<String> getRoleNames(List<Long> roleIds) {
        List<String> roleNames = new ArrayList<>();
        for (Long roleId : roleIds) {
            String roleName = roleIdCache.get(roleId);
            if (StringUtils.hasText(roleName)) {
                roleNames.add(roleName);
            }else {
                Role role = roleDao.getRole(roleId);
                if (role != null) {
                    roleIdCache.put(roleId,role.getName());
                    roleNames.add(role.getName());
                }
            }
        }
        return roleNames;
    }
}
