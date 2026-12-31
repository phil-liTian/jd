package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.cardvoucher.mp.service.info.CouponDonationService;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListView;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券转赠控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/CouponDonation/V2/")
@Tag(name = "券转赠管理")
public class CouponDonationV2Controller extends BaseController {

    @Autowired
    private CouponDonationService couponDonationService;

    @PostMapping("getList")
    @Operation(summary = "券转赠记录列表")
    @CheckPermission(PermissionList.CV_DONATION_LIST)
    public BizResult<DonationPageListResponse> getList(@RequestBody DonationPageListView param) {
        return couponDonationService.getPage(param);
    }

    @PostMapping("RequestExport")
    @Operation(summary = "券转赠列表导出")
    @CheckPermission(PermissionList.CV_DONATION_LIST_EXPORT)
    public BizResult<?> requestExport(@RequestBody DonationPageListView param) {
        return couponDonationService.requestExport(param);
    }
}
