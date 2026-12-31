package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.mp.service.audit.AuditRuleService;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.audit.AuditRuleRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.audit.GetAuditRuleInfoModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.audit.GetAuditRuleInfoRequest;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券模板审核 API 控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/AuditRule/")
@Tag(name = "券模板审核管理")
@Deprecated
public class AuditRuleController extends BaseController {

    @Autowired
    private AuditRuleService auditRuleService;

    /**
     * 券模板审核
     *
     * @param request 接口入参
     * @return 审核结果
     */
    @PostMapping("Audit")
    @Operation(summary = "券模板审核")
    @CheckPermission(PermissionList.CV_CONFIG_SHOP_RULE_AUDIT)
    public Result audit(@RequestBody AuditRuleRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return auditRuleService.audit(request, currentUser.getId(), currentUser.getName());
    }

    /**
     * 获取要审核的券模板相关信息
     *
     * @param request 接口入参
     * @return 券模板信息
     */
    @PostMapping("GetAuditRuleInfo")
    @Operation(summary = "获取要审核的券模板相关信息")
    @CheckPermission(PermissionList.CV_CONFIG_SHOP_RULE_AUDIT)
    public Result<GetAuditRuleInfoModel> getAuditRuleInfo(@RequestBody GetAuditRuleInfoRequest request) {
        return auditRuleService.getAuditRuleInfo(request);
    }
}
