package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.xtd3auth.Xtd3AuthQueryRequest;
import com.jd.mallcoo.custom.contract.request.xtd3auth.Xtd3AuthSubmitRequest;
import com.jd.mallcoo.custom.contract.response.xtd3auth.Xtd3AuthStatusResponse;
import com.jd.mallcoo.custom.core.service.custom.Xtd3IdentityAuthService;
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
 * 新天地V3 社区身份认证 C 端接口
 */
@RestController
@RequestMapping("/Xtd3IdentityAuth")
@Api(tags = "新天地V3 社区身份认证 C 端接口")
public class Xtd3IdentityAuthController extends BaseController {

    @Autowired
    private Xtd3IdentityAuthService xtd3IdentityAuthService;

    @ApiOperation("获取所有认证类型状态列表")
    @PostMapping("/GetStatusList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<Xtd3AuthStatusResponse>> getStatusList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xtd3IdentityAuthService.getStatusList(x), request);
    }

    @ApiOperation("获取认证状态（单个类型）")
    @PostMapping("/GetStatus")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Xtd3AuthStatusResponse> getStatus(@RequestBody Xtd3AuthQueryRequest request) {
        return getResult(x -> xtd3IdentityAuthService.getStatus(x), request);
    }

    @ApiOperation("提交认证申请")
    @PostMapping("/Submit")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Xtd3AuthStatusResponse> submit(@RequestBody Xtd3AuthSubmitRequest request) {
        return getResult(x -> xtd3IdentityAuthService.submit(x), request);
    }

    @ApiOperation("获取认证详情")
    @PostMapping("/GetDetail")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Xtd3AuthStatusResponse> getDetail(@RequestBody Xtd3AuthQueryRequest request) {
        return getResult(x -> xtd3IdentityAuthService.getDetail(x), request);
    }

    @ApiOperation("获取申请历史列表")
    @PostMapping("/GetHistory")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<Xtd3AuthStatusResponse>> getHistory(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xtd3IdentityAuthService.getHistory(x), request);
    }
}
