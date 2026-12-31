package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.dto.shenmu.ShenMuUserByUserTokenDto;
import com.jd.mallcoo.custom.contract.request.shenmu.ShenMuUserByUserTokenRequest;
import com.jd.mallcoo.custom.core.service.custom.ShenMuService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2023-08-11
 */
@RestController
@ApiOperation("神木")
@RequestMapping("ShenMu")
public class ShenMuController extends  BaseController{

    @Autowired
    private ShenMuService shenMuService;

    /**
     * 根据token获取神木用户
     * @return
     */
    @PostMapping("GetShenMuUserByUserToken")
    public BizResult<ShenMuUserByUserTokenDto> getShenMuUserByUserToken(@RequestBody  ShenMuUserByUserTokenRequest request) {
         return  shenMuService.getShenMuUserByUserToken(request);
    }
}
