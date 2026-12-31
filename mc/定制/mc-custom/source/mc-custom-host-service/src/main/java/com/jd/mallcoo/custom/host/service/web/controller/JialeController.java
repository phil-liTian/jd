package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.service.custom.JialeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("Jiale")
public class JialeController extends  BaseContoller{
    @Autowired
    private JialeService jialeService;

    @PostMapping("MQOpenOrBindingMallCard")
    public BizResult<Boolean> MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardModel request){
        return getResult(x->jialeService.MQOpenOrBindingMallCard(x),request);
    }
}
