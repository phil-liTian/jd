package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.client.AuthApi;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.CheckPermissionRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetPermissionRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.dao.PermissionDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.RoleDao;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionSimple;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionStructure;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.pojo.Role;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.NonNull;
import org.apache.commons.collections4.ListUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 权限服务
 *
 * @author damon
 * @date 2020-08-19
 */
@Service
public class PermissionService {

    @Autowired
    private PermissionDao permissionDao;

    @Autowired
    private RoleDao roleDao;

    @Resource
    private AuthApi authApi;

    /**
     * 获取当前登录用户
     */
    private CMSUserDTO currentUser() {
        return AuthContextUtil.getCurrentUser();
    }

    /**
     * 查询权限信息
     *
     * @param id 权限id
     * @return
     */
    public Permission getPermission(long id) {
        return permissionDao.getPermission(id);
    }

    /**
     * 通过站点id查询当前站点下的权限集合
     *
     * @param siteId 站点id
     * @return
     */
    public List<Permission> listPermissions(int siteId) {
        return permissionDao.listPermissions(siteId);
    }

    /**
     * 查询
     *
     * @param permissionIdList 权限ID集合
     * @param siteId           站点ID
     * @return
     */
    public List<Permission> getPermissionList(List<Long> permissionIdList, Integer siteId) {
        return permissionDao.getPermissionList(permissionIdList, siteId);
    }

    /**
     * 查询权限集合，返回必要字段
     *
     * @param siteIds 站点id列表
     * @return
     */
    public List<PermissionSimple> listSimplePermissions(List<Integer> siteIds) {
        return permissionDao.listSimplePermissions(siteIds);
    }


    /**
     * 查询权限集合（含层级结构）
     *
     * @param siteIds 站点id列表
     * @return
     */
    public List<PermissionStructure> listStructurePermissions(List<Integer> siteIds, long roleId) {
        List<PermissionSimple> permissions = listSimplePermissions(siteIds);

        // 当前用户及所选角色筛选
        if (!currentUser().getUserType().equals(UserTypeEnum.INNER_USER.getCode())) {

            var userRoles = roleDao.getRoleByIds(currentUser().getRoleIdList());
            var userPermission = new ArrayList<Long>();
            for (var r : userRoles) {
                userPermission.addAll(r.getPermissionIdList());
            }
            if (roleId > 0) {
                var selectRole = roleDao.getRole(roleId);
                userPermission.addAll(selectRole.getPermissionIdList());
            }
            var childPermissions = permissions.stream().filter(x -> userPermission.contains(x.getId())).collect(Collectors.toList());
            var parentIds = childPermissions.stream().map(PermissionSimple::getParentId).collect(Collectors.toList());
            var parentPermissions = permissions.stream().filter(x -> parentIds.contains(x.getId())).collect(Collectors.toList());
            permissions = ListUtils.union(childPermissions, parentPermissions);
        }

        if (CollectionUtils.isEmpty(permissions)) {
            return new ArrayList<>();
        }

        HashMap<Long, PermissionStructure> maps = new HashMap<>();
        for (PermissionSimple permission : permissions) {
            // 父权限
            if (permission.getParentId() == null) {
                if (!maps.containsKey(permission.getId())) {
                    PermissionStructure ps = new PermissionStructure(permission.getSiteId(), permission.getId(), permission.getParentId(), permission.getName(), permission.getDesc(), new ArrayList<>());
                    maps.put(permission.getId(), ps);
                }
            }
            // 子权限
            else {
                // 当前子权限的父权限还未添加到 maps 中
                if (!maps.containsKey(permission.getParentId())) {
                    Optional<PermissionSimple> simpleOptional = permissions.stream().filter(p -> p.getId() == permission.getParentId()).findFirst();
                    if (simpleOptional.isPresent()) {
                        PermissionSimple parentPermission = simpleOptional.get();
                        PermissionStructure ps = new PermissionStructure(permission.getSiteId(), parentPermission.getId(), permission.getParentId(), parentPermission.getName(), parentPermission.getDesc(), new ArrayList<>());
                        maps.put(ps.getId(), ps);
                    }
                }

                // 将子权限添加到相应的父节点中
                PermissionStructure parent = maps.get(permission.getParentId());
                if (parent != null) {
                    List<PermissionStructure> children = parent.getChildren();
                    children.add(new PermissionStructure(permission.getSiteId(), permission.getId(), permission.getParentId(), permission.getName(), permission.getDesc(), new ArrayList<>()));
                }
            }
        }

        return new ArrayList<>(maps.values());
    }

