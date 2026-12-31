package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.dto.wuyue.WYComponentConfigRequest;
import com.jd.mallcoo.custom.contract.dto.wuyue.WYComponentConfigResponse;
import com.jd.mallcoo.custom.core.service.custom.WYService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:03
 */
@RestController
@Api(tags = "吾悦小程序定制")
@RequestMapping("WY")
public class WYController extends BaseController {

    @Autowired
    private WYService wyService;

    @RequestMapping(value = "/GetHomeComponentConfigByType", method = RequestMethod.POST)
    @ApiOperation("吾悦首页组件配置")
    public BizResult<WYComponentConfigResponse> getHomeComponentConfigByType(
            @RequestBody WYComponentConfigRequest request) {
        return getResult(x->wyService.getComponentConfigByType(x), request);
    }

    @RequestMapping(value = "/GetHomeComponentConfigByMallID", method = RequestMethod.POST)
    @ApiOperation("吾悦首页组件配置列表")
    public BizResult<List<WYComponentConfigResponse>> getHomeComponentConfigByMallID(
            @RequestBody WYComponentConfigRequest request) {
        return getResult(x->wyService.getComponentConfigByMallID(x), request);
    }


}
