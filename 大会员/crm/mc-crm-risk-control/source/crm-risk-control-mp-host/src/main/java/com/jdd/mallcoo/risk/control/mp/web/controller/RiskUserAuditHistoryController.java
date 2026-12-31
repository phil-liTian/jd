package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskBonusService;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskUserAuditHistoryService;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.common.annotations.Desensitized;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserAuditHistoryPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserAuditRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserAuditHistoryDTO;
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
 * @date 2020-12-03
 */
@Api(tags = "异常用户审核")
@RestController
public class RiskUserAuditHistoryController {

    @Autowired
    private RiskUserAuditHistoryService riskUserAuditHistoryService;

    @Autowired
    private RiskBonusService riskBonusService;

    @PostMapping("/riskuseraudithistory/page")
    @ApiOperation("分页查询异常用户审核")
    @CheckPermission(Permission.RISK_USER_AUDIT_LIST)
    @Desensitized
    public BizResult<Page<RiskUserAuditHistoryDTO>> getPage(@RequestBody @Validated RiskUserAuditHistoryPageRequest request) {
        return new BizResult<>(riskUserAuditHistoryService.getPage(request));
    }

    @PostMapping("/riskuseraudithistory/audit")
    @ApiOperation("异常用户审核")
    @CheckPermission(Permission.RISK_USER_AUDIT)
//    @StopDuplicateSubmitAop(prefix = "RiskUserAudit", keys = {"id", "processResult"})
    public BizResult audit(@RequestBody @Validated RiskUserAuditRequest request) {
        riskUserAuditHistoryService.audit(request.getId(), request.getProcessResult(), request.getProcessRemark(), request.getRuleIds(), request.getStartTime(), request.getEndTime(), request.getAuditType());
        return new BizResult();
    }

    @GetMapping("/riskuseraudithistory/count")
    @ApiOperation("异常用户待审核数量")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = false),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    @CheckPermission
    public BizResult<Long> getAuditCount(@RequestParam(required = false) Long groupId, Long projectId) {
        long totalCount = riskUserAuditHistoryService.getAuditCount(groupId, projectId);
        return new BizResult<>(totalCount);
    }

    @GetMapping("/riskbonusaudit/count")
    @ApiOperation("异常积分待审核数量")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = false),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    @CheckPermission
    public BizResult<Long> getRiskBonusAuditCount(@RequestParam(required = false) Long groupId, Long projectId) {
        return new BizResult<>(riskBonusService.getRiskBonusAuditCount(groupId, projectId));
    }
}
