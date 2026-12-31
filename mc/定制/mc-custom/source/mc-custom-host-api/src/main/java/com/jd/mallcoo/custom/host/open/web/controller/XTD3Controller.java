package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.request.xtd3.Xtd3GetMyRightsRequest;
import com.jd.mallcoo.custom.contract.response.xtd3.Xtd3CardLevelBgConfigResponse;
import com.jd.mallcoo.custom.contract.response.xtd3.Xtd3MyRightsResponse;
import com.jd.mallcoo.custom.core.service.custom.XTD3Service;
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
 * 新天地V3 会员权益 C 端接口
 */
@RestController
@RequestMapping("/Xtd3MemberRights")
@Api(tags = "新天地V3 会员权益 C 端接口")
public class XTD3Controller extends BaseController {

    @Autowired
    private XTD3Service xtd3Service;

    @ApiOperation("我的权益")
    @PostMapping("/GetMemberRights")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Xtd3MyRightsResponse> getMemberRights(@RequestBody Xtd3GetMyRightsRequest request) {
        return getResult(x -> xtd3Service.getMyRights(x), request);
    }

    @ApiOperation("卡级全局背景配置")
    @PostMapping("/GetCardLevelBgConfig")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Xtd3CardLevelBgConfigResponse> getCardLevelBgConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xtd3Service.getCardLevelBgConfig(x), request);
    }
}
