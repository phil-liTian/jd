package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.param.GetCouponRuleStateParam;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon.*;
import com.jd.mallcoo.cardvoucher.mp.service.sendcoupon.MPPutInCouponV2Service;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 后台发券接口控制器（V2）
 * <p>
 * 返回 {@link BizResult}；请求实体不继承 BaseParam；业务逻辑不使用 mallID。
 */
@RestController
@RequestMapping("/MPPutInCoupon/v2")
@Tag(name = "后台发券接口控制器（V2）")
public class MPPutInCouponV2Controller extends BaseController {

    @Autowired
    private MPPutInCouponV2Service mppicV2Service;

    @Operation(summary = "后台发券模板分页查询")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_LIST)
    @PostMapping("/GetMPPutInCouponRulePageList")
    public BizResult<MPPutInCouponRulePageListResponse> getMPPutInCouponRulePageList(
            @RequestBody GetMPPutInCouponRulePageListParam param) {
        return mppicV2Service.getMPPutInCouponRulePageList(param);
    }

    @Operation(summary = "获取后台发券任务将要发放的券数量")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/GetCouponCountByMPPICR")
    public BizResult<Integer> getCouponCountByMPPICR(@RequestBody GetCouponCountByMPPICRParam request) {
        return mppicV2Service.getCouponCountByMPPICR(request);
    }

    @Operation(summary = "把任务加入开始投放的队列")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/JoinQueue")
    public BizResult<?> joinQueue(@RequestBody JoinQueueParam param) {
        return mppicV2Service.joinQueue(param);
    }

    @Operation(summary = "后台发券详情分页查询")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_INFO_VIEW)
    @PostMapping("/GetByMPPutInCouponInfoPageList")
    public BizResult<MPPutInCouponInfoPageListResponse> getByMPPutInCouponInfoPageList(
            @RequestBody GetByMPPutInCouponInfoPageListParam param) {
        return mppicV2Service.getByMPPutInCouponInfoPageList(param);
    }

    @Operation(summary = "删除单个投放用户信息")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/DeleteMPPutInCouponInfoByID")
    public BizResult<?> deleteMPPutInCouponInfoByID(@RequestBody DeleteMPPutInCouponInfoByIDParam param) {
        return mppicV2Service.deleteMPPutInCouponInfoByID(param);
    }

    @Operation(summary = "删除任务下全部投放用户信息")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/DeleteMPPutInCouponInfoAll")
    public BizResult<?> deleteMPPutInCouponInfoAll(@RequestBody DeleteMPPutInCouponInfoAllParam param) {
        return mppicV2Service.deleteMPPutInCouponInfoAll(param);
    }

    @Operation(summary = "保存后台发券模板信息")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/SaveMPPutInCoupon")
    public BizResult<?> saveMPPutInCoupon(@RequestBody SaveMPPutInCouponParam param) {
        return mppicV2Service.saveMPPutInCoupon(param);
    }

    @Operation(summary = "删除后台发券模板")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/QuitMPPutInCoupon")
    public BizResult<?> quitMPPutInCoupon(@RequestBody DeleteCouponRulePutInParam param) {
        return mppicV2Service.quitMPPutInCoupon(param);
    }

    @Operation(summary = "删除单个券模板投放数据")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/DeleteCouponRulePutIn")
    public BizResult<?> deleteCouponRulePutIn(@RequestBody DeleteCouponRulePutInParam param) {
        return mppicV2Service.deleteCouponRulePutIn(param);
    }

    @Operation(summary = "查询单条后台发券模板")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_VIEW)
    @PostMapping("/GetMPPutInCouponRule")
    public BizResult<GetMPPutInCouponRuleModel> getMPPutInCouponRule(
            @RequestBody GetMPPutInCouponRuleParam param) {
        return mppicV2Service.getMPPutInCouponRule(param);
    }

    @Operation(summary = "导出发券明细")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_INFO_EXPORT)
    @PostMapping("/Export")
    public BizResult<?> export(@RequestBody ExportMPPutInCouponParam param) {
        return mppicV2Service.export(param);
    }

    @Operation(summary = "获取卡券模板状态")
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/GetCouponRuleState")
    public BizResult<Integer> getCouponRuleState(@RequestBody GetCouponRuleStateParam param) {
        return mppicV2Service.getCouponRuleState(param);
    }
}
