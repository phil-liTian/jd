package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.core.service.custom.JYHService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-04-08
 */
@RestController
@Api(tags = "上海虹口今雨荟")
@RequestMapping("JYH")
public class JYHController extends BaseContoller{
    @Autowired
    private JYHService jyhService;
    /**
     * 消费积分推送
     * @param request
     * @return
     */
    @PostMapping("MQConsumeBonus")
    public BizResult MQConsumeBonus(@RequestBody MQConsumeBonusRequest request)
    {
        return jyhService.MQConsumeBonus(request);
    }
    /**
     * 退货退积分
     * @param request
     * @return
     */
    @PostMapping("MQReturnBonus")
    public  BizResult MQReturnBonus(@RequestBody MQReturnBonusHistoryRequest request)
    {
        return jyhService.MQReturnBonus(request);
    }

    /**
     * 开绑卡事件
     * @return
     */
    @PostMapping("MQOpenOrBindingMallCard")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request){
        return jyhService.MQOpenOrBindingMallCard(request);
    }

    /**
     * 完善资料
     *
     * @param request
     * @return
     */
    @PostMapping("MQPerfectUserInfo")
    public BizResult MQPerfectUserInfo(@RequestBody MQPerfectUserInfoRequest request) {
        return jyhService.MQPerfectUserInfo(request);
    }

    /**
     * 等级变更事件
     *
     * @param request
     * @return
     */
    @PostMapping("MQGradeChange")
    public BizResult MQGradeChange(@RequestBody MQGradeChangeRequest request) {
        return jyhService.MQGradeChange(request);
    }

    /**
     *状态变更
     * @param request
     * @return
     */
    @PostMapping("MQMallCardChangeStatus")
    public BizResult MQMallCardChangeStatus(@RequestBody MQMallCardChangeStatusRequest request){
        return jyhService.MQMallCardChangeStatus(request);
    }

    /**
     * 会员注销
     * @param request
     * @return
     */
    @PostMapping("MQMallCardLogOff")
    public BizResult MQMallCardLogOff(@RequestBody MQMallCardLogOffRequest request){
        return jyhService.MQMallCardLogOff(request);
    }
}
