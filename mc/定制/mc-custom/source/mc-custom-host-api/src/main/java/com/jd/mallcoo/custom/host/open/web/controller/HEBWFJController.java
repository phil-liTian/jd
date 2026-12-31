package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.hebwfj.UpgradeResponse;
import com.jd.mallcoo.custom.core.service.custom.HEBWFJService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@ApiOperation("哈尔滨王府井")
@RequestMapping("HEBWFJ")
public class HEBWFJController extends BaseController  {
    @Autowired
    private HEBWFJService hebwfjService;

    @PostMapping("getupgrade")
    public BizResult<UpgradeResponse> getupgrade(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> hebwfjService.getupgrade(x), request);
    }
}
