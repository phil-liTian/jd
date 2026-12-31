package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.request.steamerticket.SteamerTicketSyncRequest;
import com.jd.mallcoo.custom.core.service.custom.SteamerTicketService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("SteamerTicket")
public class SteamerTicketController extends BaseContoller{
    @Autowired
    SteamerTicketService steamerTicketService;

    @RequestMapping(value = "/VisitorSynchronization", method = RequestMethod.POST)
    @ApiOperation("船票客运系统同步")
    public BizResult<String> visitorSynchronization(@RequestBody SteamerTicketSyncRequest request) {
        return steamerTicketService.visitorSynchronization(request);
    }

}
