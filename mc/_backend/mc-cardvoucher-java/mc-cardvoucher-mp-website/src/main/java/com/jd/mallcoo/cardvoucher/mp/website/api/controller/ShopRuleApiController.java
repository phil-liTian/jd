package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model.ShopCardVoucherPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.*;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.AddRuleModel;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.shop.ShopRuleService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 商家券模板Api Controller
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/ShopRule/")
@Tag(name = "商家券模板API")
@Deprecated
public class ShopRuleApiController extends BaseController {

//    @Autowired
//    private CardVoucherRuleService cvrService;
//
//    @Autowired
//    private ShopRuleService shopRuleService;
//
//    /**
//     * 模板分页查询
//     *
//     * @param request 分页请求参数
//     * @return 分页结果
//     */
//    @PostMapping("CardVoucherPage")
//    @Operation(summary = "模板分页查询")
//    @CheckPermission(PermissionList.CV_SHOP_COUPON_LIST)
//    public MPResponse<List<ShopCardVoucherPageModel>> cardVoucherPage(@RequestBody GetRulePageRequest request) {
//        return shopRuleService.cardVoucherPage(request);
//    }
//
//    /**
//     * 操作券模板库存
//     *
//     * @param request 库存操作请求
//     * @return 操作结果
//     */
//    @PostMapping("OperatingRuleStore")
//    @Operation(summary = "操作券模板库存")
//    @CheckPermission(PermissionList.CV_SHOP_COUPON_EDIT)
//    public Result operatingRuleStore(@RequestBody OperatingRuleStoreRequest request) {
//        // 从上下文中获取当前用户信息
//        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser!= null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//        return shopRuleService.operatingRuleStore(request, userId, userName);
//    }
//
//    /**
//     * 获取券模板详情
//     *
//     * @param request 详情请求参数
//     * @return 券模板详情
//     */
//    @PostMapping("GetRuleDetail")
//    @Operation(summary = "获取券模板详情")
//    @CheckPermission(PermissionList.CV_SHOP_COUPON_LIST)
//    public Result<GetRuleDetailModel> getRuleDetail(@RequestBody GetRuleDetailRequest request) {
//        return shopRuleService.getRuleDetail(request);
//    }
//
//    /**
//     * 券模板新增
//     *
//     * @param request 新增请求参数
//     * @return 新增结果
//     */
//    @PostMapping("AddRule")
//    @Operation(summary = "券模板新增")
//    @CheckPermission(PermissionList.CV_SHOP_COUPON_EDIT)
//    public Result<AddRuleModel> addRule(@RequestBody RuleModifyRequest request) {
//        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//        return shopRuleService.addRule(request, userId, userName);
//    }
//
//    /**
//     * 券模板编辑
//     *
//     * @param request 编辑请求参数
//     * @return 编辑结果
//     */
//    @PostMapping("ModifyRule")
//    @Operation(summary = "券模板编辑")
//    @CheckPermission(PermissionList.CV_SHOP_COUPON_EDIT)
//    public Result modifyRule(@RequestBody RuleModifyRequest request) {
//        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//        return shopRuleService.modifyRule(request, userId, userName);
//    }
}
