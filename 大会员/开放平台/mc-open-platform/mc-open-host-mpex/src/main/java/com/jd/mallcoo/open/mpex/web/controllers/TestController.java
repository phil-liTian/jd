package com.jd.mallcoo.open.mpex.web.controllers;

import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author fanweihua3
 */
@RestController
@RequestMapping("/test")
public class TestController {

    @RequestMapping("/invoke")
    @ApiOperation("Invoke方法")
    public String invoke() throws Exception {

        return "Open mpex is OK";
    }

}