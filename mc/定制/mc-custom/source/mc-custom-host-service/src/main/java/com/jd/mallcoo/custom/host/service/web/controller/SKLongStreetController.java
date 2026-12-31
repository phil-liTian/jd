package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.sklongstreet.SKMQReturnBonusHistory;
import com.jd.mallcoo.custom.contract.dto.sklongstreet.SkLongMQConsume;
import com.jd.mallcoo.custom.core.service.custom.SKLongStreetService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("SKLongStreet")
public class SKLongStreetController extends BaseContoller {
    @Autowired
    SKLongStreetService skLongStreetService;

    @PostMapping("ConsumeBonus")
    public BizResult<Boolean> ConsumeBonus(@RequestBody SkLongMQConsume request){
        return getResult(x->skLongStreetService.ConsumeBonus(x),request);
    }
    @PostMapping("ReturnConsumeForOpen")
    public BizResult<Boolean> ReturnConsumeForOpen(@RequestBody SKMQReturnBonusHistory request){
        return getResult(x->skLongStreetService.ReturnConsumeForOpen(x),request);
    }
    @PostMapping("refreshStatus")
    public BizResult<Boolean> refreshStatus(){
        return getResult(()->skLongStreetService.refreshStatus());
    }



}
