package com.jd.mallcoo.crm.web.controllers;

import com.jd.mallcoo.crm.contract.request.BonusOrderUserBackrollRequest;
import com.jd.mallcoo.crm.contract.request.UserExpiredBasicsActivityBounsRequest;
import com.jd.mallcoo.crm.contract.response.dto.UserExpiredBasicsActivityBounsDTO;
import com.jd.mallcoo.crm.contract.response.dto.UserSimple2DTO;
import com.jd.mallcoo.crm.service.BonusPoolSettingService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.micrometer.core.annotation.Timed;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping
@Api(tags = "积分池设置")
public class BonusPoolSettingController {
    @Autowired
    private BonusPoolSettingService bonusPoolSettingService;

    @Timed(value = "insertbonusorderuserbackroll", longTask = true)
    @ApiOperation("添加用户重算")
    @PostMapping("/insertbonusorderuserbackroll")
    public BizResult insertBonusOrderUserBackroll(@RequestBody BonusOrderUserBackrollRequest request) {
        return bonusPoolSettingService.InsertBonusOrderUserBackroll(request.getProjectId(), request.getMobiles());
    }

    @GetMapping("/insertbonusorderinspect")
    @ApiOperation("积分订单化自动化检测")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "bonusPoolId", value = "积分池ID", required = true)
    })
    public BizResult getUserSimple(@RequestParam Long bonusPoolId) {
        BizResult userSimple = bonusPoolSettingService.InsertBonusOrderInspect(bonusPoolId);
        return userSimple;
    }
}
