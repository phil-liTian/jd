package com.jd.mallcoo.custom.host.open.web.controller;

import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.wth.UserExpiredBounsModel;
import com.jd.mallcoo.custom.core.service.custom.WTHService;
import com.jd.mallcoo.custom.core.service.custom.WuShangService;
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
 * @author liuxiaoqing45
 * @date 2025/11/20
 */
@RestController
@RequestMapping("/WTH")
@Api(tags = "万泰汇")
public class WTHController extends BaseController {
    @Autowired
    private WTHService wthService;
    /**
     * 获取保级金额
     * @return
     */
    @PostMapping("/GetRelegationDiffAmount")
    @ApiOperation("获取保级金额")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<JSONObject> getRelegationDiffAmount(@RequestBody BaseMallIDRequest request){
        return wthService.getRelegationDiffAmount(request);
    }

    /**
     * 获取升级进度
     * @return
     */
    @PostMapping("/GetUpgradeProgress")
    @ApiOperation("获取升级进度")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<JSONObject> getUpgradeProgress(@RequestBody BaseMallIDRequest request){
        return wthService.getUpgradeProgress(request);
    }

    /**
     * 获取清零积分
     * @param request
     * @return
     */
    @PostMapping(value = "GetUserExpiredBouns")
    @ApiOperation("获取清零积分")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<UserExpiredBounsModel> getUserExpiredBouns(@RequestBody BaseMallIDRequest request){
        return  wthService.getUserExpiredBouns(request);
    }
}
