package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.core.service.custom.CDGHService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-07-19
 * 成都光环
 */
@RestController
@RequestMapping(value = "CDGH")
public class CDGHController extends BaseContoller{
    @Autowired
    private CDGHService cdghService;
    /**
     * 开绑卡事件
     *
     * @return
     */
    @PostMapping(value = "/MQOpenOrBindingMallCard")
    @ApiOperation("开绑卡事件")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return cdghService.MQOpenOrBindingMallCard(request);
    }

    /**
     * 卡等级变更事件
     * @param request
     * @return
     */
    @PostMapping(value = "/MQGradeChange")
    @ApiOperation("卡等级变更事件")
    public BizResult MQGradeChange(@RequestBody MQGradeChangeModel request) {
        return cdghService.MQGradeChange(request);
    }

}
