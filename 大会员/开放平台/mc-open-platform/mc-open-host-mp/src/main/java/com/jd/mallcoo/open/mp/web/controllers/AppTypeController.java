package com.jd.mallcoo.open.mp.web.controllers;


import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeSimDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.AppTypeService;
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
@Api(tags = "开发者应用类型管理")
@RestController
@RequestMapping("/appType")
public class AppTypeController {

    @Autowired
    private AppTypeService appTypeService;

    @ApiOperation("查询开发者应用类型列表")
    @PostMapping("/getPageList")
    @CheckPermission(value = PermissionList.QUERY_APP_TYPE)
    public BizResult<Pager<AppTypeListDTO>> getPageList(@RequestBody @Validated GetAppTypeListPageRequest request) {

        return appTypeService.getPageList(request);
    }

    @ApiOperation("新增")
    @PostMapping("/add")
    @CheckPermission(value = PermissionList.ADD_APP_TYPE)
    public BizResult add(@RequestBody @Validated AddAppTypeRequest request) {

        return appTypeService.add(request);
    }

    @ApiOperation("编辑")
    @PostMapping("/update")
    @CheckPermission(value = PermissionList.EDIT_APP_TYPE)
    public BizResult update(@RequestBody @Validated UpdateAppTypeRequest request) {

        return appTypeService.update(request);
    }

    @ApiOperation("查询详情")
    @PostMapping("/getDetail")
    @CheckPermission(value = PermissionList.QUERY_APP_TYPE)
    public BizResult<AppTypeDTO> getDetail(@RequestBody @Validated GetAppTypeRequest request) {

        return appTypeService.getDetail(request);
    }

    @ApiOperation("更新状态")
    @PostMapping("/updateState")
    @CheckPermission(value = {PermissionList.ENABLE_APP_TYPE, PermissionList.DISABLE_APP_TYPE})
    public BizResult updateState(@RequestBody @Validated UpdateAppTypeStateRequest request) {

        return appTypeService.updateState(request);
    }

    @ApiOperation("根据开发者id查询应用类型")
    @PostMapping("/getAppTypeListByDevId")
    public BizResult<List<AppTypeSimDTO>> getAppTypeListByDevId(@RequestBody @Validated GetAppTypeByDevIdRequest request) {

        return appTypeService.getAppTypeListByDevId(request.getDevId());
    }

}
