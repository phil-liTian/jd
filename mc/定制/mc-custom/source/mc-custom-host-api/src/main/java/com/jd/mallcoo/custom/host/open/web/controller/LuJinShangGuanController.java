package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.service.custom.LuJinShangGuanService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/LJSG")
@Api(tags = "路劲商管API接口")
public class LuJinShangGuanController extends BaseController {

    @Autowired
    private LuJinShangGuanService luJinShangGuanService;

    @RequestMapping(value = "/QueryMemberVerify", method = RequestMethod.POST)
    @ApiOperation("查询用户业主信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> queryMemberVerify(@RequestBody BaseUserIdRequest request) {
        return getResult(()->luJinShangGuanService.queryMemberVerify(request));

    }

}
