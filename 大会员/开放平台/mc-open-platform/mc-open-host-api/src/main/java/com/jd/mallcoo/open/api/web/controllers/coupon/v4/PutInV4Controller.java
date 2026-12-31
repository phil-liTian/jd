package com.jd.mallcoo.open.api.web.controllers.coupon.v4;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.v3.param.GetPutInAllParamV3;
import com.jd.mallcoo.open.api.web.model.coupon.v4.model.GetPutInPageModelV4;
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
 * 券投放相关接口V4
 */
@Api(tags = "券投放相关接口V4")
@RestController
@RequestMapping("Coupon/PutIn/V4")
public class PutInV4Controller extends BaseController {

    @Autowired
    private CouponPutInService couponPutInService;

    /**
     * 获取所有券规则与对应投放库存信息接口 单日1500
     */
    @ApiOperation("获取所有券规则与对应投放库存信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetAll")
    public APIResponse<List<GetPutInPageModelV4>> getPutInPage(@RequestBody GetPutInAllParamV3 param) {
        APIResponse<List<GetPutInPageModelV4>> result = new APIResponse<>();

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
        return couponPutInService.getPutInPage(param, basicInfo);
    }
}
