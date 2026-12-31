package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.pmsn.GetSysMenuPermissionRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.SaveSysAppRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.SaveSysMenuRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.UpdateSysMenuLegacyGroupIdRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenu2Request;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SysAppDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SysMenuDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SysMenuPermissionDTO;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.mp.user.pmsn.core.service.Menu2Service;
import com.jd.mallcoo.mp.user.pmsn.core.service.SysMenuLegacyGroupService;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import java.util.List;

/**
 * 平台信息控制器
 *
 * @author xingyuyang
 * @date 2022-03-28
 */
@RestController
@RequestMapping({"/menu2"})
public class Menu2Controller {

    @Autowired
    private Menu2Service menu2Service;

    @Autowired
    private SysMenuLegacyGroupService sysMenuLegacyGroupService;

    @ApiOperation("保存系统层级")
    @PostMapping("/app/save")
    @CheckPermission(value = PermissionList.SysAppManage)
    public Boolean saveSysApp(@RequestBody @Validated SaveSysAppRequest request) {

        return menu2Service.saveSysApp(request);
    }


    @ApiOperation("通过ID查询系统层级")
    @PostMapping("/app/get/{id}")
    @CheckPermission(value = PermissionList.SysAppManage)
    public SysAppDTO getSysAppById(@PathVariable @Min(1) long id) {

        return menu2Service.getSysAppById(id);
    }

    @ApiOperation("通过ID删除系统层级（逻辑删除）")
    @PostMapping("/app/delete/{id}")
    @CheckPermission(value = PermissionList.SysAppDelete)
    public Boolean deleteSysAppById(@PathVariable @Min(1) long id) {

        return menu2Service.deleteSysAppById(id);
    }

    @ApiOperation("查询系统层级列表")
    @PostMapping("/app/getList")
    @CheckPermission(value = PermissionList.SysAppManage)
    public List<SysAppDTO> getSysAppList() {

        return menu2Service.getSysAppList();
    }

    @ApiOperation("保存系统菜单")
    @PostMapping("/save")
    @CheckPermission(value = PermissionList.SysMenuManage)
    public Boolean saveSysMenu(@RequestBody @Validated SaveSysMenuRequest request) {

        return menu2Service.saveSysMenu(request);
    }


    @ApiOperation("配置系统菜单LegacyGroupID")
    @PostMapping("/updateLegacyGroupId")
    @CheckPermission(value = PermissionList.SysMenuManage)
    public Boolean updateLegacyGroupId(@RequestBody @Validated UpdateSysMenuLegacyGroupIdRequest request) {
        return sysMenuLegacyGroupService.updateLegacyGroupId(request);
    }

    @ApiOperation("通过ID查询系统菜单")
    @PostMapping("/get/{id}")
    @CheckPermission(value = PermissionList.SysMenuManage)
    public SysMenuDTO getSysMenuById(@PathVariable @Min(1) long id) {

        return menu2Service.getSysMenuById(id);
    }

    @ApiOperation("通过ID删除系统菜单（逻辑删除）")
    @PostMapping("/delete/{id}")
    @CheckPermission(value = PermissionList.SysMenuDelete)
    public Boolean deleteSysMenuById(@PathVariable @Min(1) long id) {

        return menu2Service.deleteSysMenuById(id);
    }

    @ApiOperation("查询系统层级的菜单列表")
    @PostMapping("/getListByAppId")
    @CheckPermission(value = PermissionList.SysMenuManage)
    public List<SysMenuDTO> getSysMenuListByAppId(@RequestBody @Validated GetMenu2Request request) {

        return menu2Service.getSysMenuListByAppId(request.getAppId());
    }


    @ApiOperation("查询系统层级的菜单&权限列表")
    @PostMapping("/getListByAppId2")
    @CheckPermission(value = PermissionList.SysMenuManage)
    public List<SysMenuPermissionDTO> getSysMenuPermissionListByAppId(@RequestBody GetSysMenuPermissionRequest request) {

        return menu2Service.getSysMenuPermissionListByAppId(request);
    }
}
