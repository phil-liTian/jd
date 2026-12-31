package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.dto.jm.GetUserCanConvertResponse;
import com.jd.mallcoo.custom.contract.request.jm.QueryDestroyUserInfoRequest;
import com.jd.mallcoo.custom.core.service.custom.JinMaoService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@Api(tags = "金茂")
@RequestMapping("JM")
public class JMController extends BaseController {
    @Autowired
    private JinMaoService jinMaoService;

    @RequestMapping(value = "/getUserCanConvert", method = RequestMethod.POST)
    @ApiOperation("查询会员是否需要进行积分清洗")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUserCanConvertResponse> getUserCanConvert(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> jinMaoService.getUserCanConvert(x), request);

    }


    @RequestMapping(value = "/bonusConvert", method = RequestMethod.POST)
    @ApiOperation("历史积分转换")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> bonusConvert(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> jinMaoService.bonusConvert(x), request);

    }

    @RequestMapping(value = "/delJMCategoryMap", method = RequestMethod.POST)
    public BizResult<Boolean> delJMCategoryMap(@RequestBody IdRequest request) {
        return getResult(x -> jinMaoService.delJMCategoryMap(x), request);
    }


    /**
     * 根据手机号查询用是否处于冷静期
     * @return
     */
    @RequestMapping(value = "/QueryDestroyUserInfo", method = RequestMethod.POST)
    public  BizResult  queryDestroyUserInfo(@RequestBody QueryDestroyUserInfoRequest request)
    {
        return jinMaoService.queryDestroyUserInfo(request);
    }
}
