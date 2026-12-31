package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.cddyc.CDDYCPostReturnSaleToMQTaskModel;
import com.jd.mallcoo.custom.contract.dto.cddyc.CDDYCPostSaleToMQTaskModel;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.service.custom.CDDYCService;
import com.jd.mallcoo.custom.core.service.custom.ChengDuDaYueChengService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping(value = "CDDYC")
public class ChengDuDaYueChengController extends BaseContoller {
    @Autowired
    private ChengDuDaYueChengService chengDuDaYueChengService;

    @Autowired
    private CDDYCService cddycService;

    @PostMapping("MQOpenCardNotify")
    public BizResult<Boolean> CreateMemberNotify(@RequestBody MQOpenOrBindingMallCardModel request) {
        return getResult(() -> chengDuDaYueChengService.openAndBindMallCard(request));

    }

    @PostMapping("onlineRetailersBy")
    public BizResult<Boolean> onlineRetailersBy(@RequestBody CDDYCPostSaleToMQTaskModel request) {
        return getResult(() -> cddycService.onlineRetailersBy(request));
    }
    @PostMapping("onlineRetailersRet")
    public BizResult<Boolean> onlineRetailersRet(@RequestBody CDDYCPostReturnSaleToMQTaskModel request) {
        return getResult(() -> cddycService.onlineRetailersRet(request));
    }
}
