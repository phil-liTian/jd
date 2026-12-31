package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.open.contract.mpapi.DebugApiRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.OpenApiDTO;
import com.jd.mallcoo.open.core.mp.mongo.open.service.ApiConfigService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author zhangzhiheng19
 */
@Api(tags = "调试工具")
@RestController
@RequestMapping("/tools")
public class OpenToolController {

    @Autowired
    private ApiConfigService apiConfigService;

    @ApiOperation("openApi接口调试")
    @PostMapping("/openApi")
    public BizResult<OpenApiDTO> debugApiConfig(@RequestBody @Validated DebugApiRequest request) {

        return apiConfigService.debugApiConfig(request);
    }
}
