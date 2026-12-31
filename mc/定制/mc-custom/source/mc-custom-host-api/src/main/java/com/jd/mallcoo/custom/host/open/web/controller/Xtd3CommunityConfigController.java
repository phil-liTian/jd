package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.response.xtd3community.Xtd3CommunityBuildingListResponse;
import com.jd.mallcoo.custom.contract.response.xtd3community.Xtd3CommunityConfigListResponse;
import com.jd.mallcoo.custom.core.service.custom.Xtd3CommunityConfigService;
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
 * 新天地V3 社区认证页配置 C 端接口
 */
@RestController
@RequestMapping("/Xtd3Community")
@Api(tags = "新天地V3 社区认证页配置 C 端接口")
public class Xtd3CommunityConfigController extends BaseController {

    @Autowired
    private Xtd3CommunityConfigService xtd3CommunityConfigService;

    @ApiOperation("查询配置卡片列表")
    @PostMapping("/GetConfigList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Xtd3CommunityConfigListResponse> getConfigList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xtd3CommunityConfigService.getConfigList(x), request);
    }

    @ApiOperation("查询周边办公楼宇列表")
    @PostMapping("/GetBuildingList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Xtd3CommunityBuildingListResponse> getBuildingList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xtd3CommunityConfigService.getBuildingList(x), request);
    }
}
