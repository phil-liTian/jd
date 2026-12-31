package com.jd.mallcoo.custom.host.open.web.controller;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.core.service.custom.HangTianKeJiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;

@RestController
@RequestMapping("/HTKJC")
@Api(tags = "航天科技城API接口")
public class HangTianKeJiController extends BaseController {

    @Autowired
    private HangTianKeJiService hangTianKeJiService;

    @RequestMapping(value = "/CheckPhone", method = RequestMethod.POST)
    @ApiOperation("办公楼认证")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> checkPhone(@RequestBody BaseUserIdRequest request) {
        return getResult(()->hangTianKeJiService.checkPhone(request));

    }

}
