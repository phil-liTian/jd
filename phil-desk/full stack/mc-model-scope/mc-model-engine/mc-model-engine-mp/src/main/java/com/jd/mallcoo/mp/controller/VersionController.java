package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.VersionDeleteRequest;
import com.jd.mallcoo.mp.contract.VersionDisableRequest;
import com.jd.mallcoo.mp.contract.VersionOnlineRequest;
import com.jd.mallcoo.mp.contract.VersionPageListRequest;
import com.jd.mallcoo.mp.contract.VersionSaveRequest;
import com.jd.mallcoo.mp.contract.VersionTestRequest;
import com.jd.mallcoo.mp.contract.vo.VersionTestVo;
import com.jd.mallcoo.mp.contract.vo.VersionVo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.service.VersionService;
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
 * 模型版本管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/version")
@Tag(name = "模型版本管理")
public class VersionController {

    @Autowired
    private VersionService versionService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询版本列表")
    @CheckPermission(PermissionConstant.MODEL_VERSION_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<VersionVo>> pageList(@RequestBody VersionPageListRequest request) {
        return BizResultUtil.success(versionService.getPageList(request));
    }

    @PostMapping("save")
    @Operation(summary = "保存版本")
    @CheckPermission(PermissionConstant.MODEL_VERSION_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> save(@RequestBody @Validated VersionSaveRequest request) {
        versionService.save(request);
        return BizResultUtil.success();
    }

    @PostMapping("online")
    @Operation(summary = "上线版本")
    @CheckPermission(PermissionConstant.MODEL_VERSION_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> online(@RequestBody @Validated VersionOnlineRequest request) {
        versionService.online(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("disable")
    @Operation(summary = "停用版本")
    @CheckPermission(PermissionConstant.MODEL_VERSION_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> disable(@RequestBody @Validated VersionDisableRequest request) {
        versionService.offline(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("delete")
    @Operation(summary = "删除版本")
    @CheckPermission(PermissionConstant.MODEL_VERSION_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> delete(@RequestBody @Validated VersionDeleteRequest request) {
        versionService.delete(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("test")
    @Operation(summary = "测试模型版本")
    @CheckPermission(PermissionConstant.MODEL_VERSION_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<VersionTestVo> test(@RequestBody @Validated VersionTestRequest request) {
        return BizResultUtil.success(versionService.test(request));
    }
}
