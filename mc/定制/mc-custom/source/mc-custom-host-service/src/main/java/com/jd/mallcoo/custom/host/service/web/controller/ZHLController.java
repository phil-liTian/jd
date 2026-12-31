package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.core.service.custom.ZHLService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 中旅集团内部服务接口
 *
 * @author liuxiaoqing45
 * @date 2026-07-27
 */
@RestController
@Api(tags = "中旅集团")
@RequestMapping("ZHL")
public class ZHLController extends BaseContoller {

    @Autowired
    private ZHLService zhlService;

    /**
     * 积分变更事件
     *
     * @param request
     * @return
     */
    @PostMapping("MQBonusChange")
    public BizResult MQBonusChange(@RequestBody MQBonusChangeModel request) {
        return zhlService.MQBonusChange(request);
    }

    /**
     * 消费积分推送
     *
     * @param request
     * @return
     */
    @PostMapping("MQConsumeBonus")
    public BizResult MQConsumeBonus(@RequestBody MQConsumeBonusRequest request) {
        return zhlService.MQConsumeBonus(request);
    }

    /**
     * 退货退积分
     *
     * @param request
     * @return
     */
    @PostMapping("MQReturnBonus")
    public BizResult MQReturnBonus(@RequestBody MQReturnBonusHistoryRequest request) {
        return zhlService.MQReturnBonus(request);
    }

    /**
     * 开绑卡事件
     *
     * @param request
     * @return
     */
    @PostMapping("MQOpenOrBindingMallCard")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return zhlService.MQOpenOrBindingMallCard(request);
    }

    /**
     * 等级变更事件
     *
     * @param request
     * @return
     */
    @PostMapping("MQGradeChange")
    public BizResult MQGradeChange(@RequestBody MQGradeChangeRequest request) {
        return zhlService.MQGradeChange(request);
    }

    /**
     * 状态变更
     *
     * @param request
     * @return
     */
    @PostMapping("MQMallCardChangeStatus")
    public BizResult MQMallCardChangeStatus(@RequestBody MQMallCardChangeStatusRequest request) {
        return zhlService.MQMallCardChangeStatus(request);
    }

    /**
     * 会员注销
     *
     * @param request
     * @return
     */
    @PostMapping("MQMallCardLogOff")
    public BizResult MQMallCardLogOff(@RequestBody MQMallCardLogOffRequest request) {
        return zhlService.MQMallCardLogOff(request);
    }
}