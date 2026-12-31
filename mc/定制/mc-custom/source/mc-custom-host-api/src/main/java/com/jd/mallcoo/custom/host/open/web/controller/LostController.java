package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.dto.hj.*;
import com.jd.mallcoo.custom.contract.request.hj.*;
import com.jd.mallcoo.custom.core.service.custom.HJService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


/**
 * 13134、13135西安&郑州熙地港项目定制失物招领功能
 */
@RestController
@Api(tags = "失物招领")
@RequestMapping("Lost")
public class LostController extends BaseController {

    @Autowired
    private HJService hjService;

    @RequestMapping(value = "/LostArticleRegistration", method = RequestMethod.POST)
    @ApiOperation("失物下单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<LostArticleRegistrationRecordDto> lostArticleRegistration(@RequestBody LostArticleRegistrationRequest request) {
        return hjService.lostArticleRegistration(request, false);
    }

}
