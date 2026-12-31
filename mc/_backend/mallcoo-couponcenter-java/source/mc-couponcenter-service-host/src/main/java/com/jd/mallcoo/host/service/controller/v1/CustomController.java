package com.jd.mallcoo.host.service.controller.v1;

import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.custom.model.GetCouponListByRuleModel;
import com.jd.mallcoo.service.contract.dto.v1.custom.param.GetCouponListByRuleRequest;
import com.jd.mallcoo.service.core.service.custom.CustomCouponInfoService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 卡券相关定制接口Controller
 */
@RestController
@RequestMapping("Csutom/v1")
@Api(tags = "卡券相关定制接口Controller")
public class CustomController {

    // 服务注入
    /**
     * 定制查券信息Service
     */
    @Autowired
    private CustomCouponInfoService customCouponInfoService;

    /**
     * 根据指定券模板分页获取其所有的指定使用状态的券信息
     * @param request 接口入参
     * @return APIResponse<GetCouponListByRuleModel>
     */
    @PostMapping("GetCouponListByRule")
    @ApiOperation(value = "根据指定券模板分页获取其所有的指定使用状态的券信息")
    public APIResponse<GetCouponListByRuleModel> getCouponListByRule(@RequestBody GetCouponListByRuleRequest request) {
        return customCouponInfoService.getCouponListByRule(request);
    }
}