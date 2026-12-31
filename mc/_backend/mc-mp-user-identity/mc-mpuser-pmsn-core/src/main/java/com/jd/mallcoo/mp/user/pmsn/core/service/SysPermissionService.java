package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.pmsn.GetSysPermissionConfigRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.SaveSysPermissionConfigRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.SaveSysPermissionRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SysPermissionConfigDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SysPermissionDTO;
import com.jd.mallcoo.mp.user.pmsn.core.dao.PermissionDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysPermissionConfigDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SysPermissionDao;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.pojo.SysPermission;
import com.jd.mallcoo.mp.user.pojo.SysPermissionConfig;
import org.apache.commons.collections4.ListUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.web.bind.annotation.RequestBody;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 系统权限服务
 *
 * @author xingyuyang
 * @date 2022-04-20
 */
@Service
public class SysPermissionService {

    @Autowired
    private PermissionDao permissionDao;
    @Autowired
    private SysPermissionDao sysPermissionDao;

    @Autowired
    private SysPermissionConfigDao sysPermissionConfigDao;

    //region SysPermission

    /**
     * 保存系统权限（支持修改）
     */
    public long saveSysPermission(@RequestBody SaveSysPermissionRequest request) {
        var entity = ModelConverter.toVo(request, SysPermission.class);
        var currentUser = AuthContextUtil.getCurrentUser();
        entity.setCreator(currentUser.getName());
        entity.setCreatorId(currentUser.getId());
        entity.setCreateTime(LocalDateTime.now());
        entity.setUpdator(currentUser.getName());
        entity.setUpdatorId(currentUser.getId());
        entity.setStatus(1);
        return sysPermissionDao.saveSysPermission(entity);
    }

    /**
     * 通过ID查询系统权限（状态正常）
     */
    public SysPermissionDTO getSysPermissionById(long id) {
        var entity = sysPermissionDao.getSysPermissionById(id);
        var dto = ModelConverter.toVo(entity, SysPermissionDTO.class);
        var pIds = entity.getPermissionIdList();
        var sids = entity.getSiteIdList();
        if (pIds != null && pIds.size() > 0) {
            var permissions = permissionDao.getPermissions(pIds, sids);
            if (permissions != null && permissions.size() > 0) {
                var desc = permissions.stream().map(Permission::getDesc).collect(Collectors.toList());
                var str = String.join(",", desc);
                dto.setPermissionNames(str);
                dto.setPermissions(ModelConverter.toVos(permissions, PermissionDTO.class));
            }
        }
        return dto;
    }

    /**
     * 通过菜单ID查询系统权限列表（状态正常）
     */
    public List<SysPermissionDTO> getSysPermissionListByMenuId(long menuId) {
        var list = sysPermissionDao.getSysPermissionListByMenuId(menuId);
        var dtoList = ModelConverter.toVos(list, SysPermissionDTO.class);
        return dtoList;
    }


    /**
     * 通过ID删除系统权限
     */
    public Boolean deleteSysPermissionById(long id) {

        var currentUser = AuthContextUtil.getCurrentUser();
        return sysPermissionDao.deleteSysPermissionById(id, currentUser.getName(), currentUser.getId());
    }


    /**
     * 通过菜单ID删除系统权限
     */
    public Boolean deleteSysPermissionByMenuId(long menuId) {

        var currentUser = AuthContextUtil.getCurrentUser();
        return sysPermissionDao.deleteSysPermissionByMenuId(menuId, currentUser.getName(), currentUser.getId());
    }
    //endregion

    //region SysPermissionConfig

    /**
     * 保存系统权限配置
     */
    public long saveSysPermissionConfig(SaveSysPermissionConfigRequest request) {
        var entity = ModelConverter.toVo(request, SysPermissionConfig.class);
        var currentUser = AuthContextUtil.getCurrentUser();
        entity.setCreator(currentUser.getName());
        entity.setCreatorId(currentUser.getId());
        entity.setCreateTime(LocalDateTime.now());
        entity.setUpdator(currentUser.getName());
        entity.setUpdatorId(currentUser.getId());
        entity.setUpdateTime(LocalDateTime.now());
        entity.setStatus(1);
        return sysPermissionConfigDao.saveSysPermissionConfig(entity);
    }

    public SysPermissionConfigDTO getSysPermissionConfigById(Long id) {
        var entity = sysPermissionConfigDao.getSysPermissionConfigById(id);
        var dto = ModelConverter.toVo(entity, SysPermissionConfigDTO.class);
        return dto;
    }

    /**
     * 分页查询系统权限配置列表
     */
    public Pager<SysPermissionConfigDTO> getPage(GetSysPermissionConfigRequest request) {
        return sysPermissionConfigDao.getPage(request);
    }

    //endregion


}
