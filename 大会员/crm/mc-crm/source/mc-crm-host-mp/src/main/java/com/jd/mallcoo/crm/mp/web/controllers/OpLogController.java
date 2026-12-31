package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.OpLogCustomDiffRequest;
import com.jd.mallcoo.crm.mp.contract.request.OpLogDefaultDiffRequest;
import com.jd.mallcoo.crm.mp.contract.request.OpLogPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpLogDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.service.oplog.OpLogContext;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 操作日志
 *
 * @author yuanchengman
 * @date 2021-04-07
 */
@RestController
@Api(tags = "操作日志")
@CheckMaint("XTCRM3.0")
public class OpLogController {
    @Autowired
    private OpLogContext opLogContext;

    @GetMapping("/oplog/detail")
    @CheckPermission(PermissionList.OP_LOG_LIST)
    @ApiOperation("查询操作日志详情")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "id", value = "操作日志id", required = true)
    })
    public BizResult<OpLogDTO> getDetail(@RequestParam(required = true) String id) {
        return new BizResult<>(opLogContext.getInstance().getDetail(id));
    }

    @PostMapping("/oplog/pagelist")
    @CheckPermission(PermissionList.OP_LOG_LIST)
    @ApiOperation("查询操作日志列表")
    public BizResult<Page<OpLogDTO>> getPageList(@RequestBody @Validated OpLogPageRequest request) {
        return new BizResult<>(opLogContext.getInstance().getPageList(request));
    }

    @PostMapping("/oplog/diff/default")
    @CheckPermission(PermissionList.OP_LOG_LIST)
    @ApiOperation("查询指定的日志详情及前一条日志详情")
    public BizResult<List<OpLogDTO>> getDefaultDiff(@RequestBody @Validated OpLogDefaultDiffRequest request) {
        return new BizResult<>(opLogContext.getInstance().getDefaultDiff(request));
    }

    @PostMapping("/oplog/diff/custom")
    @CheckPermission(PermissionList.OP_LOG_LIST)
    @ApiOperation("查询指定的两条日志详情")
    public BizResult<List<OpLogDTO>> getCustomDiff(@RequestBody @Validated OpLogCustomDiffRequest request) {
        return new BizResult<>(opLogContext.getInstance().getCustomDiff(request));
    }
}