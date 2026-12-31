package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.couponcodeexport.CouponCodeExportCreateRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.couponcodeexport.CouponCodeExportCreateResponse;
import com.jd.mallcoo.cardvoucher.mp.service.couponcodeexport.CouponCodeExportService;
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
 * 券码导出控制器（V2）。
 * <p>
 * 创建券码异步导出任务，后续由 TS 长任务按 RuleNo 批量发券并回置占位任务。
 */
@RestController
@RequestMapping("CouponCodeExport/V2")
@Tag(name = "券码导出")
public class CouponCodeExportController extends BaseController {

    @Autowired
    private CouponCodeExportService couponCodeExportService;

    /**
     * 创建券码导出任务。
     */
    @Operation(summary = "创建券码导出任务")
    @PostMapping("create")
    @CheckPermission(PermissionList.CV_RULE_VCODE_EXPORT)
    public BizResult<CouponCodeExportCreateResponse> create(@RequestBody CouponCodeExportCreateRequest request) {
        return couponCodeExportService.create(request);
    }
}
