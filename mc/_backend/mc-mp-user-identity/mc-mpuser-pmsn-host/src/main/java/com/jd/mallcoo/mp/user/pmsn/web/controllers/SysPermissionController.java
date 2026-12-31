package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.*;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.*;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionStructure;
import com.jd.mallcoo.mp.user.pmsn.core.domain.SiteSimple;
import com.jd.mallcoo.mp.user.pmsn.core.service.PermissionService;
import com.jd.mallcoo.mp.user.pmsn.core.service.RoleService;
import com.jd.mallcoo.mp.user.pmsn.core.service.SiteService;
import com.jd.mallcoo.mp.user.pmsn.core.service.SysPermissionService;
import com.jd.mallcoo.mp.user.pojo.SysPermission;
import com.jd.mallcoo.mp.user.pojo.SysPermissionConfig;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 权限控制器
 *
 * @author damon
 * @date 2020-08-19
 */
@RestController
@RequestMapping("/syspermission")
public class SysPermissionController {

    @Autowired
    private PermissionService permissionService;

    @Autowired
    private SysPermissionService sysPermissionService;


    //region SysPermission

    /**
     * 保存系统权限（支持修改）
     */
    @ApiOperation("保存系统权限")
    @PostMapping("/save")
    @CheckPermission(value = PermissionList.SysPermissionManage)
    public long saveSysPermission(@RequestBody SaveSysPermissionRequest request) {

        return sysPermissionService.saveSysPermission(request);
    }

    /**
     * 通过ID查询系统权限（状态正常）
     */
    @ApiOperation("通过ID查询系统权限")
    @PostMapping("/getById")
    @CheckPermission(value = PermissionList.SysPermissionManage)
    public SysPermissionDTO getSysPermissionById(long id) {

        return sysPermissionService.getSysPermissionById(id);
    }

    /**
     * 通过菜单ID查询系统权限列表（状态正常）
     */
    @ApiOperation("通过菜单ID查询系统权限列表")
    @PostMapping("/getByMenuId")
    @CheckPermission(value = PermissionList.SysPermissionManage)
    public List<SysPermissionDTO> getSysPermissionListByMenuId(long menuId) {

        return sysPermissionService.getSysPermissionListByMenuId(menuId);
    }


    /**
     * 通过ID删除系统权限
     */
    @ApiOperation("通过ID删除系统权限")
    @PostMapping("/deleteById")
    @CheckPermission(value = PermissionList.SysPermissionDelete)
    public Boolean deleteSysPermissionById(Long id) {

        return sysPermissionService.deleteSysPermissionById(id);
    }


    /**
     * 通过菜单ID删除系统权限
     */
    @ApiOperation("通过菜单ID删除系统权限")
    @PostMapping("/deleteByMenuId")
    @CheckPermission(value = PermissionList.SysPermissionDelete)
    public Boolean deleteSysPermissionByMenuId(Long menuId) {

        return sysPermissionService.deleteSysPermissionByMenuId(menuId);
    }
    //endregion

    //region SysPermissionConfig

    /**
     * 保存系统权限配置
     */
    @ApiOperation("保存系统权限配置")
    @PostMapping("/config/save")
    @CheckPermission(value = PermissionList.SysPermissionManage)
    public long saveSysPermissionConfig(@RequestBody SaveSysPermissionConfigRequest request) {

        return sysPermissionService.saveSysPermissionConfig(request);
    }

    /**
     * 保存系统权限配置
     */
    @ApiOperation("保存系统权限配置")
    @PostMapping("/config/getById")
    @CheckPermission(value = PermissionList.SysPermissionManage)
    public SysPermissionConfigDTO getSysPermissionConfigById(Long id) {

        return sysPermissionService.getSysPermissionConfigById(id);
    }

    /**
     * 分页查询系统权限配置列表
     */
    @ApiOperation("分页查询系统权限配置列表")
    @PostMapping("/config/getpage")
    @CheckPermission(value = PermissionList.SysPermissionManage)
    public Pager<SysPermissionConfigDTO> getPage(@RequestBody GetSysPermissionConfigRequest request) {

        return sysPermissionService.getPage(request);
    }
    //endregion


}
