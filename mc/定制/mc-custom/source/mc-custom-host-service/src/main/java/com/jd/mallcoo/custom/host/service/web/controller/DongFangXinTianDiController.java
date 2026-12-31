package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCancelNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCouponRequest;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.xingheCZK.*;
import com.jd.mallcoo.custom.contract.response.xingheCZK.*;
import com.jd.mallcoo.custom.core.service.custom.DFXTDInviteService;
import com.jd.mallcoo.custom.core.service.custom.XingHeCZKService;
import com.jd.mallcoo.custom.core.service.custom.XingHeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/DFXTD")
@Api(tags = "东方新天地服务接口")
public class DongFangXinTianDiController extends BaseContoller{
    @Autowired
    private DFXTDInviteService inviteService;

    //定时功能 邀新订单 奖励发放任务
    @PostMapping(value = "/RecordRewardSendJob")
    @ApiOperation("奖励发放定时任务")
    @IgnoreResponseBodyAdvice
    public ResultVO<Boolean> RecordRewardSendJob() {
        return inviteService.recordRewardSendJob();
    }


}
