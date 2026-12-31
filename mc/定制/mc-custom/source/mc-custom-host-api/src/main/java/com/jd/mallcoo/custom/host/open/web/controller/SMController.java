package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.sm.DeleteRewardRecordRequest;
import com.jd.mallcoo.custom.contract.dto.sm.ConsumeRewardRecordDto;
import com.jd.mallcoo.custom.contract.dto.sm.ConsumeStatDto;
import com.jd.mallcoo.custom.core.service.custom.SMService;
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
 * @date 2024-09-26
 */
@RestController
@Api(tags = "SM集团")
@RequestMapping("SM")
public class SMController extends BaseController {

    @Autowired
    private SMService smService;

    /**
     * 获取账单
     * @param request
     * @return
     */
    @PostMapping("GetConsumeStat")
    @ApiOperation("获取账单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ConsumeStatDto> getConsumeStat(@RequestBody BaseMallIDRequest request) {
        return smService.getConsumeStat(request);
    }

    /**
     * 发送奖励
     * @param request
     * @return
     */
    @PostMapping("SendReward")
    @ApiOperation("发送奖励")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ConsumeRewardRecordDto> sendReward(@RequestBody BaseMallIDRequest request) {
        return smService.sendReward(request);
    }

    /**
     * 删除记录
     * 用于删除测试数据
     * @return
     */
    @PostMapping("DeleteRewardRecord")
    @ApiOperation("删除记录")
    public BizResult deleteRewardRecord(@RequestBody DeleteRewardRecordRequest request){
        return smService.deleteRewardRecord(request);
    }
}
