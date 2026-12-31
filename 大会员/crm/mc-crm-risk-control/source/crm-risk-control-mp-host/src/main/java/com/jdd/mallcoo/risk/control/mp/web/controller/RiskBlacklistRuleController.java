package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.service.CommonService;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskBlacklistRuleService;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskBonusRuleService;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.mp.contract.request.*;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBlacklistRuleDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBlacklistRulePageDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBonusRuleWrapperDTO;
import com.jdd.mallcoo.risk.control.mp.web.core.Permission;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;

/**
 *
 */
@Api(tags = "黑名单子规则")
@RestController
public class RiskBlacklistRuleController {
    @Autowired
    private RiskBlacklistRuleService riskBlacklistRuleService;

    @PostMapping("/riskblacklistrule/page")
    @ApiOperation("分页查询黑名单子规则")
    @CheckPermission(Permission.RISK_BLACKLIST_RULE_LIST)
    public BizResult<Page<RiskBlacklistRulePageDTO>> getRiskBonusRules(@RequestBody @Validated RiskBlacklistRulePageRequest request) {
        return new BizResult<>(riskBlacklistRuleService.getRiskBonusRules(request));
    }

    @PostMapping("/riskblacklistrule/list")
    @ApiOperation("查询黑名单子规则List")
    //@CheckPermission(Permission.RISK_BLACKLIST_RULE_LIST)
    public BizResult<List<RiskBlacklistRulePageDTO>> getRiskBonusRules(@RequestBody @Validated RiskBlacklistRuleListRequest request) {
        return new BizResult<>(riskBlacklistRuleService.getRiskBlacklistRuleList(request));
    }

    /**
     * 保存消费积分上限规则
     *
     * @param request
     * @return
     */
    @PostMapping("/riskblacklistrule/save")
    @ApiOperation("保存黑名单子规则")
    @CheckPermission(Permission.RISK_BLACKLIST_RULE_EDIT)
    public BizResult saveRiskBlacklistRule(@RequestBody @Validated RiskBlacklistRuleSaveRequest request) {
        riskBlacklistRuleService.saveRiskBlacklistRule(request);
        return new BizResult();
    }

    /**
     * 查询异常积分规则
     *
     * @param request
     * @return
     */
    @PostMapping("/riskblacklistrule/get")
    @ApiOperation("查询黑名单子规则")
    @CheckPermission(Permission.RISK_BLACKLIST_RULE_LIST)
    public BizResult<RiskBlacklistRuleDTO> getRiskBlacklistRule(@RequestBody @Validated RiskBlacklistRuleRequest request) {
        return new BizResult<>(riskBlacklistRuleService.getRiskBlacklistRule(request.getRuleId()));
    }


    /**
     * 删除指定消费积分规则
     *
     * @param request
     * @return
     */
    @PostMapping("/riskblacklistrule/delete")
    @ApiOperation("删除指定黑名单子规则")
    @CheckPermission(Permission.RISK_BLACKLIST_RULE_EDIT)
    public BizResult deleteRiskBlacklistRule(@RequestBody @Validated RiskBlacklistRuleRequest request) {
        riskBlacklistRuleService.changeBizStatus(request.getRuleId(), BizStatusEnum.DELETED);
        return new BizResult();
    }

    /**
     * 启用 指定消费积分规则
     *
     * @param reuqest
     * @return
     */
    @PostMapping("/riskblacklistrule/enable")
    @ApiOperation("启用 指定黑名单子规则")
    @CheckPermission(Permission.RISK_BLACKLIST_RULE_EDIT)
    public BizResult enableRiskBlacklistRule(@RequestBody @Validated RiskBlacklistRuleRequest reuqest) {
        riskBlacklistRuleService.changeBizStatus(reuqest.getRuleId(), BizStatusEnum.NORMAL);
        return new BizResult();
    }

    /**
     * 禁用 指定消费积分上限规则
     *
     * @param reuqest
     * @return
     */
    @PostMapping("/riskblacklistrule/disable")
    @ApiOperation("禁用 指定黑名单子规则")
    @CheckPermission(Permission.RISK_BLACKLIST_RULE_EDIT)
    public BizResult disableRiskBlacklistRule(@RequestBody @Validated RiskBlacklistRuleRequest reuqest) {
        riskBlacklistRuleService.changeBizStatus(reuqest.getRuleId(), BizStatusEnum.FREEZED);
        return new BizResult();
    }
}
