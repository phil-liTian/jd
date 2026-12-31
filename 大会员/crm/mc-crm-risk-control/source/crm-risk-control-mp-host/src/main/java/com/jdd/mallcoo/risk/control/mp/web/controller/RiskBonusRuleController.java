package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskBonusRuleService;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRuleInsertRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRulePageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRuleUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBonusRuleWrapperDTO;
import com.jdd.mallcoo.risk.control.mp.web.core.Permission;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Api(tags = "异常积分规则")
@RestController
public class RiskBonusRuleController {

    @Autowired
    private RiskBonusRuleService riskBonusRuleService;

    @GetMapping("/riskbonusrule/get")
    @ApiOperation("查询异常积分规则")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "id", value = "异常积分规则ID", required = true)
    })
    @CheckPermission(Permission.RISK_RULE_MANAGE)
    public BizResult<RiskBonusRuleWrapperDTO> getRiskBonusRule(@RequestParam Long id) {
        return new BizResult<>(riskBonusRuleService.getById(id));
    }

    @PostMapping("/riskbonusrule/page")
    @ApiOperation("分页查询异常积分规则")
    @CheckPermission(Permission.RISK_RULE_MANAGE)
    public BizResult<Page<RiskBonusRuleWrapperDTO>> getRiskBonusRules(@RequestBody @Validated RiskBonusRulePageRequest request) {
        return new BizResult<>(riskBonusRuleService.getRiskBonusRules(request));
    }

    @PostMapping("/riskbonusrule/insert")
    @ApiOperation("新增异常积分规则")
    @CheckPermission(Permission.RISK_BONUS_RULE_EDIT)
    public BizResult insertRiskBonusRule(@RequestBody @Validated RiskBonusRuleInsertRequest request) {
        riskBonusRuleService.insertRiskBonusRule(request);
        return new BizResult();
    }

    @PostMapping("/riskbonusrule/update")
    @ApiOperation("更新异常积分规则")
    @CheckPermission(Permission.RISK_BONUS_RULE_EDIT)
    public BizResult updateRiskBonusRule(@RequestBody @Validated RiskBonusRuleUpdateRequest request) {
        riskBonusRuleService.updateRiskBonusRule(request);
        return new BizResult();
    }

    @GetMapping("/riskbonusrule/enable")
    @ApiOperation("启用异常积分规则")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "id", value = "异常积分规则id", required = true)
    })
    @CheckPermission(Permission.RISK_BONUS_RULE_EDIT)
    public BizResult enableRiskBonusRule(@RequestParam Long id) {
        riskBonusRuleService.updateBizStatus(id, BizStatusEnum.NORMAL);
        return new BizResult();
    }

    @GetMapping("/riskbonusrule/diable")
    @ApiOperation("禁用异常积分规则")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "id", value = "异常积分规则id", required = true)
    })
    @CheckPermission(Permission.RISK_BONUS_RULE_EDIT)
    public BizResult disableRiskBonusRule(@RequestParam Long id) {
        riskBonusRuleService.updateBizStatus(id, BizStatusEnum.FREEZED);
        return new BizResult();
    }

    @GetMapping("/riskbonusrule/delete")
    @ApiOperation("删除异常积分规则")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "id", value = "异常积分规则id", required = true)
    })
    @CheckPermission(Permission.RISK_BONUS_RULE_DELETE)
    public BizResult deleteRiskBonusRule(@RequestParam Long id) {
        riskBonusRuleService.updateBizStatus(id, BizStatusEnum.DELETED);
        return new BizResult();
    }
}
