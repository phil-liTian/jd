package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.*;
import com.jd.mallcoo.custom.core.service.custom.ShopExcitationService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@Api(tags = "商户激励系统")
@RequestMapping("ShopExcitation")
public class ShopExcitationController {

    @Autowired
    private ShopExcitationService shopExcitationService;


    @RequestMapping(value = "/initSHJL", method = RequestMethod.POST)
    @ApiOperation("商户激励系统数据更新服务")
    public Boolean initSHJL() {
        return shopExcitationService.initSHJL();
    }

    @RequestMapping(value = "/openAndBindMallCard", method = RequestMethod.POST)
    @ApiOperation("会员开绑卡事件")
    public Boolean openAndBindMallCard(@RequestBody MQOpenOrBindingMallCardModel requst) {
        return shopExcitationService.openAndBindMallCard(requst);
    }
    @RequestMapping(value = "/registeruser", method = RequestMethod.POST)
    @ApiOperation("用户注册事件")
    public Boolean openAndBindMallCard(@RequestBody RegisteruserRequest requst) {
        return shopExcitationService.registeruser(requst);
    }

    @RequestMapping(value = "/consumeBonus", method = RequestMethod.POST)
    @ApiOperation("消费积分事件")
    public Boolean consumeBonus(@RequestBody MQConsumeBonus requst) {
        return shopExcitationService.consumeBonus(requst);
    }

    @RequestMapping(value = "/onlineRetailersBy", method = RequestMethod.POST)
    @ApiOperation("电商购买商品事件")
    public Boolean onlineRetailersBy(@RequestBody PostSaleToMQTaskModel requst) {
        return shopExcitationService.onlineRetailersBy(requst);
    }
    @RequestMapping(value = "/onlineRetailersRet", method = RequestMethod.POST)
    @ApiOperation("电商退货事件")
    public Boolean onlineRetailersRet(@RequestBody PostReturnSaleToMQTaskModel requst) {
        return shopExcitationService.onlineRetailersRet(requst);
    }


}
