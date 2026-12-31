package com.jd.mallcoo.open.api.web.controllers.coupon;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.model.*;
import com.jd.mallcoo.open.api.web.model.coupon.param.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.service.coupon.CouponCodeService;
import com.jd.mallcoo.open.api.web.service.coupon.CouponUseService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 券核销相关接口
 */
@Api(tags = "券核销相关接口")
@RestController
@RequestMapping("Coupon/Code/V1")
public class CodeController extends BaseController {

    @Autowired
    private CouponCodeService couponCodeService;

    @Autowired
    private CouponUseService couponUseService;

    /**
     * 券核销接口
     * 注:支持核销"停车券"类型 单日4000
     */
    @ApiOperation("券核销接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Use/ByVCode")
    public APIResponse<UseByVCodeModel> useByVCode(@RequestBody UseByVCodeParam param) {
        APIResponse<UseByVCodeModel> result = new APIResponse<>();

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        result = couponUseService.useByVCode(param, basicInfo, true);
        return result;
    }

    /**
     * 券核销接口
     * 注:不支持核销"停车券"类型
     */
    @ApiOperation("券核销接口(不支持停车券)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Use/ByVCode/Standard")
    public APIResponse<UseByVCodeModel> useByVCodeCanNotUsePark(@RequestBody UseByVCodeParam param) {
        APIResponse<UseByVCodeModel> result = new APIResponse<>();

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        result = couponUseService.useByVCode(param, basicInfo, false);
        return result;
    }

    /**
     * 核销撤销接口
     */
    @ApiOperation("核销撤销接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/CancelUse")
    public APIResponse<CancelUseModel> cancelUse(@RequestBody CancelUseParam param) {
        APIResponse<CancelUseModel> result = new APIResponse<>();

        if (param.getCouponInfoList() == null || param.getCouponInfoList().isEmpty()
                || param.getChangePlatform() == null || param.getChangePlatform() == 0) {
            result.setCode(ClientCode.PARAMS_ERROR.getCode());
            result.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return result;
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        return couponCodeService.cancelUse(param, basicInfo);
    }

    /**
     * 券核销检查接口 单日5000
     * 注:支持核销"停车券"类型
     */
    @ApiOperation("券核销检查接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Check/ByVCode")
    public APIResponse<CheckByVCodeModel> checkByVCode(@RequestBody CheckByVCodeParam param) {
        APIResponse<CheckByVCodeModel> result = new APIResponse<>();

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        result = couponUseService.checkByVCode(param, basicInfo, true);
        return result;
    }

    /**
     * 券核销检查接口
     * 注:不支持核销"停车券"类型
     */
    @ApiOperation("券核销检查接口(不支持停车券)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Check/ByVCode/Standard")
    public APIResponse<CheckByVCodeModel> checkByVCodeCanNotUsePark(@RequestBody CheckByVCodeParam param) {
        APIResponse<CheckByVCodeModel> result = new APIResponse<>();

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        result = couponUseService.checkByVCode(param, basicInfo, false);
        return result;
    }

    /**
     * 券作废(领取撤销)接口
     */
    @ApiOperation("券作废(领取撤销)接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/CancelSend")
    public APIResponse<CancelSendModel> cancelSend(@RequestBody CancelSendParam param) {
        APIResponse<CancelSendModel> response = new APIResponse<>();

        if (param == null || !StringUtils.hasText(param.getBussinessID())) {
            response.setCode(ClientCode.PARAMS_ERROR.getCode());
            response.setMessage(ClientCode.PARAMS_ERROR.getDescription());
            return response;
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            response.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            response.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return response;
        }

        response = couponCodeService.cancelSend(param, basicInfo);
        return response;
    }

    /**
     * 上传第三方券码
     */
    @ApiOperation("上传第三方券码")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ThirdVCode/BatchAdd")
    public APIResponse<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(@RequestBody ThirdVCodeBatchAddParam param) {
        APIResponse<ThirdVCodeBatchAddModel> response = new APIResponse<>();

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            response.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            response.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return response;
        }

        response = couponCodeService.thirdVCodeBatchAdd(param, basicInfo);
        return response;
    }

    /**
     * 根据券码批量查询券状态接口
     */
    @ApiOperation("根据券码批量查询券状态接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetBatchUseState/ByVCode")
    public APIResponse<List<GetBatchUseStateByVCodeModel>> getBatchUseStateByVCode(@RequestBody GetBatchUseStateByVCodeParam param) {
        APIResponse<List<GetBatchUseStateByVCodeModel>> response = new APIResponse<>();

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            response.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            response.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return response;
        }

        response = couponCodeService.getBatchUseStateByVCode(param, basicInfo);
        return response;
    }

    /**
     * 券冻结/解冻接口
     */
    @ApiOperation("券冻结/解冻接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/FreezeAndThaw")
    public APIResponse<FreezeAndThawModel> freezeAndThaw(@RequestBody FreezeAndThawParam param) {
        APIResponse<FreezeAndThawModel> response = new APIResponse<>();
        response.setCode(ClientCode.SUCCESS.getCode());
        response.setMessage(ClientCode.SUCCESS.getDescription());

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            response.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            response.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return response;
        }

        response = couponCodeService.freezeAndThaw(param, basicInfo);
        return response;
    }
}
