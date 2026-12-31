package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQMallCardLogOffRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.base.mq.UserMobileChangeRequest;
import com.jd.mallcoo.custom.core.service.custom.XAJRCService;
import com.jd.mallcoo.custom.core.service.custom.mq.MQNotifyService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

/**
 * 订阅队列处理类
 */
@RestController
@RequestMapping("MQNotify")
public class MQNotifyController extends BaseContoller {
    @Resource
    private MQNotifyService mqNotifyService;

    /**
     * 【13239】-东升-【对接会员开绑卡及注销事件接口】
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/DS/OpenOrBindingCard")
    public BizResult<String> DSOpenOrBindingCard(@RequestBody MQOpenOrBindingMallCardModel request) {
        return mqNotifyService.DSOpenOrBindingCard(request);
    }

    /**
     * 【13239】-东升-【对接会员开绑卡及注销事件接口】
     *
     * @param request
     * @return
     */
    @PostMapping("/DS/MallCardLogOff")
    public BizResult DSMallCardLogOff(@RequestBody MQMallCardLogOffRequest request) {
        return mqNotifyService.DSMallCardLogOff(request);
    }
}
