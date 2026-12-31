package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.core.service.custom.LCGService;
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

/**
 * @author liuxiaoqing45
 * @date 2024-12-04
 */
@RestController
@Api(tags = "老城根")
@RequestMapping("LCG")
public class LCGController extends BaseController{
    @Autowired
    private LCGService lcgService;

    /**
     * 取会员消费、升级信息
     * @return
     */
    @RequestMapping(value = "/GetUpConditionInfo", method = RequestMethod.POST)
    @ApiOperation("获取升级进度")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult getUpConditionInfo(@RequestBody BaseMallIDRequest request) {
        return lcgService.getUpConditionInfo(request);
    }
}
