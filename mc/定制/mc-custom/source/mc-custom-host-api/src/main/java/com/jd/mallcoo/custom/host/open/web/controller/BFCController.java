package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.core.service.custom.BFCService;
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

@RestController
@RequestMapping("BFC")
@Api(tags = "BFC定制接口")
public class BFCController extends BaseController {
    @Autowired
    private BFCService bfcService;

    @ApiOperation("判断是否为星选会员")
    @PostMapping("isXingXuanMember")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> isXingxXuanMember(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> bfcService.isXingxXuanMember(x), request);
    }
}
