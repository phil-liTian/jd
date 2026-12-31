package com.jd.mallcoo.host.service.controller.v2;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;
import com.jd.mallcoo.service.core.service.openapi.OpenUseService;
import com.jd.mallcoo.service.core.service.openapi.OpenPutInService;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.OpenAPIResponse;
import com.jd.mallcoo.service.contract.dto.v2.openapi.param.BatchUseCouponParam;
import com.jd.mallcoo.service.contract.dto.v2.openapi.model.BatchUseCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetPutInCouponRuleManageParam;
import com.jd.mallcoo.service.contract.dto.v2.openapi.model.GetPutInCouponRuleManageModelV2;
import java.util.List;

@RestController
@RequestMapping("Coupon/OpenAPI/v2")
@Api(tags = "开放平台专用接口控制器 V2")
public class OpenAPIV2Controller {
    /**
     * 开放平台券核销service
     */
    @Autowired
    private OpenUseService openUseService;

    /**
     * 开放平台券投放查询service
     */
    @Autowired
    private OpenPutInService openPutInService;

    /**
     * 券核销接口【第三方平台专用】
     * 注：不支持核销“停车券”类型的卡券
     * @param param 请求参数
     * @return 响应结果
     */
    @PostMapping("BatchUseCoupon/CanNotUsePark")
    @ApiOperation(value = "券核销接口【第三方平台专用】", notes = "注：不支持核销“停车券”类型的卡券")
    public APIResponse<BatchUseCouponModel> batchUseCouponCanNotUsePark(@RequestBody BatchUseCouponParam param) throws Exception {
        return openUseService.batchUse(param, false);
    }

    /**
     * 获取券模板与对应投放库存信息接口【第三方平台专用】
     * @param param 接口入参
     * @return 响应结果
     */
    @PostMapping("GetPutInCouponRuleManage")
    @ApiOperation(value = "获取券模板与对应投放库存信息接口【第三方平台专用】")
    public OpenAPIResponse<List<GetPutInCouponRuleManageModelV2>> getPutInCouponRuleManageV2Op(@RequestBody GetPutInCouponRuleManageParam param) throws Exception {
        return openPutInService.getPutInCouponRuleManageV2(param);
    }
}