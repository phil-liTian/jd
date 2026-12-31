package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.mp.contract.request.BonusHistoryUserAuditPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusHistoryUserAuditRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusHistoryUserPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusHistoryUserAuditDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusHistoryUserWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserAuditPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserWrapper;
import com.jd.mallcoo.crm.mp.objmapping.BonusHistoryUserMapping;
import com.jd.mallcoo.crm.mp.service.BonusHistoryUserService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import java.math.BigDecimal;

/**
 * 积分变更记录
 *
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
@RestController
@Api(tags = "积分变更记录")
@CheckMaint("XTCRM3.0")
public class BonusHistoryUserController {

    @Resource
    private BonusHistoryUserService bonusHistoryUserService;

    /**
     * 分页查询积分变更记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bonushistoryuser/page")
    @CheckPermission(PermissionList.BONUS_HISTORY_USER_LIST)
    @ApiOperation("分页查询积分变更记录")
    @Desensitized
    public BizResult<Page<BonusHistoryUserWrapperDTO>> getPageWrapper(@RequestBody @Validated BonusHistoryUserPageQueryRequest request) {
        BonusHistoryUserPageQueryParam param = BonusHistoryUserMapping.INSTANCE.toParam(request);
        if (param.getBonusTimeEnd() != null) {
            param.setBonusTimeEnd(param.getBonusTimeEnd().plusSeconds(1));
        }
        Page<BonusHistoryUserWrapper> data = bonusHistoryUserService.getPageWrapper(param);

        Page<BonusHistoryUserWrapperDTO> dto = BonusHistoryUserMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询积分变更记录（用户、会员详情页列表）
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bonushistoryuser/user/page")
    @CheckPermission
    @ApiOperation("分页查询积分变更记录（用户、会员详情页列表）")
    @Desensitized
    public BizResult<Page<BonusHistoryUserWrapperDTO>> getUserPageWrapper(@RequestBody @Validated BonusHistoryUserPageQueryRequest request) {
        BonusHistoryUserPageQueryParam param = BonusHistoryUserMapping.INSTANCE.toParam(request);
        if (param.getBonusTimeEnd() != null) {
            param.setBonusTimeEnd(param.getBonusTimeEnd().plusSeconds(1));
        }
        Page<BonusHistoryUserWrapper> data = bonusHistoryUserService.getPageWrapper(param);

        Page<BonusHistoryUserWrapperDTO> dto = BonusHistoryUserMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询异常积分列表
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bonushistoryuser/audit/page")
    @CheckPermission(PermissionList.BONUS_HISTORY_USER_LIMIT_LIST)
    @ApiOperation("分页查询异常积分列表")
    @Desensitized
    public BizResult<Page<BonusHistoryUserAuditDTO>> getAuditPage(@RequestBody @Validated BonusHistoryUserAuditPageQueryRequest request) {
        BonusHistoryUserAuditPageQueryParam param = BonusHistoryUserMapping.INSTANCE.toAuditParam(request);
        if (param.getBonusTimeEnd() != null) {
            param.setBonusTimeEnd(param.getBonusTimeEnd().plusSeconds(1));
        }

        Page<BonusHistoryUserAuditDTO> data = bonusHistoryUserService.getAuditPage(param);
        // Page<BonusHistoryUserAuditDTO> dto = BonusHistoryUserMapping.INSTANCE.toAuditPageDTO(data);
        return new BizResult<>(data);
    }

    /**
     * 异常积分审核
     *
     * @param request 审核参数
     * @return
     */
    @PostMapping("/bonushistoryuser/audit")
    @CheckPermission(PermissionList.BONUS_HISTORY_USER_LIMIT_AUDIT)
    @ApiOperation("异常积分审核")
    public BizResult auditBonusHistoryUser(@RequestBody @Validated BonusHistoryUserAuditRequest request) {
        return bonusHistoryUserService.auditBonus(request.getId(), request.getAuditStatus(), request.getRemark(), request.isHandle(), request.getBonus(), request.getUserProcessType());
    }

    /**
     * 获取异常消费积分可得到的最大积分
     *
     * @param bonusHistoryUserId 异常积分记录id
     * @return
     */
    @GetMapping("/bonushistoryuser/getMaxAuditBonus")
    @CheckPermission(PermissionList.BONUS_HISTORY_USER_LIMIT_AUDIT)
    @ApiOperation("获取异常消费积分可得到的最大积分")
    @ApiImplicitParam(dataType = "query", name = "异常积分记录id", value = "bonusHistoryUserId", required = true)
    public BizResult<BigDecimal> getMaxAuditBonus(@RequestParam Long bonusHistoryUserId) {
        BigDecimal bonus = bonusHistoryUserService.getMaxAuditBonus(bonusHistoryUserId);
        return new BizResult<>(bonus);
    }

    /**
     * 导出积分变更记录-集团层
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bonushistoryuser/group/export")
    @CheckPermission(PermissionList.GROUP_BONUS_HISTORY_USER_LIST_EXPORT)
    @ApiOperation("导出积分变更记录-集团层")
    public BizResult ExportGroupBonusHistoryUserList(@RequestBody @Validated BonusHistoryUserPageQueryRequest request) {
        BonusHistoryUserPageQueryParam param = BonusHistoryUserMapping.INSTANCE.toParam(request);
        if (param.getBonusTimeEnd() != null) {
            param.setBonusTimeEnd(param.getBonusTimeEnd().plusSeconds(1));
        }
        var success = bonusHistoryUserService.ExportBonusHistoryUserList(param);
        return new BizResult(success);
    }

    /**
     * 导出积分变更记录-项目层
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bonushistoryuser/project/export")
    @CheckPermission(PermissionList.PROJECT_BONUS_HISTORY_USER_LIST_EXPORT)
    @ApiOperation("导出积分变更记录-项目层")
    public BizResult ExportProjectBonusHistoryUserList(@RequestBody @Validated BonusHistoryUserPageQueryRequest request) {
        BonusHistoryUserPageQueryParam param = BonusHistoryUserMapping.INSTANCE.toParam(request);
        if (param.getBonusTimeEnd() != null) {
            param.setBonusTimeEnd(param.getBonusTimeEnd().plusSeconds(1));
        }
        var success = bonusHistoryUserService.ExportBonusHistoryUserList(param);
        return new BizResult(success);
    }

    /**
     * 导出异常积分列表
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bonushistoryuser/audit/export")
    @CheckPermission(PermissionList.BONUS_HISTORY_USER_LIMIT_LIST_EXPORT)
    @ApiOperation("导出异常积分列表")
    public BizResult ExportBonusHistoryAuditList(@RequestBody @Validated BonusHistoryUserAuditPageQueryRequest request) {
        BonusHistoryUserAuditPageQueryParam param = BonusHistoryUserMapping.INSTANCE.toAuditParam(request);
        if (param.getBonusTimeEnd() != null) {
            param.setBonusTimeEnd(param.getBonusTimeEnd().plusSeconds(1));
        }
        var success = bonusHistoryUserService.ExportBonusHistoryAuditList(param);
        return new BizResult(success);
    }
}
