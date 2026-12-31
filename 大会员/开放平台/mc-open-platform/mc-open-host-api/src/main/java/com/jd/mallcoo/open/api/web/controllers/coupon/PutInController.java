package com.jd.mallcoo.open.api.web.controllers.coupon;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.model.GetPutInAllModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.service.coupon.CouponPutInService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 券投放相关接口
 */
@Api(tags = "券投放相关接口")
@RestController
@RequestMapping("Coupon/PutIn/V1")
public class PutInController extends BaseController {

    @Autowired
    private CouponPutInService couponPutInService;

    /**
     * 获取所有券规则与对应投放库存信息接口
     */
    @ApiOperation("获取所有券规则与对应投放库存信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetAll")
    public APIResponse<List<GetPutInAllModel>> getPutInAll() {
        APIResponse<List<GetPutInAllModel>> result = new APIResponse<>();

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            result.setCode(ClientCode.BASIC_INFO_IS_NULL.getCode());
            result.setMessage(ClientCode.BASIC_INFO_IS_NULL.getDescription());
            return result;
        }

        result = couponPutInService.getPutInAll(basicInfo);
        return result;
    }
}
