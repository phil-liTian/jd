package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.request.ghTicket.TicketConsumeRequest;
import com.jd.mallcoo.custom.core.service.custom.GHTicketService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/GHTicket")
@Api(tags = "重庆光环-票务预约ServiceAPI")
public class GHTicketOuterController extends  BaseContoller {
    @Autowired
    private GHTicketService ticketOuterService;

    @RequestMapping(value = "/Consume", method = RequestMethod.POST)
    @ApiOperation("订单核销通知")
    public BizResult ConsumeNotify(@RequestBody TicketConsumeRequest request) {
        return ticketOuterService.consumeNotify(request);
    }

}
