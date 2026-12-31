/*
 * @Author: phil
 * @Date: 2026-09-14 17:50:29
 */
package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mp.user.contract.pmsn.dto.MenuPermissionTreeDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RolePermissionInfoDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RolePermissionSaveRequest;
import com.jd.mallcoo.mp.user.pmsn.core.service.FunctionPermissionService;
import com.jd.mallcoo.pms.contract.utils.BizResultBuilder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import io.swagger.annotations.ApiParam;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("/functionPermission")
@Validated
@Api(tags = "功能权限管理", description = "角色与菜单权限关联管理API接口")
public class FunctionPermissionController {

    @Autowired
    private FunctionPermissionService functionPermissionService;

    @PostMapping("/savePermission")
    @ApiOperation(value = "保存角色权限关联", notes = "直接保存角色与权限点的关联关系")
    public BizResult saveRolePermission(@RequestBody @Validated RolePermissionSaveRequest request) {
        functionPermissionService.saveRolePermission(request.getRoleId(), request.getRelatedPermissionIdList(),
                request.getMenuIds(), request.getAppIds());
        return BizResultBuilder.Success();
    }

    @GetMapping("/getPermissionsByRoleId")
    @ApiOperation(value = "根据角色ID获取权限信息", notes = "根据角色ID获取该角色关联的权限点、菜单和应用列表")
    public BizResult<RolePermissionInfoDTO> getPermissionsByRoleId(
            @ApiParam(value = "角色ID", required = true) @RequestParam Long roleId) {
        RolePermissionInfoDTO permissionInfo = functionPermissionService.getRolePermissionInfo(roleId);
        return BizResultBuilder.Success(permissionInfo);
    }

    @GetMapping("/getMenuPermissionTree")
    @ApiOperation(value = "获取菜单权限树", notes = "内部用户返回全部菜单关联权限点，其他用户按自身权限过滤应用-菜单-权限点树形结构数据（含权限路径）")
    public BizResult<List<MenuPermissionTreeDTO>> getMenuPermissionTree() {
        List<MenuPermissionTreeDTO> menuTree = functionPermissionService.getMenuPermissionTree();
        return BizResultBuilder.Success(menuTree);
    }
}
