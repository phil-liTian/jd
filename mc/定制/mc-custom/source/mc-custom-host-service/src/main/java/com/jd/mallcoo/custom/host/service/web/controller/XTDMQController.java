package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.core.service.custom.XTDMQService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 航天科技-瑞安大会员MQ消息
 *
 * @author liuxiaoqing45
 * @date 2026-09-22
 */
@RestController
@Api(tags = "新天地-瑞安大会员MQ")
@RequestMapping("XTDMQ")
public class XTDMQController extends BaseContoller {
    @Autowired
    private XTDMQService xtdmqService;

    /**
     * 会员新注册（开绑卡事件）
     *
     * @param request
     * @return
     */
    @PostMapping("MQOpenOrBindingMallCard")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return xtdmqService.MQOpenOrBindingMallCard(request);
    }

    /**
     * 状态变更（冻结/解冻）
     *
     * @param request
     * @return
     */
    @PostMapping("MQMallCardChangeStatus")
    public BizResult MQMallCardChangeStatus(@RequestBody MQMallCardChangeStatusRequest request) {
        return xtdmqService.MQMallCardChangeStatus(request);
    }

    /**
     * 会员注销
     *
     * @param request
     * @return
     */
    @PostMapping("MQMallCardLogOff")
    public BizResult MQMallCardLogOff(@RequestBody MQMallCardLogOffRequest request) {
        return xtdmqService.MQMallCardLogOff(request);
    }

    /**
     * 修改手机号
     *
     * @param request
     * @return
     */
    @PostMapping("UserMobileChange")
    public BizResult UserMobileChange(@RequestBody UserMobileChangeRequest request) {
        return xtdmqService.UserMobileChange(request);
    }
}