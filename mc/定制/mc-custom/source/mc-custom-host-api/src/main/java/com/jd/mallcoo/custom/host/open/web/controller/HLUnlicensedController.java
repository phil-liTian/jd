package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.request.unlicensed.EntryRequest;
import com.jd.mallcoo.custom.contract.response.unlicensed.EntryResponse;
import com.jd.mallcoo.custom.core.service.unlicensed.EntryService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;

/**
 * 无牌车入场管理Controller
 * 
 * @author mallcoo
 */
@RestController
@RequestMapping("/unlicensed")
@Api(tags = "无牌车入场管理")
public class HLUnlicensedController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(HLUnlicensedController.class);

    @Autowired
    private EntryService entryService;

    /**
     * 扫码入场
     * 1.22
     * 
     * @param request 入场请求
     * @return 入场响应
     */
    @ApiOperation("扫码入场")
    @RequestMapping(value = "/entry/scan", method = RequestMethod.POST)
    public BizResult<Boolean> scanEntry(@RequestBody @Valid EntryRequest request) {
        logger.info("扫码入场, ChannelId={}, OpenId={}", request.getChannelId(), request.getOpenId());
        return entryService.scanEntry(request);
    }

    /**
     * 入场结果查询
     * 1.4
     * 
     * @return 车辆信息
     */
    @ApiOperation("入场结果查询")
    @RequestMapping(value = "/entry/result", method = RequestMethod.POST)
    public BizResult<EntryResponse> queryEntryResult(@RequestBody @Valid EntryRequest request) {
        logger.info("查询入场结果, openId={}", request.getOpenId());
        EntryResponse vehicle = entryService.queryEntryResult(request);
        return new BizResult<>(vehicle);
    }

    @ApiOperation("扫码出场")
    @RequestMapping(value = "/leave/scan", method = RequestMethod.POST)
    public BizResult<EntryResponse> scanLeave(@RequestBody @Valid EntryRequest request) {
        logger.info("扫码出场, ChannelId={}, OpenId={}", request.getChannelId(), request.getOpenId());

        return entryService.scanLeave(request);
    }

}