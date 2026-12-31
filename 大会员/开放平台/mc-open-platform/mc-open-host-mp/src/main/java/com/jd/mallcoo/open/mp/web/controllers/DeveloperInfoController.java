package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.DeveloperInfoDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.DeveloperInfoListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.DeveloperInfoService;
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
@Api(tags = "开发者管理")
@RestController
@RequestMapping("/developer")
public class DeveloperInfoController {

    @Autowired
    private DeveloperInfoService developerInfoService;

    @ApiOperation("查询开发者列表")
    @PostMapping("/getPageList")
    @CheckPermission(value = PermissionList.QUERY_DEVELOPER)
    public BizResult<Pager<DeveloperInfoListDTO>> getPageList(@RequestBody @Validated GetDeveloperInfoListPageRequest request) {

        return developerInfoService.getPageList(request);
    }

    @ApiOperation("查询已启用开发者下拉列表")
    @PostMapping("/getEnableList")
    public BizResult<List<DeveloperInfoListDTO>> getEnableList() {

        return developerInfoService.getEnableList();
    }

    @ApiOperation("新增开发者")
    @PostMapping("/add")
    @CheckPermission(value = PermissionList.ADD_DEVELOPER)
    public BizResult add(@RequestBody @Validated AddDeveloperInfoRequest request) {

        return developerInfoService.add(request);
    }

    @ApiOperation("编辑开发者")
    @PostMapping("/update")
    @CheckPermission(value = PermissionList.EDIT_DEVELOPER)
    public BizResult update(@RequestBody @Validated UpdateDeveloperInfoRequest request) {

        return developerInfoService.update(request);
    }

    @ApiOperation("查询开发者详情")
    @PostMapping("/getDetail")
    @CheckPermission(value = PermissionList.QUERY_DEVELOPER)
    public BizResult<DeveloperInfoDTO> getDetail(@RequestBody @Validated GetDeveloperInfoRequest request) {

        return developerInfoService.getDetail(request.getId());
    }

    @ApiOperation("更新状态")
    @PostMapping("/updateState")
    @CheckPermission(value = {PermissionList.ENABLE_DEVELOPER, PermissionList.DISABLE_DEVELOPER})
    public BizResult updateState(@RequestBody @Validated UpdateDeveloperInfoStateRequest request) {

        return developerInfoService.updateState(request);
    }
}