    /**
     * 站点下的权限名称是否存在
     *
     * @param siteId 站点id
     * @param name   权限名称
     * @return
     */
    public boolean isExistName(int siteId, @NonNull String name) {
        return isExistName(siteId, name, null);
    }

    /**
     * 站点下的权限名称是否存在
     *
     * @param siteId              站点id
     * @param name                权限名称
     * @param excludePermissionId 权限id，判断是否存在时，排除此权限id对应的数据
     * @return
     */
    public boolean isExistName(int siteId, @NonNull String name, @Nullable Long excludePermissionId) {
        return permissionDao.isExistName(siteId, name, excludePermissionId);
    }

    /**
     * 新增权限
     *
     * @param siteId   站点id
     * @param parentId 父权限id，若是新增权限组，该字段为 null
     * @param name     权限名称
     * @param desc     权限描述
     * @throws BizException
     */
    public void insertPermission(int siteId, Long parentId, @NonNull String name, @NonNull String desc) throws
            BizException {
        if (isExistName(siteId, name)) {
            throw new BizException(ExceptionEnum.PERMISSION_NAME_EXIST);
        }
        permissionDao.insertPermission(siteId, parentId, name, desc);
    }

    /**
     * 删除权限
     *
     * @param id 权限id
     * @throws BizException
     */
    public void deletePermission(long id) throws BizException {
        permissionDao.deletePermission(id);
    }

    /**
     * 更新权限名称和描述
     *
     * @param id       权限id
     * @param parentId 父级权限id
     * @param name     权限名称
     * @param desc     权限描述
     * @throws BizException
     */
    public void updatePermission(long id, Long parentId, @NonNull String name, @NonNull String desc) throws
            BizException {
        Permission permission = getPermission(id);
        if (permission == null) {
            throw new BizException(ExceptionEnum.PERMISSION_NOT_EXIST);
        }
        if (isExistName(permission.getSiteId(), name, id)) {
            throw new BizException(ExceptionEnum.PERMISSION_NAME_EXIST);
        }

        permissionDao.updatePermission(id, parentId, name, desc);
    }

    /**
     * 获取当前登录用户所有权限
     *
     * @return 当前登录用户所有权限点
     */
    public List<PermissionSimpleDTO> getCurrentPermission() {
        var currentRoles = roleDao.getRoleByIds(currentUser().getRoleIdList());
        List<Long> permissionIds = new ArrayList<Long>();
        for (Role role : currentRoles) {
            permissionIds = ListUtils.union(permissionIds, role.getPermissionIdList());
        }
        var permissionList = ListUtils.emptyIfNull(permissionDao.getPermissionList(permissionIds));
        return ModelConverter.toVos(permissionList, PermissionSimpleDTO.class);
    }

    /**
     * 验证用户是否有权限
     */
    public boolean checkPermission(CheckPermissionRequest request) {
        Map<String, Object> map = new HashMap<>();
        map.put("userId", currentUser().getId());
        map.put("permissionName", request.getPermission());
        map.put("siteId", request.getSiteId());
        try {
            var permissionResponse = authApi.appointHasPermission(map);
            if (permissionResponse == null) return false;
            return permissionResponse.code.equals(1) && permissionResponse.data.equals(true);
        } catch (Exception e) {
            return false;
        }
    }
    /**
     * 查询权限点列表
     */
    public List<PermissionDTO> getPermissions(GetPermissionRequest request) {
        var permissionIds = request.getPermissionIds();
        var siteIds = request.getSiteIds();
        List<Permission> list = permissionDao.getPermissions(permissionIds, siteIds);
        var dtoList = ModelConverter.toVos(list, PermissionDTO.class);
        return dtoList;
    }
}
