package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQPayParkFeeRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQTimeOutPayRequest;
import com.jd.mallcoo.custom.contract.base.QQAD_PushRequest;
import com.jd.mallcoo.custom.core.service.custom.ZhuoYueService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("ZhuoYue")
public class ZhuoYueController extends  BaseContoller {
    @Autowired
    private ZhuoYueService zhuoYueService;

    @PostMapping("payParkFee")
    public BizResult<Boolean> payParkFee(@RequestBody MQPayParkFeeRequest request){
        return getResult(x->zhuoYueService.payParkFee(x),request);
    }
    @PostMapping("timeOut_payParkFee")
    public BizResult<Boolean> payParkFee(@RequestBody MQTimeOutPayRequest request){
        return getResult(x->zhuoYueService.payParkFee(x),request);
    }
    @PostMapping("qqad_push")
    public BizResult<Boolean> qqad_push(@RequestBody QQAD_PushRequest request){
        return getResult(x->zhuoYueService.qqad_push(x),request);
    }
}
