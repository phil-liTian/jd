package com.jd.mallcoo.open.api.web.controllers.coupon.v3;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.v2.model.GetPutInAllModelV2;
import com.jd.mallcoo.open.api.web.model.coupon.v3.param.GetPutInAllParamV3;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.service.coupon.CouponPutInService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 券投放相关接口 V3
 */
@Api(tags = "券投放相关接口 V3")
@RestController
@RequestMapping("Coupon/PutIn/V3")
public class PutInV3Controller extends BaseController {

    @Autowired
    private CouponPutInService couponPutInService;

    /**
     * 获取所有券规则与对应投放库存信息接口 单日100
     */
    @ApiOperation("获取所有券规则与对应投放库存信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetAll")
    public APIResponse<List<GetPutInAllModelV2>> getPutInAll(@RequestBody GetPutInAllParamV3 param) {
        APIResponse<List<GetPutInAllModelV2>> result = new APIResponse<>();

        // 基础参数校验
        if (param == null || param.getPageIndex() < 1 || param.getPageSize() > 100) {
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

        // 调用服务获取券投放数据
        return couponPutInService.getPutInAllV3(param, basicInfo);
    }
}
