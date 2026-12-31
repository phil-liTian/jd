package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.CreaterTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.CrmReportFormsExportWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportWrapper;
import com.jd.mallcoo.crm.mp.objmapping.CrmReportFormsExportMapping;
import com.jd.mallcoo.crm.mp.service.CrmReportFormsExportService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-10
 */
@RestController
@Api(tags = "对账单记录")
@CheckMaint("XTCRM3.0")
public class CrmReportFormsExportController {

    @Resource
    private CrmReportFormsExportService crmReportFormsExportService;

    /**
     * 生成积分对账单
     *
     * @param request
     * @return
     */
    @PostMapping("/crmreportformsexport/bonusstatement/insert")
    @CheckPermission(PermissionList.BONUS_STATEMENT_EDIT)
    @ApiOperation("生成积分对账单")
    public BizResult insertBonusStatement(@RequestBody @Validated CrmReportFormsExportInsertRequest request) {
        boolean success = crmReportFormsExportService.insert(request.getGroupId(), request.getBonusPoolId(),
                CreaterTypeEnum.BONUS_STATEMENT.getCode(), request.getBeginTime(), request.getEndTime(),0L,0L);
        return new BizResult(success);
    }

    /**
     * 生成积分清零预计算报表
     *
     * @param request
     * @return
     */
    @PostMapping("/crmreportformsexport/bonuspreclearing/insert")
    @CheckPermission(PermissionList.BONUS_PRE_CLEARING_EDIT)
    @ApiOperation("生成积分清零预计算报表")
    public BizResult insertClearPrecomputationBonus(@RequestBody @Validated CrmReportFormsExportInsert2Request request) {
        checkRequest(request);
        boolean success = crmReportFormsExportService.insert(request.getGroupId(), request.getBonusPoolId(),
                request.getCreaterType(), null, request.getEndTime(),0L,0L);
        return new BizResult(success);
    }

    /**
     * 生产用户预清零记录报表
     *
     * @param request
     * @return
     */
    @PostMapping("/crmreportformsexport/userpreclearbonus/insert")
    @CheckPermission(PermissionList.USER_PRE_CLEAR_BONUS)
    @ApiOperation("生产用户预清零记录报表")
    public BizResult insertUserPreClearBonus(@RequestBody @Validated CrmReportFormsExportInsert4Request request) {
        boolean success = crmReportFormsExportService.insert(request.getGroupId(), 0L,
               4, null, request.getEndTime(),request.getProjectId(),request.getMemberPoolId());
        return new BizResult(success);
    }

    /**
     * 分页查询积分对账单记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/crmreportformsexport/page")
    @CheckPermission(PermissionList.BONUS_STATEMENT_LIST)
    @ApiOperation("分页查询积分对账单记录")
    public BizResult<Page<CrmReportFormsExportWrapperDTO>> getPage(@RequestBody @Validated CrmReportFormsExportPageRequest request) {
        CrmReportFormsExportPageQueryParam param = CrmReportFormsExportMapping.INSTANCE.toParam(request);
        param.setType(1);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        Page<CrmReportFormsExportWrapper> data = crmReportFormsExportService.getPage(param);
        Page<CrmReportFormsExportWrapperDTO> dto = CrmReportFormsExportMapping.INSTANCE.toPageWrapperDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询即将清零积分预结算
     *
     * @param request
     * @return
     */
    @PostMapping("/crmreportformsexport/bonuspreclearing/page")
    @CheckPermission(PermissionList.BONUS_PRE_CLEARING_LIST)
    @ApiOperation("分页查询即将清零积分预结算")
    public BizResult<Page<CrmReportFormsExportWrapperDTO>> getClearBonusPage(@RequestBody @Validated CrmReportFormsExportPageRequest request) {
        CrmReportFormsExportPageQueryParam param = CrmReportFormsExportMapping.INSTANCE.toParam(request);
        param.setType(2);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        Page<CrmReportFormsExportWrapper> data = crmReportFormsExportService.getPage(param);
        Page<CrmReportFormsExportWrapperDTO> dto = CrmReportFormsExportMapping.INSTANCE.toPageWrapperDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询用户积分清零预计算报表
     *
     * @param request
     * @return
     */
    @PostMapping("/crmreportformsexport/userpreclearbonus/page")
    @CheckPermission(PermissionList.USER_PRE_CLEAR_BONUS_LIST)
    @ApiOperation("分页查询用户积分清零预计算报表")
    public BizResult<Page<CrmReportFormsExportWrapperDTO>> getUserPreClearBonus(@RequestBody @Validated CrmReportFormsExportPageRequest request) {
        CrmReportFormsExportPageQueryParam param = CrmReportFormsExportMapping.INSTANCE.toParam(request);
        param.setType(4);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        Page<CrmReportFormsExportWrapper> data = crmReportFormsExportService.getPage(param);
        Page<CrmReportFormsExportWrapperDTO> dto = CrmReportFormsExportMapping.INSTANCE.toPageWrapperDTO(data);
        return new BizResult<>(dto);
    }

    @PostMapping("/exporttask/bonusstatement/insert")
    @CheckPermission(PermissionList.BONUS_STATEMENT_LIST)
    @ApiOperation("新增积分对账单导出任务")
    public BizResult insertBonusStatementExportTask(@RequestBody @Validated BonusStatementExportTaskInsertRequest request) {
        crmReportFormsExportService.insertBonusStatementExportTask(request);
        return new BizResult();
    }

    @PostMapping("/exporttask/bonuspreclearing/insert")
    @CheckPermission(PermissionList.BONUS_PRE_CLEARING_LIST)
    @ApiOperation("新增积分清零预计算导出任务")
    public BizResult insertBonusClearingExportTask(@RequestBody @Validated BonusStatementExportTaskInsertRequest request) {
        crmReportFormsExportService.insertBonusClearingExportTask(request);
        return new BizResult();
    }

    @PostMapping("/exporttask/userpreclearbonus/insert")
    @CheckPermission(PermissionList.USER_PRE_CLEAR_BONUS_LIST)
    @ApiOperation("新增用户积分清零预计算报表导出任务")
    public BizResult insertUserPreClearBonusExportTask(@RequestBody @Validated BonusStatementExportTaskInsertRequest request) {
        crmReportFormsExportService.insertBonusClearingExportTask(request);
        return new BizResult();
    }

    private void checkRequest(CrmReportFormsExportInsert2Request request) {
        if (request != null && request.getCreaterType().equals(CreaterTypeEnum.CLEAR_PRE_BY_BEFORE_TIME.getCode())
                && request.getEndTime() == null) {
            throw new BizException(MpBizCodeEnum.INSERT_CLEAR_PRECOMPUTATION_BONUS_ENDTIME_NOT_NULL);
        }
    }
}
