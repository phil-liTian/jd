package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.core.service.custom.JLCFService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-05-07
 */
@RestController
@RequestMapping("JLCF")
public class JLCFController extends BaseContoller{


    @Autowired
    private JLCFService jlcfService;

    @PostMapping("GetShopInfoExt")
    public BizResult getShopInfoExt(@RequestBody BaseMallIDRequest request){
         return jlcfService.getShopInfoExt(request);
    }
}
