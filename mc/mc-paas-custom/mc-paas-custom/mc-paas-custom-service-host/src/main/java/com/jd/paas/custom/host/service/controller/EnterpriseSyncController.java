package com.jd.paas.custom.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseArchiveSyncRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseBlackQueryRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseEmployeeRelationQueryRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseEmployeeRelationSyncRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseLevelUpdateRequest;
import com.jd.paas.custom.service.contract.request.enterprise.EnterpriseQueryRequest;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseArchiveSyncResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseBlackQueryResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseEmployeeRelationQueryResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseEmployeeRelationSyncResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseLevelUpdateResponse;
import com.jd.paas.custom.service.contract.response.enterprise.EnterpriseQueryResponse;
import com.jd.paas.custom.service.core.service.EnterpriseSyncService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业员工管理同步 OpenAPI 接口（service-host 外部对接专用）
 * 对接外部系统定时同步、重试同步场景，3 个核心接口均遵循幂等规则：唯一键存在则更新、不存在则新增。
 */
@RestController
@RequestMapping("/Enterprise/OpenAPI")
@Api(tags = "企业员工管理同步接口")
public class EnterpriseSyncController {

    @Autowired
    private EnterpriseSyncService enterpriseSyncService;

    @ApiOperation("企业档案同步接口")
    @PostMapping(value = "/ArchiveSync")
    public BizResult<EnterpriseArchiveSyncResponse> archiveSync(@RequestBody @Valid EnterpriseArchiveSyncRequest request) {
        return enterpriseSyncService.syncArchive(request);
    }

    @ApiOperation("企业等级更新接口")
    @PostMapping(value = "/LevelUpdate")
    public BizResult<EnterpriseLevelUpdateResponse> levelUpdate(@RequestBody @Valid EnterpriseLevelUpdateRequest request) {
        return enterpriseSyncService.updateLevel(request);
    }

    @ApiOperation("企业黑名单查询接口")
    @PostMapping(value = "/BlackQuery")
    public BizResult<EnterpriseBlackQueryResponse> blackQuery(@RequestBody @Valid EnterpriseBlackQueryRequest request) {
        return enterpriseSyncService.queryBlack(request);
    }

    @ApiOperation("企业员工关系同步接口")
    @PostMapping(value = "/EmployeeRelationSync")
    public BizResult<EnterpriseEmployeeRelationSyncResponse> employeeRelationSync(
            @RequestBody @Valid EnterpriseEmployeeRelationSyncRequest request) {
        return enterpriseSyncService.syncEmployeeRelations(request);
    }

    @ApiOperation("企业员工关系查询接口（手机号与UserID二选一，查询集团下所有企业）")
    @PostMapping(value = "/EmployeeRelationQuery")
    public BizResult<EnterpriseEmployeeRelationQueryResponse> employeeRelationQuery(
            @RequestBody @Valid EnterpriseEmployeeRelationQueryRequest request) {
        return enterpriseSyncService.queryEmployeeRelations(request);
    }

    @ApiOperation("企业档案查询接口（按统一社会信用代码查询）")
    @PostMapping(value = "/EnterpriseQuery")
    public BizResult<EnterpriseQueryResponse> enterpriseQuery(
            @RequestBody @Valid EnterpriseQueryRequest request) {
        return enterpriseSyncService.queryEnterprise(request);
    }
}
