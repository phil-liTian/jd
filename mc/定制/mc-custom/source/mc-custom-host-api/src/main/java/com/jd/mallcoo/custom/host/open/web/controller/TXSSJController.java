package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.txssj.platauthreceiptResponse;
import com.jd.mallcoo.custom.core.service.custom.TXSSJService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("TXSSJ")
public class TXSSJController extends BaseController {
    @Autowired
    private TXSSJService txssjService;

    @PostMapping("platauthreceipt")
    public BizResult<platauthreceiptResponse.platauthreceiptData> platauthreceipt(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> txssjService.platauthreceipt(x), request);
    }
}
