package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.DeleteByIdRequest;
import com.jd.mallcoo.mp.contract.PlanDisableRequest;
import com.jd.mallcoo.mp.contract.PlanOnlineRequest;
import com.jd.mallcoo.mp.contract.PlanPageListRequest;
import com.jd.mallcoo.mp.contract.PlanSaveRequest;
import com.jd.mallcoo.mp.contract.PlanSetDefaultRequest;
import com.jd.mallcoo.mp.contract.vo.PlanVo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.service.PlanService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.utils.PermissionConstant;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 方案管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/plan")
@Tag(name = "方案管理")
public class PlanController {

    @Autowired
    private PlanService planService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询方案列表")
    @CheckPermission(PermissionConstant.MODEL_PLAN_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<PlanVo>> pageList(@RequestBody PlanPageListRequest request) {
        return BizResultUtil.success(planService.getPageList(request));
    }

    @PostMapping("save")
    @Operation(summary = "保存方案")
    @CheckPermission(PermissionConstant.MODEL_PLAN_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> save(@RequestBody @Validated PlanSaveRequest request) {
        planService.save(request);
        return BizResultUtil.success();
    }

    @PostMapping("online")
    @Operation(summary = "上线方案")
    @CheckPermission(PermissionConstant.MODEL_PLAN_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> online(@RequestBody @Validated PlanOnlineRequest request) {
        planService.online(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("disable")
    @Operation(summary = "停用方案")
    @CheckPermission(PermissionConstant.MODEL_PLAN_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> disable(@RequestBody @Validated PlanDisableRequest request) {
        planService.offline(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("setDefault")
    @Operation(summary = "设为默认方案")
    @CheckPermission(PermissionConstant.MODEL_PLAN_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> setDefault(@RequestBody @Validated PlanSetDefaultRequest request) {
        planService.setDefault(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("delete")
    @Operation(summary = "删除方案")
    @CheckPermission(PermissionConstant.MODEL_PLAN_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> delete(@RequestBody @Validated DeleteByIdRequest request) {
        planService.delete(request.getId());
        return BizResultUtil.success();
    }
}
