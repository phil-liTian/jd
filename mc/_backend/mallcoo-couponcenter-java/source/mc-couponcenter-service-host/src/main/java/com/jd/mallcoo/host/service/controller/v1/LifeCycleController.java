package com.jd.mallcoo.host.service.controller.v1;

import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.lifecycle.model.GetListByIDOrVCodeModel;
import com.jd.mallcoo.service.contract.dto.v1.lifecycle.param.GetListByIDOrVCodeParam;
import com.jd.mallcoo.service.core.service.lifecycle.LifeCycleService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券生命周期相关接口
 */
@RestController
@RequestMapping("Coupon/LifeCycle/v1")
@Api(tags = "券生命周期相关接口")
public class LifeCycleController {

    /**
     * 应用基础配置：是否开启ES查询通道
     */
    @Value("${couponcenter.openES:false}")
    private boolean openES;

    /**
     * 生命周期service
     */
    @Autowired
    private LifeCycleService lifeCycleService;

    /**
     * 根据券ID或VCode获取其对应的所有生命周期的列表
     * @param request 请求参数
     * @return APIResponse<GetListByIDOrVCodeModel>
     */
    @PostMapping("GetList/ByIDOrVCode")
    @ApiOperation(value = "根据券ID或VCode获取其对应的所有生命周期的列表")
    public APIResponse<GetListByIDOrVCodeModel> getListByIDOrVCode(@RequestBody GetListByIDOrVCodeParam request) {
        return lifeCycleService.getListByIDOrVCode(request, openES);
    }
}