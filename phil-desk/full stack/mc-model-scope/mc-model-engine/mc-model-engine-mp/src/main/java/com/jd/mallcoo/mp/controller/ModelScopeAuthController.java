package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.ModelScopeAuthDeleteRequest;
import com.jd.mallcoo.mp.contract.ModelScopeAuthChangeLogPageRequest;
import com.jd.mallcoo.mp.contract.ModelScopeAuthPageListRequest;
import com.jd.mallcoo.mp.contract.ModelScopeAuthSaveRequest;
import com.jd.mallcoo.mp.contract.vo.CurrentModelScopeAuthVo;
import com.jd.mallcoo.mp.contract.vo.ModelScopeAuthVo;
import com.jd.mallcoo.mp.contract.vo.ModelScopeAuthChangeLogVo;
import com.jd.mallcoo.mp.service.ModelScopeAuthChangeLogService;
import com.jd.mallcoo.mp.service.ModelScopeAuthService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/** ModelScope 权限管理。 */
@Validated
@RestController
@RequestMapping("model-scope/auth")
@Tag(name = "ModelScope权限管理")
public class ModelScopeAuthController {
    @Autowired
    private ModelScopeAuthService modelScopeAuthService;
    @Autowired
    private ModelScopeAuthChangeLogService modelScopeAuthChangeLogService;

    @PostMapping("current")
    @Operation(summary = "获取当前用户有效权限")
    public BizResult<CurrentModelScopeAuthVo> current() {
        return BizResultUtil.success(modelScopeAuthService.current());
    }

    @PostMapping("pageList")
    @Operation(summary = "分页查询权限用户")
    public BizResult<Pager<ModelScopeAuthVo>> pageList(
            @RequestBody @Validated ModelScopeAuthPageListRequest request) {
        return BizResultUtil.success(modelScopeAuthService.getPageList(request));
    }

    @PostMapping("save")
    @Operation(summary = "批量创建或覆盖权限")
    public BizResult<Void> save(@RequestBody @Validated ModelScopeAuthSaveRequest request) {
        modelScopeAuthService.save(request);
        return BizResultUtil.success();
    }

    @PostMapping("delete")
    @Operation(summary = "批量撤销权限")
    public BizResult<Void> delete(@RequestBody @Validated ModelScopeAuthDeleteRequest request) {
        modelScopeAuthService.delete(request);
        return BizResultUtil.success();
    }

    @PostMapping("changeLogPageList")
    @Operation(summary = "分页查询权限变更历史")
    public BizResult<Pager<ModelScopeAuthChangeLogVo>> changeLogPageList(
            @RequestBody @Validated ModelScopeAuthChangeLogPageRequest request) {
        return BizResultUtil.success(modelScopeAuthChangeLogService.getPageList(request));
    }
}
