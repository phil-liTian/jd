package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.dto.v1.lifecycle.param.GetListByIDOrVCodeParam;
import com.jd.mallcoo.cardvoucher.mp.service.info.CouponLifeService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券生命周期控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/CouponLife/")
@Tag(name = "券生命周期")
@Deprecated
public class CouponLifeController extends BaseController {


//    @Autowired
//    private CouponLifeService couponLifeService;
//
//    /**
//     * 获取券对应的生命周期列表
//     *
//     * @return 生命周期列表
//     */
//    @PostMapping("GetLifeListByCoupon")
//    @Operation(summary = "获取券对应的生命周期列表")
//    @CheckPermission(PermissionList.CV_VOUCHER_DETAILS_LIST)
//    public Object getLifeListByCoupon(@RequestBody GetListByIDOrVCodeParam request) {
//        return couponLifeService.getLifeListByCoupon(request);
//    }
}
