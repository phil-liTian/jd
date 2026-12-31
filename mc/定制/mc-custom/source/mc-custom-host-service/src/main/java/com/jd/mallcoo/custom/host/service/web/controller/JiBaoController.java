package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.IdRequestExtendsRequest;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.core.service.custom.JiBaoService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("JiBao")
public class JiBaoController extends  BaseContoller {
    @Autowired
    private JiBaoService jiBaoService;

    @PostMapping("ConsumeBonus")
    public BizResult<Boolean> ConsumeBonus(@RequestBody MQConsumeBonus request){
        return getResult(x->jiBaoService.ConsumeBonus(x),request);
    }

    @PostMapping("ConsumeBonusTojbzynps")
    public BizResult<Boolean> ConsumeBonusTojbzynps(@RequestBody MQConsumeBonus request){
        return getResult(x->jiBaoService.ConsumeBonusTojbzynps(x),request);
    }

    @PostMapping("payParkFee")
    public BizResult<Boolean> payParkFee(@RequestBody MQPayParkFeeRequest request){
        return getResult(x->jiBaoService.payParkFee(x),request);
    }

    @PostMapping("jibaoConfigChange")
    public BizResult<Boolean> jibaoConfigChange(@RequestBody IdRequestExtendsRequest request){
        return getResult(x->jiBaoService.jibaoConfigChange(x),request);
    }

    @PostMapping("MQOpenOrBindingMallCard")
    public BizResult<Boolean> MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardModel request){
        return getResult(x->jiBaoService.MQOpenOrBindingMallCard(x),request);
    }
    @PostMapping("mobileChange")
    public BizResult<Boolean> mobileChange(@RequestBody UserMobileChangeRequest request){
        return getResult(x->jiBaoService.mobileChange(x),request);
    }
    @PostMapping("UserLoginOff")
    public BizResult<Boolean> UserLoginOff(@RequestBody MQUserLoginOffRequest request){
        return getResult(x->jiBaoService.UserLoginOff(x),request);
    }

}
