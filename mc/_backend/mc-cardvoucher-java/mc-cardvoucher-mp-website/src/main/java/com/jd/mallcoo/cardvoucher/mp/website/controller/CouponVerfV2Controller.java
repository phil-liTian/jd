package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListResponse;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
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
 * 券核销明细V2管理接口
 * <p>
 * 复用 {@link CardVoucherInfoV2Service}，查询前强制 useState=已使用。
 */
@RestController
@RequestMapping("/couponverf/v2")
@Tag(name = "券核销明细V2", description = "券核销明细V2管理接口")
public class CouponVerfV2Controller {

    private final CardVoucherInfoV2Service infoV2Service;
    private final WebConfig webConfig;

    public CouponVerfV2Controller(CardVoucherInfoV2Service infoV2Service,
                                  WebConfig webConfig) {
        this.infoV2Service = infoV2Service;
        this.webConfig = webConfig;
    }

    @PostMapping("/list")
    @Operation(summary = "分页查询券核销明细V2列表")
    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION_RECORD_LIST)
    public BizResult<CardVoucherInfoV2ListResponse> list(@RequestBody CardVoucherInfoV2ListRequest request) {
        request.setUseState(UseCouponState.Used.getCode());
        CardVoucherInfoV2ListResponse response = infoV2Service.getList(request);
        return BizResultUtil.success(response);
    }

    @PostMapping("/export")
    @Operation(summary = "导出券核销明细V2")
    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION_RECORD_EXPORT)
    public BizResult<?> export(@RequestBody CardVoucherInfoV2ListRequest request) {
        request.setUseState(UseCouponState.Used.getCode());
        return infoV2Service.export(request, webConfig.getSearchMinuteInt());
    }
}
