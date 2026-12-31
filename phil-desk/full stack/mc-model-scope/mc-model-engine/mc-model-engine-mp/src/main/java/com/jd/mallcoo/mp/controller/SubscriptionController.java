package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.DeleteByIdRequest;
import com.jd.mallcoo.mp.contract.SubscriptionPageListRequest;
import com.jd.mallcoo.mp.contract.SubscriptionSaveRequest;
import com.jd.mallcoo.mp.contract.SubscriptionSwitchRequest;
import com.jd.mallcoo.mp.contract.SubscriptionUnsubscribeRequest;
import com.jd.mallcoo.mp.contract.vo.SubscriptionVo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.service.SubscriptionService;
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
 * 订阅管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/subscription")
@Tag(name = "订阅管理")
public class SubscriptionController {

    @Autowired
    private SubscriptionService subscriptionService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询订阅列表")
    @CheckPermission(PermissionConstant.MODEL_SUBSCRIPTION_MANAGE)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<SubscriptionVo>> pageList(@RequestBody SubscriptionPageListRequest request) {
        return BizResultUtil.success(subscriptionService.getPageList(request));
    }

    @PostMapping("subscribe")
    @Operation(summary = "订阅方案")
    @CheckPermission(PermissionConstant.MODEL_SUBSCRIPTION_MANAGE)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> subscribe(@RequestBody @Validated SubscriptionSaveRequest request) {
        subscriptionService.subscribe(request);
        return BizResultUtil.success();
    }

    @PostMapping("unsubscribe")
    @Operation(summary = "取消订阅")
    @CheckPermission(PermissionConstant.MODEL_SUBSCRIPTION_MANAGE)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> unsubscribe(@RequestBody @Validated SubscriptionUnsubscribeRequest request) {
        subscriptionService.unsubscribe(request.getMallId());
        return BizResultUtil.success();
    }

    @PostMapping("switch")
    @Operation(summary = "切换订阅")
    @CheckPermission(PermissionConstant.MODEL_SUBSCRIPTION_MANAGE)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> switchPlan(@RequestBody @Validated SubscriptionSwitchRequest request) {
        subscriptionService.switchPlan(request);
        return BizResultUtil.success();
    }

    @PostMapping("delete")
    @Operation(summary = "删除订阅")
    @CheckPermission(PermissionConstant.MODEL_SUBSCRIPTION_MANAGE)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> delete(@RequestBody @Validated DeleteByIdRequest request) {
        subscriptionService.delete(request.getId());
        return BizResultUtil.success();
    }
}
