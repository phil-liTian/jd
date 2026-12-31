package com.jd.mallcoo.crm.web.controllers;

import com.jd.mallcoo.crm.contract.request.ConsumeActivityBonusOtherConditionRequest;
import com.jd.mallcoo.crm.contract.request.DiscardConsForOpenRequest;
import com.jd.mallcoo.crm.contract.request.ReturnConsumeForOpenRequest;
import com.jd.mallcoo.crm.contract.request.consume.ConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.ConsumeActivityBonusOtherConditionDTO;
import com.jd.mallcoo.crm.contract.response.dto.ConsumeDTO;
import com.jd.mallcoo.crm.contract.response.dto.ReturnConsumeDTO;
import com.jd.mallcoo.crm.service.ConsumeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.micrometer.core.annotation.Timed;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author zzc
 */

@RestController
@RequestMapping
@Api(tags = "消费")
public class ConsumeController {
    @Autowired
    ConsumeService consumeService;

    /**
     * 消费积分预计算接口
     *
     * @param request
     * @return
     */
    @ApiOperation("消费积分预计算")
    @PostMapping("/ConsumeBonusCheck")
    public BizResult<ConsumeDTO> consumeBonusCheck(@RequestBody ConsumeRequest request) {
        return consumeService.consumeBonusCheck(request);
    }

    /**
     * 消费接口
     *
     * @param request
     * @return
     */
    @Timed(value = "consume", longTask = true)
    @ApiOperation("消费接口")
    @PostMapping("/consume")
    public BizResult<ConsumeDTO> consume(@RequestBody ConsumeRequest request) {
        return consumeService.consume(request);
    }

    /**
     * 消费退积分接口（提供给开放平台）
     *
     * @param request
     * @return
     */
    @ApiOperation("消费退积分接口 提供给开放平台")
    @PostMapping("/returnConsumeForOpen")
    public BizResult<ReturnConsumeDTO> returnConsumeForOpen(@RequestBody ReturnConsumeForOpenRequest request) {
        return consumeService.returnConsumeForOpen(request);
    }

    /**
     * 消费积分作废接口（提供给开放平台）
     *
     * @param request
     * @return
     */
    @ApiOperation("消费积分作废接口 提供给开放平台")
    @PostMapping("/consumeBonusDiscardForOpen")
    public BizResult consumeBonusDiscardForOpen(@RequestBody DiscardConsForOpenRequest request) {
        return consumeService.consumeBonusDiscardForOpen(request);
    }

    /**
     * 获取消费活动积分的其他条件集合
     *
     * @param request
     * @return
     */
    @ApiOperation("获取消费活动积分的其他条件集合")
    @PostMapping("/GetConsumeActivityBonusOtherCondition")
    public BizResult<List<ConsumeActivityBonusOtherConditionDTO>> GetConsumeActivityBonusOtherCondition(@RequestBody ConsumeActivityBonusOtherConditionRequest request) {
        return consumeService.getConsumeActivityBonusOtherCondition(request);
    }
}
