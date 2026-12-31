package com.jd.mallcoo.open.api.web.controllers.coupon.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.v2.model.BatchUseByVCodesModel;
import com.jd.mallcoo.open.api.web.model.coupon.v2.model.CancelUseModelV2;
import com.jd.mallcoo.open.api.web.model.coupon.v2.param.BatchUseByVCodesParam;
import com.jd.mallcoo.open.api.web.model.coupon.v2.param.CancelUseParamV2;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.service.coupon.CouponCodeService;
import com.jd.mallcoo.open.api.web.service.coupon.CouponUseService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券核销、作废相关接口 V2
 */
@Api(tags = "券核销、作废相关接口 V2")
@RestController
@RequestMapping("Coupon/Code/V2")
public class CodeV2Controller extends BaseController {

    @Autowired
    private CouponCodeService couponCodeService;

    @Autowired
    private CouponUseService couponUseService;

    /**
     * 核销撤销接口 没有访问
     */
    @ApiOperation("核销撤销接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/CancelUse")
    public APIResponse<CancelUseModelV2> cancelUse(@RequestBody CancelUseParamV2 param) {
        APIResponse<CancelUseModelV2> result = new APIResponse<>();

        if (param.getCouponInfoList() == null || param.getCouponInfoList().isEmpty()) {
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

        return couponCodeService.cancelUseV2(param, basicInfo);
    }

    /**
     * 券核销接口
     * 注：不支持核销"停车券"类型 没有访问
     */
    @ApiOperation("券核销接口(标准版-不支持停车券)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/BatchUse/ByVCodes/Standard")
    public APIResponse<BatchUseByVCodesModel> batchUseByVCodesCanNotUsePark(@RequestBody BatchUseByVCodesParam param) {
        APIResponse<BatchUseByVCodesModel> response = new APIResponse<>();

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            response.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            response.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            response.setData(null);
            return response;
        }

        return couponUseService.batchUseByVCodes(param, basicInfo);
    }
}
