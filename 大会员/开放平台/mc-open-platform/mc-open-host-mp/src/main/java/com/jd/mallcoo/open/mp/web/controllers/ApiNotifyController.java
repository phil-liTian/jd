package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiDocDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiNotifyDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiNotifyListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.ApiNotifyService;
import com.jd.mallcoo.open.mp.web.PermissionList;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
@Api(tags = "通知业务管理")
@RestController
@RequestMapping("/apiNotify")
public class ApiNotifyController {

    @Autowired
    private ApiNotifyService apiNotifyService;

    @ApiOperation("查询分页列表")
    @PostMapping("/getPageList")
    @CheckPermission(value = PermissionList.QUERY_API_NOTIFY)
    public BizResult<Pager<ApiNotifyListDTO>> getPageList(@RequestBody @Validated GetApiNotifyListPageRequest request) {

        return apiNotifyService.getPageList(request);
    }

    @ApiOperation("查询下拉列表")
    @GetMapping("/getList")
    public BizResult<List<ApiNotifyListDTO>> getList(@RequestParam Integer status) {

        return apiNotifyService.getList(status);
    }

    @ApiOperation("查询热更新记录")
    @PostMapping("/getHistoryList")
    public BizResult<List<ApiNotifyListDTO>> getHistoryList(@RequestBody @Validated GetApiNotifyHistoryListRequest request) {

        return apiNotifyService.getHistoryList(request);
    }

    @ApiOperation("查询详情")
    @PostMapping("/getDetail")
    @CheckPermission(value = PermissionList.QUERY_API_NOTIFY)
    public BizResult<ApiNotifyDTO> getDetail(@RequestBody @Validated GetApiNotifyRequest request) {

        return apiNotifyService.getDetail(request.getId());
    }

    @ApiOperation("新增")
    @PostMapping("/add")
    @CheckPermission(value = {PermissionList.ADD_API_NOTIFY, PermissionList.LIMIT_EDIT_API_NOTIFY})
    public BizResult<ApiNotifyDTO> add(@RequestBody @Validated AddApiNotifyRequest request) {

        return apiNotifyService.add(request);
    }

    @ApiOperation("编辑")
    @PostMapping("/update")
    @CheckPermission(value = {PermissionList.EDIT_API_NOTIFY, PermissionList.LIMIT_EDIT_API_NOTIFY})
    public BizResult<Boolean> update(@RequestBody @Validated UpdateApiNotifyRequest request) {

        return apiNotifyService.update(request);
    }

    @ApiOperation("更新状态")
    @PostMapping("/updateStatus")
    @CheckPermission(value = {PermissionList.ENABLE_API_NOTIFY, PermissionList.DISABLE_API_NOTIFY, PermissionList.GO_ONLINE_API_NOTIFY})
    public BizResult<Boolean> updateStatus(@RequestBody @Validated UpdateApiNotifyStatusRequest request) {

        return apiNotifyService.updateStatus(request);
    }

    @ApiOperation("删除")
    @PostMapping("/delete")
    @CheckPermission(value = PermissionList.DELETE_API_NOTIFY)
    public BizResult<Boolean> delete(@RequestBody @Validated GetApiNotifyRequest request) {

        return apiNotifyService.delete(request);
    }

    @ApiOperation("生成markdown文档")
    @PostMapping("/generateMarkdownDoc")
    @CheckPermission(value = PermissionList.GENERATE_DOCUMENT_NOTIFY)
    public BizResult<ApiDocDTO> generateMarkdownDoc(@RequestBody @Validated SimApiConfigRequest request) {

        return apiNotifyService.generateMarkdownDoc(request.getId(), null);
    }

}
