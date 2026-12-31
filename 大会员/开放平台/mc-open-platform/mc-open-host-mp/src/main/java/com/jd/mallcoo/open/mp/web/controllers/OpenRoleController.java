package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.OpenRoleDetailDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.OpenRoleListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.OpenRoleService;
import com.jd.mallcoo.open.mp.web.PermissionList;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
@Api(tags = "角色管理")
@RestController
@RequestMapping("/openRole")
public class OpenRoleController {

    @Autowired
    private OpenRoleService openRoleService;

    @ApiOperation("查询角色列表")
    @PostMapping("/getPageList")
    @CheckPermission(value = PermissionList.QUERY_ROLE)
    public BizResult<Pager<OpenRoleListDTO>> getPageList(@RequestBody @Validated GetOpenRoleListPageRequest request) {

        return openRoleService.getPageList(request);
    }

    @ApiOperation("查询启用的角色列表")
    @PostMapping("/getEnableList")
    public BizResult<List<OpenRoleListDTO>> getEnableList() {

        return openRoleService.getEnableList();
    }

    @ApiOperation("查询开发者关联的角色列表")
    @PostMapping("/getDeveloperRoleList")
    public BizResult<List<OpenRoleListDTO>> getDeveloperRoleList(@RequestBody @Validated GetDeveloperRoleListRequest request) {

        return openRoleService.getDeveloperRoleList(request.getDevId());
    }

    @ApiOperation("新增角色")
    @PostMapping("/add")
    @CheckPermission(value = PermissionList.ADD_ROLE)
    public BizResult add(@RequestBody @Validated AddOpenRoleRequest request) {

        return openRoleService.add(request);
    }

    @ApiOperation("编辑角色")
    @PostMapping("/update")
    @CheckPermission(value = PermissionList.EDIT_ROLE)
    public BizResult update(@RequestBody @Validated UpdateOpenRoleRequest request) {

        return openRoleService.update(request);
    }

    @ApiOperation("查询角色详情")
    @PostMapping("/getDetail")
    @CheckPermission(value = PermissionList.QUERY_ROLE)
    public BizResult<OpenRoleDetailDTO> getDetail(@RequestBody @Validated GetOpenRoleRequest request) {

        return openRoleService.getDetail(request.getId());
    }

    @ApiOperation("更新权重")
    @PostMapping("/updateRank")
    @CheckPermission(value = PermissionList.EDIT_ROLE_RANK)
    public BizResult updateRank(@RequestBody @Validated UpdateOpenRoleOtherRequest request) {

        return openRoleService.updateRank(request);
    }

    @ApiOperation("更新状态")
    @PostMapping("/updateState")
    @CheckPermission(value = {PermissionList.ENABLE_ROLE, PermissionList.DISABLE_ROLE})
    public BizResult updateState(@RequestBody @Validated UpdateOpenRoleOtherRequest request) {

        return openRoleService.updateState(request);
    }
}
