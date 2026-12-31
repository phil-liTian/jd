package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.shopexcitation.PostReturnSaleToMQTaskModel;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.PostSaleToMQTaskModel;
import com.jd.mallcoo.custom.core.service.jobservice.RHYSDJobService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("RHYSD")
public class RHYSDController extends BaseContoller {

    @Autowired
    private RHYSDJobService rhysdJobService;

    @PostMapping("onlineRetailersBy")
    public Boolean onlineRetailersBy(@RequestBody PostSaleToMQTaskModel requst) {
        return rhysdJobService.onlineRetailersBy(requst);
    }

    @PostMapping("onlineRetailersRet")
    public Boolean onlineRetailersRet(@RequestBody PostReturnSaleToMQTaskModel requst) {
        return rhysdJobService.onlineRetailersRet(requst);
    }
}
