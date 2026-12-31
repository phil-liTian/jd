package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskSettingService;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskSettingInsertOrUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskSettingDTO;
import com.jdd.mallcoo.risk.control.mp.web.core.Permission;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

/**
 * 包含风控基础设置，异常积分规则设置
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Api(tags = "风控设置")
@RestController
public class RiskSettingController {

    @Autowired
    private RiskSettingService riskSettingService;

    @GetMapping("/risksetting/get")
    @ApiOperation("查询风控基础设置")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团ID", required = false),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目ID", required = false),
    })
    @CheckPermission(Permission.RISK_RULE_MANAGE)
    public BizResult<RiskSettingDTO> getRiskSetting(@RequestParam(required = false) Long groupId, Long projectId) {
        return new BizResult<>(riskSettingService.getByGroupIdProjectId(groupId, projectId));
    }

    @PostMapping("/risksetting/insertorupdate")
    @ApiOperation("新增或更新风控基础设置")
    @CheckPermission(Permission.RISK_RULE_BASE_SETTING_EDIT)
    public BizResult insertOrUpdateRiskSetting(@RequestBody @Validated RiskSettingInsertOrUpdateRequest request) {
        riskSettingService.insertOrUpdateRiskSetting(request);
        return new BizResult();
    }
}
