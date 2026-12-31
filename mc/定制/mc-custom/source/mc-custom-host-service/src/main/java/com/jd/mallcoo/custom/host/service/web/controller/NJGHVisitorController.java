package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.njgh.VerifyTicketResponse;
import com.jd.mallcoo.custom.contract.request.njgh.VerifyTicketRequest;
import com.jd.mallcoo.custom.core.service.custom.NJGHOrderService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 南京光环来宾楼 - 游客端对外接口（门票核销）
 *
 * @author liuxiaoqing45
 */
@Api(tags = "南京光环来宾楼-游客端对外接口")
@RestController
@RequestMapping("/NJGHVisitor")
public class NJGHVisitorController extends BaseContoller {

    @Autowired
    private NJGHOrderService njghOrderService;

    @PostMapping(value = "/VerifyTicket")
    @ApiOperation("门票核销")
    public BizResult<VerifyTicketResponse> verifyTicket(@RequestBody VerifyTicketRequest request) {
        return getResult(x -> njghOrderService.verifyTicket(x), request);
    }
}