package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.request.zhgjt.AddFuelConsumptionRecordRequest;
import com.jd.mallcoo.custom.contract.request.zhgjt.AddRechargeRecordRequest;
import com.jd.mallcoo.custom.core.service.custom.ZHGJTService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/ZHGJT")
@Api(tags = "珠光集团")
public class ZHGJTController extends BaseContoller {
    @Autowired
    private ZHGJTService zhgjtService;

    @RequestMapping(value = "/saveFuelConsumptionRecord", method = RequestMethod.POST)
    @ApiOperation("新增消费记录")
    public BizResult addFuelConsumptionRecord(@RequestBody AddFuelConsumptionRecordRequest request) {
        return zhgjtService.addFuelConsumptionRecord(request);
    }

    @RequestMapping(value = "/saveRechargeRecord", method = RequestMethod.POST)
    @ApiOperation("新增充值记录")
    public BizResult addRechargeRecord(@RequestBody AddRechargeRecordRequest request) {
        return zhgjtService.addRechargeRecord(request);
    }
}