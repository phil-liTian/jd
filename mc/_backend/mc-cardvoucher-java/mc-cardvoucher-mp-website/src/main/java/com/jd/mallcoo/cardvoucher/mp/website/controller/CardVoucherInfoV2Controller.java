package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CouponLifeCycleRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CouponLifeCycleResponse;
import com.jd.mallcoo.cardvoucher.mp.service.info.CardVoucherInfoV2Service;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.cardvoucher.mp.website.config.WebConfig;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券明细V2管理接口
 */
@RestController
@RequestMapping("/cardvoucherinfo/v2")
@Tag(name = "券明细V2", description = "券明细V2管理接口")
public class CardVoucherInfoV2Controller {

    private final CardVoucherInfoV2Service infoV2Service;
    private final WebConfig webConfig;

    public CardVoucherInfoV2Controller(CardVoucherInfoV2Service infoV2Service,
                                       WebConfig webConfig) {
        this.infoV2Service = infoV2Service;
        this.webConfig = webConfig;
    }

    @PostMapping("/list")
    @Operation(summary = "分页查询券明细V2列表")
    @CheckPermission(PermissionList.CV_VOUCHER_DETAILS_LIST)
    public BizResult<CardVoucherInfoV2ListResponse> list(@RequestBody CardVoucherInfoV2ListRequest request) {
        CardVoucherInfoV2ListResponse response = infoV2Service.getList(request);
        return BizResultUtil.success(response);
    }

    @PostMapping("/lifecycle")
    @Operation(summary = "获取券生命周期")
    @CheckPermission(PermissionList.CV_VOUCHER_DETAILS_LIST)
    public BizResult<CouponLifeCycleResponse> lifecycle(@RequestBody CouponLifeCycleRequest request) {
        CouponLifeCycleResponse response = infoV2Service.getLifeCycle(request);
        if (response == null) {
            return BizResultUtil.fail("券不存在");
        }
        return BizResultUtil.success(response);
    }

    @PostMapping("/export")
    @Operation(summary = "导出券明细V2")
    @CheckPermission(PermissionList.CV_VOUCHER_DETAILS_EXPORT)
    public BizResult<?> export(@RequestBody CardVoucherInfoV2ListRequest request) {
        return infoV2Service.export(request, webConfig.getSearchMinuteInt());
    }
}
