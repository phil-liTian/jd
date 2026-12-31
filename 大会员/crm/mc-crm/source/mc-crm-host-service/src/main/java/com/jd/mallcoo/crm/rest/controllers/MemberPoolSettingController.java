package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.request.GetFiscalYearTimeRequest;
import com.jd.mallcoo.crm.contract.request.RegisterRequest;
import com.jd.mallcoo.crm.contract.response.dto.GetFiscalYearTimeDTO;
import com.jd.mallcoo.crm.contract.response.dto.MemberDTO;
import com.jd.mallcoo.crm.service.MemberPoolSettingService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping
@Api(tags = "会员池设置api")
public class MemberPoolSettingController {
    @Autowired
    private MemberPoolSettingService memberPoolSettingService;

    @ApiOperation("返回本财年计算时间接口")
    @PostMapping("/getFiscalYearTime")
    public BizResult<GetFiscalYearTimeDTO> getFiscalYearTime(@RequestBody @Validated GetFiscalYearTimeRequest request) {
        return memberPoolSettingService.getFiscalYearTime(request);
    }
}
