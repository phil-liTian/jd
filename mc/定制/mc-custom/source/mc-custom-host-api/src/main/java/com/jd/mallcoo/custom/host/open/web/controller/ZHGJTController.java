package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.response.zhgjt.IdentityDisplayItemResponse;
import com.jd.mallcoo.custom.core.service.custom.ZHGJTService;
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

import java.util.List;

/**
 * 珠光集团 C端接口
 */
@RestController
@RequestMapping("/ZHGJT")
@Api(tags = "珠光集团C端接口")
public class ZHGJTController extends BaseController {

    @Autowired
    private ZHGJTService zhgjtService;

    @ApiOperation("获取用户展示身份列表")
    @PostMapping("/GetIdentityDisplayList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<IdentityDisplayItemResponse>> getIdentityDisplayList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> zhgjtService.getDisplayList(x), request);
    }
}
