package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.core.service.custom.EMeiXianXiaService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-07-16
 */
@RestController
@ApiOperation("峨眉仙侠云集12873")
@RequestMapping("EMeiXianXia")
public class EMeiXianXiaController extends BaseContoller{
    @Autowired
    private EMeiXianXiaService eMeiXianXiaService;
    /**
     * 开绑卡事件
     *
     * @return
     */
    @RequestMapping(value = "/MQOpenOrBindingMallCard", method = RequestMethod.POST)
    @ApiOperation("开绑卡事件推送")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return eMeiXianXiaService.MQOpenOrBindingMallCard(request);
    }
}
