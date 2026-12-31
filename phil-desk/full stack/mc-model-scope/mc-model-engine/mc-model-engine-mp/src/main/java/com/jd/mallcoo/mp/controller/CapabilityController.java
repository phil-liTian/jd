package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.CapabilityDisableRequest;
import com.jd.mallcoo.mp.contract.CapabilityPageListRequest;
import com.jd.mallcoo.mp.contract.CapabilitySaveRequest;
import com.jd.mallcoo.mp.contract.DeleteByIdRequest;
import com.jd.mallcoo.mp.contract.vo.CapabilityVo;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.service.CapabilityService;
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
 * 能力域管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/capability")
@Tag(name = "能力域管理")
public class CapabilityController {

    @Autowired
    private CapabilityService capabilityService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询能力域列表")
    @CheckPermission(PermissionConstant.MODEL_CAPABILITY_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<CapabilityVo>> pageList(@RequestBody CapabilityPageListRequest request) {
        return BizResultUtil.success(capabilityService.getPageList(request));
    }

    @PostMapping("save")
    @Operation(summary = "保存能力域")
    @CheckPermission(PermissionConstant.MODEL_CAPABILITY_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> save(@RequestBody @Validated CapabilitySaveRequest request) {
        capabilityService.save(request);
        return BizResultUtil.success();
    }

    @PostMapping("disable")
    @Operation(summary = "停用能力域")
    @CheckPermission(PermissionConstant.MODEL_CAPABILITY_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> disable(@RequestBody @Validated CapabilityDisableRequest request) {
        capabilityService.disable(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("delete")
    @Operation(summary = "删除能力域")
    @CheckPermission(PermissionConstant.MODEL_CAPABILITY_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> delete(@RequestBody @Validated DeleteByIdRequest request) {
        capabilityService.delete(request.getId());
        return BizResultUtil.success();
    }
}
