package com.jd.mallcoo.open.service.web.controllers;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author fanweihua3
 */
@Api(tags = "测试")
@RestController
@RequestMapping("/test")
public class TestController {

    @RequestMapping("/invoke")
    @ApiOperation("Invoke方法")
    public String invoke() throws Exception {

        return "Service is OK";
    }

}