package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeSimDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BaseAppTypeDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BaseAppTypeListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.BaseAppTypeService;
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
@Api(tags = "基础应用类型管理")
@RestController
@RequestMapping("/baseAppType")
public class BaseAppTypeController {

    @Autowired
    private BaseAppTypeService baseAppTypeService;

    @ApiOperation("查询基础应用类型列表")
    @PostMapping("/getPageList")
    @CheckPermission(value = PermissionList.QUERY_BASE_APP_TYPE)
    public BizResult<Pager<BaseAppTypeListDTO>> getPageList(@RequestBody @Validated GetBaseAppTypeListPageRequest request) {

        return baseAppTypeService.getPageList(request);
    }

    @ApiOperation("新增基础应用类型")
    @PostMapping("/add")
    @CheckPermission(value = PermissionList.Add_BASE_APP_TYPE)
    public BizResult add(@RequestBody @Validated AddBaseAppTypeRequest request) {

        return baseAppTypeService.add(request);
    }

    @ApiOperation("更新基础应用类型")
    @PostMapping("/update")
    @CheckPermission(value = PermissionList.EDIT_BASE_APP_TYPE)
    public BizResult update(@RequestBody @Validated UpdateBaseAppTypeRequest request) {

        return baseAppTypeService.update(request);
    }

    @ApiOperation("查询基础应用类型详情")
    @PostMapping("/getDetail")
    @CheckPermission(value = PermissionList.QUERY_BASE_APP_TYPE)
    public BizResult<BaseAppTypeDTO> getDetail(@RequestBody @Validated GetBaseAppTypeRequest request) {

        return baseAppTypeService.getDetail(request);
    }

    @ApiOperation("更新状态")
    @PostMapping("/updateState")
    @CheckPermission(value = {PermissionList.ENABLE_BASE_APP_TYPE, PermissionList.DISABLE_BASE_APP_TYPE})
    public BizResult updateState(@RequestBody @Validated UpdateBaseAppTypeStateRequest request) {

        return baseAppTypeService.updateState(request);
    }

    @ApiOperation("查询已启用的基础应用类型")
    @PostMapping("/getEnableList")
    public BizResult<List<AppTypeSimDTO>> getEnableList() {

        return baseAppTypeService.getEnableList();
    }
}
