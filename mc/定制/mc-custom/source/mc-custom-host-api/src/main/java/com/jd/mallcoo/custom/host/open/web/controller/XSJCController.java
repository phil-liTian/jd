package com.jd.mallcoo.custom.host.open.web.controller;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.request.xsjc.ModifyPasswordRequest;
import com.jd.mallcoo.custom.contract.request.xsjc.QueryCardBalanceRequest;
import com.jd.mallcoo.custom.core.service.custom.XSJCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-05-12
 */
@RestController
@RequestMapping("/XSJC")
@Api(tags = "新世界城接口")
public class XSJCController {
    @Autowired
    private XSJCService xsjcService;

    /**
     * 修改密码
     *
     * @return
     */
    @ApiOperation("修改密码")
    @PostMapping(value = "/ModifyPassword")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult modifyPassword(@RequestBody ModifyPasswordRequest request) {
        return xsjcService.modifyPassword(request);
    }

    /**
     * 获取动态二维码
     *
     * @return
     */
    @ApiOperation("获取动态二维码")
    @PostMapping(value = "/QueryRand")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult queryRand(@RequestBody BaseMallIDRequest request) throws JsonProcessingException {
        return xsjcService.queryRand(request);
    }

    /**
     * 储值卡查询
     * @param request
     * @return
     * @throws JsonProcessingException
     */
    @ApiOperation("储值卡查询")
    @PostMapping(value = "/QueryCardBalance")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult  queryCardBalance(@RequestBody QueryCardBalanceRequest request) throws JsonProcessingException {
        return xsjcService.queryCardBalance(request);
    }
}
