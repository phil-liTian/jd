package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpverification.CouponVerfPageListViewModel;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CouponVerfService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;
import retrofit2.http.Body;

import java.util.List;

/**
 * 券核销控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/CouponVerf/")
@Tag(name = "券核销")
@Deprecated
public class CouponVerfController extends BaseController {

//    @Autowired
//    private CouponVerfService mpvService;
//
//    /**
//     * 后台发券模板分页查询接口
//     *
//     * @return 分页查询结果
//     */
//    @PostMapping("GetCouponVerfPageList")
//    @Operation(summary = "券核销分页查询")
//    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION)
//    public MPResponse<List<CouponVerfPageListViewModel>> getCouponVerfPageList(@RequestBody VoucherDetailsListView param) throws Exception {
//        return mpvService.getByCouponVerfPageList(param);
//    }
}
