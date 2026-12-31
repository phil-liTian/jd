package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.*;
import com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherInfoService;
import com.jd.mallcoo.cardvoucher.mp.service.info.CouponInfoService;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.VoucherDetailsListMapping;
import com.jd.mallcoo.cardvoucher.mp.website.controllerpublic.CouponInfoPublic;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.enums.MPLevelType;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 商家券明细 API 控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/ShopCoupon/")
@Tag(name = "商家券明细管理")
@Deprecated
public class ShopCouponApiController extends BaseController {

    @Autowired
    private CardVoucherInfoService cviService;

    @Autowired
    private CouponInfoPublic couponInfoPublic;

    @Autowired
    private CouponInfoService couponInfoService;


    /**
     * 分页获取商户券明细列表
     *
     * @param request 分页请求
     * @return 券明细列表
     */
    @PostMapping("GetCouponInfoPage")
    @Operation(summary = "分页获取商户券明细列表")
//    @CheckPermission(PermissionList.CV_SHOP_VOUCHER_DETAILS_LIST)
    public Result<List<CouponInfoPageModel>> getCouponInfoPage(@RequestBody GetCouponInfoPageRequest request) throws Exception {
        if (request.getMallID() <= 0 || request.getShopID() <= 0) {
            return new Result<>() {{
                setCode(Code.ParameterError.getCode());
                setMessage("商场和商户ID必填");
            }};
        }

        VoucherDetailsListView param = VoucherDetailsListMapping.INSTANCE.toViewModel(request);
        param.setMpLevelType(MPLevelType.Shop.getCode());
        param.setBlevelType(BlevelType.Shop.getCode());

        couponInfoPublic.handleSearchWhere(param);

        return couponInfoService.getCouponInfoPage(param);
    }

    /**
     * 根据券ID获取其明细信息
     *
     * @param request 查询请求
     * @return 券明细信息
     */
    @PostMapping("GetCouponDetail")
    @Operation(summary = "根据券ID获取其明细信息")
//    @CheckPermission(PermissionList.CV_SHOP_VOUCHER_DETAILS_LIST)
    public Result<CouponDetailModel> getCouponDetail(@RequestBody GetCouponDetailRequest request) {
        if (request == null || request.getMallID() <= 0 || request.getShopID() <= 0) {
            return new Result<>() {{
                setCode(Code.ParameterError.getCode());
                setMessage("商场和商户ID必填");
            }};
        }

        return couponInfoService.getCouponDetail(request);
    }
}
