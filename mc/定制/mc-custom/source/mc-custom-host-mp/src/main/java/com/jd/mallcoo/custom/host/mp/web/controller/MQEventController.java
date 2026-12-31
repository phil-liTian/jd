package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.comm.PageListResponse;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.EditEventConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.SearchAutoEventConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.SearchAutoEventConfigResponse;
import com.jd.mallcoo.custom.mpcore.service.comm.MQEventService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("MQEvent")
@Api(tags = "MQ事件配置")
public class MQEventController extends BaseController {
    @Autowired
    private MQEventService mqEventService;


    @ApiOperation("编辑配置")
    @RequestMapping(value = "/EditEventConfig", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.SANLITUN_Medal)
    public BizResult<Boolean> EditEventConfig(@RequestBody EditEventConfigRequest request) {
        return getResult(x -> mqEventService.EditEventConfig(x), request);
    }
    @ApiOperation("订阅取消订阅")
    @RequestMapping(value = "/SubscribeOrCancel", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.SANLITUN_Medal)
    public BizResult<Boolean> SubscribeOrCancel(@RequestBody EditEventConfigRequest request) {
        return getResult(x -> mqEventService.SubscribeOrCancel(x), request);
    }

    @ApiOperation("配置列表")
    @RequestMapping(value = "/SearchAutoEventConfig", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.SANLITUN_Medal)
    public BizResult<Pager<SearchAutoEventConfigResponse.AutoEventConfig>> SearchAutoEventConfig(@RequestBody SearchAutoEventConfigRequest request) {
        return getResult(x -> mqEventService.SearchAutoEventConfig(x), request);
    }



}
