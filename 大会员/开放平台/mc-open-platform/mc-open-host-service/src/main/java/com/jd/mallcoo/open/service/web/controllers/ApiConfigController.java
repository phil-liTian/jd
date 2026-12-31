package com.jd.mallcoo.open.service.web.controllers;

import com.jd.mallcoo.open.contract.openapi.MallCubeApiRequest;
import com.jd.mallcoo.open.contract.openapi.OpenApiDebugRequest;
import com.jd.mallcoo.open.contract.openapi.OpenApiRequest;
import com.jd.mallcoo.open.contract.openapi.res.entity.MallCubeApiResponse;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.core.mongo.open.service.ApiConfigService;
import io.swagger.annotations.Api;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.Map;

@Api(tags = "接口配置管理")
@RestController
@RequestMapping("/apiConfig")
public class ApiConfigController {

    private static final Logger logger = LoggerFactory.getLogger(ApiConfigController.class);

    @Autowired
    private ApiConfigService apiConfigService;

    @PostMapping("/invoke")
    public OpenApiResponse invoke(@RequestBody @Validated OpenApiRequest request) {

        // url路径特殊处理
        if (request.getUrl().endsWith("/")) {
            var url = request.getUrl();
            request.setUrl(url.substring(0, url.length() - 1));
        }

        var response = apiConfigService.invoke(request);
        return response;
    }
    @PostMapping("/mallcube/invoke")
    public Map mallCubeInvoke(@RequestBody @Validated MallCubeApiRequest request) {
        var response = apiConfigService.mallCubeInvoke(request);
        return response;
    }
    @PostMapping("/mallcube/debug")
    public Map mallCubeDebug(@RequestBody @Validated OpenApiDebugRequest request) {
        var response = apiConfigService.mallCubeDebug(request);
        return response;
    }
    @PostMapping("/debug/invoke")
    public OpenApiResponse debugInvoke(@RequestBody @Validated OpenApiDebugRequest request) {
        var response = apiConfigService.debugInvoke(request);
        return response;
    }

}
