package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.sm.DeleteRewardRecordRequest;
import com.jd.mallcoo.custom.contract.dto.sjc.SJCConsumeStatDto;
import com.jd.mallcoo.custom.contract.dto.sm.ConsumeRewardRecordDto;
import com.jd.mallcoo.custom.core.service.custom.SJCService;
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
 * @date 2024-12-10
 */
@RestController
@Api(tags = "世界城")
@RequestMapping("SJC")
public class SJCController extends BaseController {
    @Autowired
    private SJCService sjcService;

    /**
     * 获取账单
     * @param request
     * @return
     */
    @PostMapping("GetConsumeStat")
    @ApiOperation("获取账单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<SJCConsumeStatDto> getConsumeStat(@RequestBody BaseMallIDRequest request) {
        return sjcService.getConsumeStat(request);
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
        return sjcService.sendReward(request);
    }

    /**
     * 删除记录
     * 用于删除测试数据
     * @return
     */
    @PostMapping("DeleteRewardRecord")
    @ApiOperation("删除记录")
    public BizResult deleteRewardRecord(@RequestBody DeleteRewardRecordRequest request){
        return sjcService.deleteRewardRecord(request);
    }
}
