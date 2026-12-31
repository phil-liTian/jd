package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.GetApiLogListPageRequest;
import com.jd.mallcoo.open.contract.mpapi.GetApiReactionLogListPageRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiLogListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiReactionLogListDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.ApiLogService;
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

/**
 * @author zhangzhiheng19
 */
@Api(tags = "接口日志")
@RestController
@RequestMapping("/apiLog")
public class ApiLogController {

    @Autowired
    private ApiLogService apiLogService;

    @ApiOperation("查询开放平台接口分页列表")
    @PostMapping("/getPageList")
    @CheckPermission(value = PermissionList.QUERY_API_LOG)
    public BizResult<Pager<ApiLogListDTO>> getPageList(@RequestBody @Validated GetApiLogListPageRequest request) {


        return apiLogService.getPageList(request);
    }

    @ApiOperation("查询回调通知分页列表")
    @PostMapping("/getReactionPageList")
    @CheckPermission(value = PermissionList.QUERY_API_LOG)
    public BizResult<Pager<ApiReactionLogListDTO>> getReactionPageList(@RequestBody @Validated GetApiReactionLogListPageRequest request) {

        return apiLogService.getReactionPageList(request);
    }
}
