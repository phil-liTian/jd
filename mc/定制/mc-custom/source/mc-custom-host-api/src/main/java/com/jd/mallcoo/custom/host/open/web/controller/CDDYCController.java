package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.chaoyangdayuecheng.*;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigResponse;
import com.jd.mallcoo.custom.contract.request.cddyc.ReceiveGiftPackageRequest;
import com.jd.mallcoo.custom.contract.response.cddyc.GetGiftPackageConfig;
import com.jd.mallcoo.custom.core.service.custom.CDDYCService;
import com.jd.mallcoo.custom.core.service.custom.CYDYCService;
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

import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/13, 0007 16:03
 */
@RestController
@Api(tags = "成都大悦城")
@RequestMapping("CDDYC")
public class CDDYCController extends BaseController {

    @Autowired
    private CDDYCService cddycService;

    @RequestMapping(value = "/GetGiftPackageConfig", method = RequestMethod.POST)
    @ApiOperation("获取新人礼配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetGiftPackageConfig> getGiftPackageConfig(
            @RequestBody BaseMallIDRequest request) {
        return getResult(x->cddycService.getGiftPackageConfig(x), request);
    }


    @RequestMapping(value = "/ReceiveGiftCoupon", method = RequestMethod.POST)
    @ApiOperation("领取新人礼券")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> receiveGiftCoupon(
            @RequestBody ReceiveGiftPackageRequest request) {
        return getResult(x->cddycService.receiveGiftCoupon(x), request);
    }

}
