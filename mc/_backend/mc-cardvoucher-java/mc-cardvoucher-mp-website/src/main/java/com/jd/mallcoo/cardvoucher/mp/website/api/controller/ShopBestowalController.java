package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.mp.service.shop.ShopBestowalService;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalRuleModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalRulePageRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalStoreUpdateRequest;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 商家券模板赠与商场 API 控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/ShopBestowal/")
@Tag(name = "商家券模板赠与商场管理")
@Deprecated
public class ShopBestowalController extends BaseController {

//    @Autowired
//    private ShopBestowalService shopBestowalService;
//
//    /**
//     * 商家券模板赠与商场列表（支持分页）
//     *
//     * @param request 分页请求
//     * @return 赠与规则列表
//     */
//    @PostMapping("BestowalRulePage")
//    @Operation(summary = "商家券模板赠与商场列表")
//    @CheckPermission(PermissionList.CV_SHOP_COUPON_EDIT)
//    public Result<List<BestowalRuleModel>> bestowalRulePage(@RequestBody BestowalRulePageRequest request) {
//        return shopBestowalService.bestowalRulePage(request);
//    }
//
//    /**
//     * 确认赠与（支持批量赠与）
//     *
//     * @param request 赠与请求
//     * @return 赠与结果列表
//     */
//    @PostMapping("Bestowal")
//    @Operation(summary = "确认赠与")
//    @CheckPermission(PermissionList.CV_SHOP_COUPON_EDIT)
//    public Result<List<BestowalModel>> bestowal(@RequestBody BestowalRequest request) {
//        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
//        return shopBestowalService.bestowal(request, currentUser.getId(), currentUser.getName());
//    }
//
//    /**
//     * 修改赠与库存
//     *
//     * @param request 库存更新请求
//     * @return 操作结果
//     */
//    @PostMapping("BestowalStoreUpdate")
//    @Operation(summary = "修改赠与库存")
//    @CheckPermission(PermissionList.CV_SHOP_COUPON_EDIT)
//    public Result bestowalStoreUpdate(@RequestBody BestowalStoreUpdateRequest request) {
//        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
//        return shopBestowalService.bestowalStoreUpdate(request, currentUser.getId(), currentUser.getName());
//    }
}
