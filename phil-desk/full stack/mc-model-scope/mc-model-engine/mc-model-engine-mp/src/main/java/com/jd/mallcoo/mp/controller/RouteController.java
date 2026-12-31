package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.DeleteByIdRequest;
import com.jd.mallcoo.mp.contract.RouteDisableRequest;
import com.jd.mallcoo.mp.contract.RouteOnlineRequest;
import com.jd.mallcoo.mp.contract.RoutePageListRequest;
import com.jd.mallcoo.mp.contract.RouteSaveRequest;
import com.jd.mallcoo.mp.contract.vo.RouteVo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.service.RouteService;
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
 * 路由模板管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/route")
@Tag(name = "路由模板管理")
public class RouteController {

    @Autowired
    private RouteService routeService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询路由模板列表")
    @CheckPermission(PermissionConstant.MODEL_ROUTE_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<RouteVo>> pageList(@RequestBody RoutePageListRequest request) {
        return BizResultUtil.success(routeService.getPageList(request));
    }

    @PostMapping("save")
    @Operation(summary = "保存路由模板")
    @CheckPermission(PermissionConstant.MODEL_ROUTE_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> save(@RequestBody @Validated RouteSaveRequest request) {
        routeService.save(request);
        return BizResultUtil.success();
    }

    @PostMapping("online")
    @Operation(summary = "上线路由模板")
    @CheckPermission(PermissionConstant.MODEL_ROUTE_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> online(@RequestBody @Validated RouteOnlineRequest request) {
        routeService.online(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("disable")
    @Operation(summary = "停用路由模板")
    @CheckPermission(PermissionConstant.MODEL_ROUTE_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> disable(@RequestBody @Validated RouteDisableRequest request) {
        routeService.offline(request.getId());
        return BizResultUtil.success();
    }

    @PostMapping("delete")
    @Operation(summary = "删除路由模板")
    @CheckPermission(PermissionConstant.MODEL_ROUTE_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> delete(@RequestBody @Validated DeleteByIdRequest request) {
        routeService.delete(request.getId());
        return BizResultUtil.success();
    }
}
