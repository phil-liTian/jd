package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.dto.huaxi.IsOwnerRequest;
import com.jd.mallcoo.custom.contract.dto.huaxi.IsOwnerResponse;
import com.jd.mallcoo.custom.core.service.custom.CDGHService;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-07-18
 * 成都光环
 */
@RestController
@RequestMapping(value = "CDGH")
public class CDGHController  extends BaseController{
    @Autowired
    private CDGHService cdghService;

    /**
     * 是否是业主
     * @param request
     * @return
     */
    @PostMapping(value = "/isOwner")
    @ApiOperation("判断是否是业主")
    public IsOwnerResponse isOwner(@RequestBody IsOwnerRequest request) {
        return cdghService.isOwner(request);
    }
}
