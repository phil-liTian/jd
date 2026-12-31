package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.request.xjzx.XJZXScanQRUpgradeRequest;
import com.jd.mallcoo.custom.contract.response.xjzx.XJZXScanQRUpgradeResponse;
import com.jd.mallcoo.custom.core.service.custom.XJZXService;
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
 * 新嘉中心 - C 端定制接口
 * 提供小程序扫码升级会员等级等功能
 */
@RestController
@RequestMapping("/XJZX")
@Api(tags = "新嘉中心C端定制接口")
public class XJZXController extends BaseController {

    @Autowired
    private XJZXService xjzxService;

    /**
     * 扫码升级会员等级
     * 用户在小程序内扫描后台导出的二维码后调用本接口完成卡级升级。
     * @param request 入参：VCode（二维码验证码）
     * @return 升级结果（1升级成功 / 2已记录未调整 / 3待升级）
     */
    @ApiOperation("扫码升级会员等级")
    @PostMapping("/ScanQRUpgrade")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<XJZXScanQRUpgradeResponse> scanQRUpgrade(@RequestBody XJZXScanQRUpgradeRequest request) {
        return getResult(x -> xjzxService.scanQRUpgrade(x), request);
    }
}