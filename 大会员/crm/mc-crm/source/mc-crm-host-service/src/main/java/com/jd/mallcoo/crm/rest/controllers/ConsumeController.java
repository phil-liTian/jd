package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.request.consume.ConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.Consume2DTO;
import com.jd.mallcoo.crm.contract.response.dto.ConsumeDTO;
import com.jd.mallcoo.crm.contract.response.dto.GetMemberMemberPoolBonusHistoryDTO;
import com.jd.mallcoo.crm.contract.response.dto.ReturnConsumeDTO;
import com.jd.mallcoo.crm.service.ConsumeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;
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
     * 查询消费积分变更记录接口
     *
     * @param request
     * @return
     */
    @ApiOperation("查询消费积分变更记录接口")
    @PostMapping("/getMemberMemberPoolBonusHistoryList")
    public BizResult<List<GetMemberMemberPoolBonusHistoryDTO>> getMemberMemberPoolBonusHistoryList(@RequestBody @Validated GetMemberMemberPoolBonusHistoryRequest request) {
        return consumeService.getMemberMemberPoolBonusHistoryList(request);
    }

    /**
     * 消费接口
     *
     * @param request
     * @return
     */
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

    @PostMapping("/returnConsume")
    public BizResult<ReturnConsumeDTO> returnConsume(@Valid @RequestBody ReturnConsumeRequest request) {
        return consumeService.returnConsume(request);
    }

    /**
     * 查询一段时间内的消费记录
     *
     * @param request
     * @return
     */
    @PostMapping("/getConsumeList")
    public BizResult<List<Consume2DTO>> getConsumeList(@RequestBody @Validated ConsumeQueryRequest request) {
        return consumeService.getConsumeList(request);
    }

    @PostMapping("/consbonus/discard")
    @ApiOperation("消费积分作废")
    public BizResult consumeBonusDiscard(@RequestBody @Validated DiscardConsBonusHistoryRequest request) {
        return consumeService.consumeBonusDiscard(request);
    }
}
