package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.core.service.custom.ShenMuService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2023-08-11
 */
@RestController
@RequestMapping("/ShenMu")
@ApiOperation("神木")
public class ShenMuController extends  BaseContoller{

    @Autowired
    private ShenMuService shenMuService;



    /**
     *开绑卡事件(推送给神木，失败无需处理)
     * @return
     */
    @PostMapping("MQOpenOrBindingMallCard")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request){
        return shenMuService.MQOpenOrBindingMallCard(request);
    }
}
