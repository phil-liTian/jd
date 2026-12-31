package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.sanlitun.MedaConfigResponse;
import com.jd.mallcoo.custom.core.service.custom.SanlitunService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@ApiOperation("三里屯接口")
@RequestMapping("Sanlitun")
public class SanlitunController extends BaseController {
    @Autowired
    private SanlitunService sanlitunService;

    @ApiOperation("三里屯定制勋章配置")
    @RequestMapping(value = "/medaConfig",method = RequestMethod.POST)
    public BizResult<List<MedaConfigResponse>> medaConfig(@RequestBody BaseMallIDRequest request){
        return getResult(x->sanlitunService.medaConfig(x),request);
    }
}
