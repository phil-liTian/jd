package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQBindAndUnBindCarRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.core.service.custom.XAXDGService;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-08-18
 */
@RestController
@RequestMapping("/XAXDG")
@Api(tags = "西安熙地港")
public class XAXDGController extends BaseContoller{


    @Autowired
    private XAXDGService xaxdgService;
    /**
     * 绑定车牌和解绑车牌推送
     * @param request
     * @return
     */
    @PostMapping(value = "/MQ/MQBindAndUnBindCar")
    @ApiOperation("绑定车牌和解绑车牌推送")
    public ResultVO MQBindAndUnBindCar(@RequestBody MQBindAndUnBindCarRequest request){
        return xaxdgService.MQBindAndUnBindCar(request);
    }

    /**
     * 卡等级变更事件
     */
    @PostMapping(value = "/MQ/MQGradeChange")
    @ApiOperation("卡等级变更事件")
    public ResultVO MQGradeChange(@RequestBody MQGradeChangeModel request){
        return xaxdgService.MQGradeChange(request);
    }
}
