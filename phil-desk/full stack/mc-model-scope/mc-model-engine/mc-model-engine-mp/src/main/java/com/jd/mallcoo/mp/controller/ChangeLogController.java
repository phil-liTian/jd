package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.ChangeLogPageListRequest;
import com.jd.mallcoo.mp.contract.vo.ChangeLogVo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.service.ChangeLogService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.utils.PermissionConstant;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 变更日志
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/change-log")
@Tag(name = "变更日志")
public class ChangeLogController {

    @Autowired
    private ChangeLogService changeLogService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询变更日志")
    @CheckPermission(PermissionConstant.MODEL_METADATA_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<ChangeLogVo>> pageList(@RequestBody ChangeLogPageListRequest request) {
        return BizResultUtil.success(changeLogService.getPageList(request));
    }
}
