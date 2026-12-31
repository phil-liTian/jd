package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.core.service.custom.HuaXiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-05-31
 */
@RestController
@RequestMapping("/HuaXi")
@Api(tags = "华熙集团")
public class HuaXiController extends BaseContoller{
    @Autowired
    private HuaXiService huaXiService;
    /**
     *开绑卡事件(变更业主卡等级)
     * @return
     */
    @RequestMapping(value = "/MQOpenOrBindingMallCard", method = RequestMethod.POST)
    @ApiOperation("开绑卡事件(变更业主卡等级)")
    public BizResult MQOpenOrBindingMallCard(@RequestBody  MQOpenOrBindingMallCardRequest request){
         return huaXiService.MQOpenOrBindingMallCard(request);
    }

}
