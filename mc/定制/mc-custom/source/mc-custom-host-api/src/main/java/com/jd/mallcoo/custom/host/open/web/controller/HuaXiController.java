package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.dto.huaxi.IsOwnerRequest;
import com.jd.mallcoo.custom.contract.dto.huaxi.IsOwnerResponse;
import com.jd.mallcoo.custom.core.service.custom.HuaXiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/HuaXi")
public class HuaXiController extends BaseController {
    @Autowired
    private HuaXiService huaXiService;

    /**
     * 是否为业主
     *
     * @return
     */
    @PostMapping("/isOwner")
    public BizResult<IsOwnerResponse> isOwner(@RequestBody IsOwnerRequest request) {
        return getResult(x -> huaXiService.isOwner(x), request);
    }
}
