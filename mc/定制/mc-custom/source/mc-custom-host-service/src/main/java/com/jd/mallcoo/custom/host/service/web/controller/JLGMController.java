package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQUserLogin;
import com.jd.mallcoo.custom.core.service.custom.JLGMService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("JLGM")
public class JLGMController extends BaseContoller {
    @Autowired
    private JLGMService jlgmService;

    @PostMapping("UpdateVipOpenId")
    public BizResult<Boolean> UpdateVipOpenId(@RequestBody MQUserLogin request){
        return getResult(x->jlgmService.UpdateVipOpenId(x),request);
    }

}
