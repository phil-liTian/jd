package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.dao.PermissionDao;
import com.jd.mallcoo.mp.user.domain.PermissionSimple;
import com.jd.mallcoo.mp.user.domain.PermissionStructure;
import com.jd.mallcoo.mp.user.pojo.Permission;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Optional;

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
        return permissionDao.getPermissionList(permissionIdList,siteId);
    }

    /**
     * 查询权限集合，返回必要字段
     *
     * @param siteId 站点id
     * @return
     */
    public List<PermissionSimple> listSimplePermissions(int siteId) {
        return permissionDao.listSimplePermissions(siteId);
    }

    /**
     * 查询权限集合（含层级结构）
     *
     * @param siteId 站点id
     * @return
     */
    public List<PermissionStructure> listStructurePermissions(int siteId) {
        List<PermissionSimple> permissions = listSimplePermissions(siteId);

        if (CollectionUtils.isEmpty(permissions)) {
            return new ArrayList<>();
        }

        HashMap<Long, PermissionStructure> maps = new HashMap<>();
        for (PermissionSimple permission : permissions) {
            // 父权限
            if (permission.getParentId() == null) {
                if (!maps.containsKey(permission.getId())) {
                    PermissionStructure ps = new PermissionStructure(permission.getId(), permission.getName(), permission.getDesc(), new ArrayList<>());
                    maps.put(permission.getId(), ps);
                } else {
                    continue;
                }
            }
            // 子权限
            else {
                // 当前子权限的父权限还未添加到 maps 中
                if (!maps.containsKey(permission.getParentId())) {
                    Optional<PermissionSimple> simpleOptional = permissions.stream().filter(p -> p.getId() == permission.getParentId()).findFirst();
                    if (simpleOptional.isEmpty()) {

                    }
                    PermissionSimple parentPermission = simpleOptional.get();
                    PermissionStructure ps = new PermissionStructure(parentPermission.getId(), parentPermission.getName(), parentPermission.getDesc(), new ArrayList<>());
                    maps.put(ps.getId(), ps);
                }

                // 将子权限添加到相应的父节点中
                PermissionStructure parent = maps.get(permission.getParentId());
                List<PermissionStructure> childrens = parent.getChildrens();
                childrens.add(new PermissionStructure(permission.getId(), permission.getName(), permission.getDesc(), new ArrayList<>()));
            }
        }

        List<PermissionStructure> list = new ArrayList<>(maps.values());

        return list;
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
}
