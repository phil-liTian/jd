package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.ppreferential.EditCouponRightsSetRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.ppreferential.SetDiscountSetRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.ppreferential.*;
import com.jd.mallcoo.mp.host.mp.dto.GetRightsSetRequest;
import com.jd.mallcoo.mp.mp.contract.activity.RightsSetParam;
import com.jd.mallcoo.mp.mp.contract.model.RightsSetParamModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.business.MPDiscountInfoBusiness;
import com.jd.mallcoo.mp.mp.contract.activity.CouponRightsSetParam;
import com.jd.mallcoo.mp.mp.contract.response.GetRightsSetResponse;
import com.jd.mallcoo.mp.mp.contract.response.ResponseModel;
import com.jd.mallcoo.mp.pojo.entity.activity.CouponRightsSet;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.*;

import java.util.HashMap;
import java.util.Map;

/**
 * 优惠配置控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.PpreferentialConfigController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("PpreferentialConfig/")
@Tag(name = "优惠配置管理")
public class PpreferentialConfigController extends BaseController {
//
//    private static final Logger logger = LoggerFactory.getLogger(PpreferentialConfigController.class);
//
//    @Autowired
//    private MPDiscountInfoBusiness mpDiscountInfoBusiness;
//
//    @Value("${site.domain.mp:}")
//    private String siteDomainMP;
//
//    /**
//     * 优惠配置首页
//     *
//     * @param mallID 商场ID
//     * @return 首页数据
//     */
//    @GetMapping("Index")
//    @Operation(summary = "优惠配置首页")
//    public ApiResponse<IndexResponse> index(
//            @RequestParam @Parameter(description = "商场ID") Long mallID) {
//        IndexResponse response = new IndexResponse();
//        response.setMallId(mallID);
//        return ApiResponse.success(response);
//    }
//
//    /**
//     * 获取首页配置数据
//     *
//     * @param request 请求参数
//     * @return 首页配置数据
//     */
//    @GetMapping("IndexView")
//    @Operation(summary = "获取首页配置数据")
//    public ApiResponse<IndexViewResponse> indexView(@RequestBody GetRightsSetRequest request) {
//        IndexViewResponse response = new IndexViewResponse();
//        RightsSetParamModel model = new RightsSetParamModel();
//
//        if (request == null || request.getMallID() == null) {
//            model.setIsHasData(false);
//            model.setMess("参数错误");
//            response.setData(model);
//            return ApiResponse.success(response);
//        }
//
//        try {
//            // 调用 MPDiscountInfoBusiness 获取优惠配置
//            GetRightsSetResponse tempRes = mpDiscountInfoBusiness.getDiscountSet(request.getMallID(), siteDomainMP);
//
//            if (tempRes.getCode() == 1) {
//                model.setIsHasData(true);
//                model.setList(tempRes.getData());
//                // 检查是否有编辑权限
//                model.setIsHasEdit(hasPermission(Permission.ACTIVITY_CONFIG_MANAGE));
//            } else {
//                model.setIsHasData(false);
//                model.setMess(tempRes.getCode() + tempRes.getMessage());
//            }
//        } catch (Exception ex) {
//            logger.error("获取优惠配置失败", ex);
//            model.setIsHasData(false);
//            model.setMess("获取优惠配置失败: " + ex.getMessage());
//        }
//
//        response.setData(model);
//        return ApiResponse.success(response);
//    }
//
//    /**
//     * 券优惠核心配置
//     *
//     * @param mallID 商场ID
//     * @return 配置页面
//     */
//    @GetMapping("CouponDeduction")
//    @Operation(summary = "券优惠核心配置")
//    public ApiResponse<CouponDeductionResponse> couponDeduction(
//            @RequestParam @Parameter(description = "商场ID") Long mallID) {
//        CouponDeductionResponse response = new CouponDeductionResponse();
//        response.setMallId(mallID);
//        return ApiResponse.success(response);
//    }
//
//    /**
//     * 获取优惠券配置
//     *
//     * @param mallID 商场ID
//     * @return 优惠券配置
//     */
//    @PostMapping("GetCouponConfig")
//    @Operation(summary = "获取优惠券配置")
//    public ApiResponse<CouponConfigResponse> getCouponConfig(
//            @RequestParam @Parameter(description = "商场ID") Long mallID) {
//
//        if (mallID == null || mallID <= 0) {
//            return ApiResponse.fail("请传入商场ID");
//        }
//
//        try {
//            // 调用 MPDiscountInfoBusiness 获取配置
//            CouponRightsSet couponModel = mpDiscountInfoBusiness.getCouponConfig(mallID);
//
//            CouponConfigResponse response = new CouponConfigResponse();
//            Map<String, Object> config = new HashMap<>();
//
//            if (couponModel != null && couponModel.getID() != null && couponModel.getID() > 0) {
//                // 将 CouponRightsSet 转换为 Map
//                config.put("id", couponModel.getID());
//                config.put("mallID", couponModel.getMallID());
//                config.put("couponLimitType", couponModel.getCouponLimitType());
//                config.put("couponUseNumber", couponModel.getCouponUseNumber());
//                config.put("couponUseNumberEverytime", couponModel.getCouponUseNumberEverytime());
//                config.put("isIntellegent", couponModel.getIsIntellegent());
//                config.put("couponType", 1); // 默认为代金券
//            }
//
//            response.setConfig(config);
//            return ApiResponse.success(response);
//        } catch (Exception ex) {
//            logger.error("获取优惠券配置失败", ex);
//            return ApiResponse.fail("获取配置失败: " + ex.getMessage());
//        }
//    }
//
//    /**
//     * 设置券优惠规则
//     *
//     * @param request 请求参数
//     * @return 操作结果
//     */
//    @PostMapping("EditCouponRightsSet")
//    @Operation(summary = "设置券优惠规则")
//    public ApiResponse<Boolean> editCouponRightsSet(@RequestBody CouponRightsSetParam request) {
//        if (request == null) {
//            return ApiResponse.fail("参数错误");
//        }
//
//        // 不管前端传什么都只有代金券
//        request.setCouponType(1);
//
//        try {
//
//            // 调用 MPDiscountInfoBusiness 添加优惠配置
//            ResponseModel res = mpDiscountInfoBusiness.addCouponRightsSet(request, getCurrentUserId(), getCurrentUserName());
//
//            if (res.getCode() == 1) {
//                return ApiResponse.success(true);
//            } else {
//                return ApiResponse.fail(res.getMessage());
//            }
//        } catch (Exception ex) {
//            logger.error("设置券优惠规则失败", ex);
//            return ApiResponse.fail("设置失败: " + ex.getMessage());
//        }
//    }
//
//    /**
//     * 设置优惠券配置状态
//     *
//     * @param request 请求参数
//     * @return 操作结果
//     */
//    @PostMapping("SetDiscountSet")
//    @Operation(summary = "设置优惠券配置状态")
//    public ApiResponse<Boolean> setDiscountSet(@RequestBody SetDiscountSetRequest request) {
//        if (request == null) {
//            return ApiResponse.fail("参数错误");
//        }
//
//        try {
//            // 将请求参数转换为 RightsSetParam
//            RightsSetParam item = new RightsSetParam();
//            item.setMallID(request.getMallID());
//            item.setOrderRecord(request.getOrderRecord());
//            item.setStatus(request.getStatus());
//
//            // 调用 MPDiscountInfoBusiness 设置优惠
//            ResponseModel setResult = mpDiscountInfoBusiness.setDiscountSet(item);
//
//            if (setResult.getCode() == 1) {
//                return ApiResponse.success(true);
//            } else {
//                return ApiResponse.fail(setResult.getMessage());
//            }
//        } catch (Exception ex) {
//            logger.error("设置优惠券配置状态失败", ex);
//            return ApiResponse.fail("设置失败: " + ex.getMessage());
//        }
//    }
}
