package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation.CheckCouponV2Request;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation.CheckCouponV2Response;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation.ResetCouponV2Request;
import com.jd.mallcoo.cardvoucher.mp.service.cancellation.CancelVerifiV2Service;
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
 * 撤销核销控制器（V2）
 * <p>
 * 对应 V1: {@link CancellationController#checkCoupon} / {@link CancellationController#resetCoupon}
 * V2 变化: 去掉 mallId/shopId，撤销方使用券上 UseNodeID；出参对齐 UE 展示。
 */
@RestController
@RequestMapping("Cancellation/V2")
@Tag(name = "撤销核销管理V2")
public class CancellationV2Controller extends BaseController {

    @Autowired
    private CancelVerifiV2Service cancelVerifiV2Service;

    /**
     * 撤销核销前校验（V2）
     * <p>
     * 调用 coupon-api CancelVerifiCheck；NodeID 取券上 UseNodeID 且须在账号组织范围内。
     * 出参对齐 UE「券撤销核销 → 搜索券码」券信息 + 核销信息展示。
     */
    @PostMapping("checkcoupon")
    @Operation(summary = "撤销核销前校验（V2）")
    @CheckPermission(PermissionList.CV_CANCEL_WRITE_OFF_PAGE)
    public BizResult<CheckCouponV2Response> checkCoupon(@RequestBody CheckCouponV2Request req) {
        return cancelVerifiV2Service.checkCoupon(req);
    }

    /**
     * 撤销核销（V2）
     * <p>
     * 调用 coupon-api CancelVerifi；撤销方使用券上 UseNodeID，不再传商场/商户 ID。
     */
    @PostMapping("resetcoupon")
    @Operation(summary = "撤销核销（V2）")
    @CheckPermission(PermissionList.CV_CANCEL_WRITE_OFF)
    public BizResult<?> resetCoupon(@RequestBody ResetCouponV2Request req) {
        return cancelVerifiV2Service.resetCoupon(req);
    }
}
