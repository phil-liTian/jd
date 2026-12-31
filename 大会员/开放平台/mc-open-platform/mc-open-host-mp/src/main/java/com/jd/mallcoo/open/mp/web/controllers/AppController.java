package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.AppDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppNotifyDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.AppService;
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
@Api(tags = "应用管理")
@RestController
@RequestMapping("/app")
public class AppController {

    @Autowired
    private AppService appService;

    @ApiOperation("查询分页列表")
    @PostMapping("/getPageList")
    @CheckPermission(value = PermissionList.QUERY_APP)
    public BizResult<Pager<AppListDTO>> getPageList(@RequestBody @Validated GetAppListPageRequest request) {

        return appService.getPageList(request);
    }

    @ApiOperation("查询详情")
    @PostMapping("/getDetail")
    @CheckPermission(value = PermissionList.QUERY_APP)
    public BizResult<AppDTO> getDetail(@RequestBody @Validated GetAppRequest request) {

        return appService.getDetail(request);
    }

    @ApiOperation("新增")
    @PostMapping("/add")
    @CheckPermission(value = PermissionList.ADD_APP)
    public BizResult add(@RequestBody @Validated AddAppRequest request) {

        return appService.add(request);
    }

    @ApiOperation("编辑")
    @PostMapping("/update")
    @CheckPermission(value = PermissionList.EDIT_APP)
    public BizResult update(@RequestBody @Validated UpdateAppRequest request) {

        return appService.update(request);
    }

    @ApiOperation("更新状态")
    @PostMapping("/updateState")
    @CheckPermission(value = {PermissionList.DISABLE_APP, PermissionList.ENABLE_APP})
    public BizResult updateState(@RequestBody @Validated UpdateAppStateRequest request) {

        return appService.updateState(request);
    }

    @ApiOperation("重置密钥")
    @PostMapping("/updateAppKeys")
    @CheckPermission(value = PermissionList.RESET_APP_KEY)
    public BizResult updateAppKeys(@RequestBody @Validated UpdateAppKeyRequest request) {

        return appService.updateAppKeys(request.getAppId());
    }

    @ApiOperation("新增通知订阅")
    @PostMapping("/notify/add")
    @CheckPermission(value = PermissionList.ADD_APP_NOTIFY)
    public BizResult addNotifySubscribe(@RequestBody @Validated AddAppNotifyRequest request) {

        return appService.addNotifySubscribe(request);
    }

    @ApiOperation("更新通知订阅状态")
    @PostMapping("/notify/updateState")
    @CheckPermission(value = {PermissionList.ENABLE_APP_NOTIFY, PermissionList.DISABLE_APP_NOTIFY})
    public BizResult updateNotifyState(@RequestBody @Validated UpdateStatusRequest request) {

        return appService.updateNotifySubscribeStatus(request);
    }

    @ApiOperation("编辑通知订阅")
    @PostMapping("/notify/update")
    @CheckPermission(value = PermissionList.EDIT_APP_NOTIFY)
    public BizResult updateNotifySubscribe(@RequestBody @Validated UpdateAppNotifyRequest request) {

        return appService.updateNotifySubscribe(request);
    }

    @ApiOperation("删除通知订阅")
    @PostMapping("/notify/delete")
    @CheckPermission(value = PermissionList.DELETE_APP_NOTIFY)
    public BizResult deleteNotifySubscribe(@RequestBody @Validated DeleteRequest request) {

        return appService.deleteNotifySubscribe(request);
    }

    @ApiOperation("校验url是否连通")
    @PostMapping("/notify/checkUrl")
    public BizResult checkUrl(@RequestBody @Validated CheckUrlRequest request) {

        return appService.checkUrl(request);
    }

    @ApiOperation("查询订阅通知列表")
    @GetMapping("/notify/getNotifyList")
    public BizResult<List<AppNotifyDTO>> getNotifyList(@RequestParam String appId) {

        return appService.getNotifyList(appId);
    }

}
