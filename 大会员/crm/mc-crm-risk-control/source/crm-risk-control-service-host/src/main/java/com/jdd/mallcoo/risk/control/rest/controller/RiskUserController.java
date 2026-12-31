package com.jdd.mallcoo.risk.control.rest.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.contract.request.RiskUserAuditHistoryInsertRequest;
import com.jdd.mallcoo.crm.risk.control.contract.request.RiskUserRecordInsertRequest;
import com.jdd.mallcoo.crm.risk.control.service.RiskUserAuditHistoryService;
import com.jdd.mallcoo.crm.risk.control.service.RiskUserRecordService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@Api(tags = "异常用户")
@RestController
public class RiskUserController {

    @Autowired
    private RiskUserAuditHistoryService riskUserAuditHistoryService;

    @Autowired
    private RiskUserRecordService riskUserRecordService;

    @PostMapping("/riskuseraudithistory/insert")
    @ApiOperation("新增异常用户（进入待审核列表）")
    public BizResult insert(@RequestBody @Validated RiskUserAuditHistoryInsertRequest request) {
        riskUserAuditHistoryService.insert(request);
        return new BizResult();
    }

    @PostMapping("/riskuser/insert")
    @ApiOperation("新增异常用户")
    public BizResult insertRiskUserRecord(@RequestBody @Validated RiskUserRecordInsertRequest request) {
        riskUserRecordService.insert(request);
        return new BizResult();
    }
}
