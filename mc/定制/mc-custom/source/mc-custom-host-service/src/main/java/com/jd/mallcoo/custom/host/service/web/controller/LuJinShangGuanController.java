package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.service.custom.LuJinShangGuanService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/LJSG")
@Api(tags = "路劲商管接口")
public class LuJinShangGuanController extends BaseContoller {

    @Autowired
    private LuJinShangGuanService luJinShangGuanService;

    @PostMapping("/MQOpenCardNotify")
    public BizResult<Boolean> MQOpenCardNotify(@RequestBody MQOpenOrBindingMallCardModel request) {
        return getResult(()->luJinShangGuanService.openAndBindMallCard(request));

    }

}
