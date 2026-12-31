package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.jiaTingHui.ReadingKeyRequest;
import com.jd.mallcoo.custom.core.service.custom.JiaTingHuiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@RestController
@Api(tags = "嘉亭荟-定制API接口")
@RequestMapping("JiaTingHui/API")
public class JiaTingHuiController extends BaseController {

    @Autowired
    private JiaTingHuiService jiaTingHuiService;

    @ApiOperation("品读")
    @RequestMapping(value = "/Read", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> read(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> jiaTingHuiService.read(x), request);

    }

    @ApiOperation("捐书")
    @RequestMapping(value = "/DonateBook", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> donateBook(@RequestBody ReadingKeyRequest request) {
        return getResult(x -> jiaTingHuiService.donateBook(x), request);
    }

}
