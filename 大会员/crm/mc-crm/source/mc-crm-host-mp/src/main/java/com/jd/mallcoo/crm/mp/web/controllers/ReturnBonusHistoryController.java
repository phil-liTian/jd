package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.mp.contract.request.BonusAmountDifferenceUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.request.ReturnBonusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnBonusHistoryWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnBonusProcessDTO;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.objmapping.ReturnBonusHistoryMapping;
import com.jd.mallcoo.crm.mp.service.ReturnBonusHistoryService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;

/**
 * 退货退积分记录
 *
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
@RestController
@Api(tags = "退货退积分记录")
@CheckMaint("XTCRM3.0")
public class ReturnBonusHistoryController {

    @Resource
    private ReturnBonusHistoryService returnBonusHistoryService;

    /**
     * 分页查询退货退积分记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/returnbonushistory/page")
    @CheckPermission(PermissionList.RETURN_BONUS_HISTORY_LIST)
    @ApiOperation("分页查询退货退积分记录")
    @Desensitized
    public BizResult<Page<ReturnBonusHistoryWrapperDTO>> listPage(@RequestBody @Validated ReturnBonusHistoryPageQueryRequest request) {
        ReturnBonusHistoryPageQueryParam param = ReturnBonusHistoryMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        Page<ReturnBonusHistoryWrapper> data = returnBonusHistoryService.getPage(param);

        Page<ReturnBonusHistoryWrapperDTO> dto = ReturnBonusHistoryMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 查询退货退积分步骤
     *
     * @param consBonusHistoryId 消费积分记录id
     * @param currentReturnId    当前退单id
     * @return
     */
    @GetMapping("/returnbonushistory/getprocess")
    @CheckPermission(PermissionList.RETURN_COMMODITY_BONUS)
    @ApiOperation("查询退货退积分步骤")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "consBonusHistoryId", value = "消费积分记录id", required = true),
            @ApiImplicitParam(dataType = "query", name = "currentReturnId", value = "当前退单id", required = false)
    })
    public BizResult<ReturnBonusProcessDTO> getReturnBonusProcess(@RequestParam Long consBonusHistoryId, @RequestParam(required = false) Long currentReturnId) {
        return returnBonusHistoryService.getReturnBonusProcess(consBonusHistoryId, currentReturnId);
    }

    /**
     * 补差价（ALIPAY专用）
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("/returnbonushistory/updatebonusamountdifference")
    @CheckPermission(PermissionList.RETURN_BONUS_HISTORY_LIST)
    @ApiOperation("补差价（ALIPAY专用）")
    public BizResult updateBonusAmountDifference(@RequestBody @Validated BonusAmountDifferenceUpdateRequest request) {
        boolean success = returnBonusHistoryService.updateBonusAmountDifference(request.getId(), request.getBonusAmountDifference());
        return new BizResult(success);
    }
    /**
     * 导出退货退积分记录列表-项目层
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/returnbonushistory/project/export")
    @CheckPermission(PermissionList.PROJECT_RETURN_BONUS_HISTORY_LIST_EXPORT)
    @ApiOperation("导出退货退积分记录列表-项目层")
    public BizResult ExportProjectReturnBonusHistoryList(@RequestBody @Validated ReturnBonusHistoryPageQueryRequest request) {
        ReturnBonusHistoryPageQueryParam param = ReturnBonusHistoryMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        var success= returnBonusHistoryService.ExportReturnBonusHistoryList(param);
        return new BizResult(success);
    }
    /**
     * 导出退货退积分记录列表-集团层
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/returnbonushistory/group/export")
    @CheckPermission(PermissionList.GROUP_RETURN_BONUS_HISTORY_LIST_EXPORT)
    @ApiOperation("导出退货退积分记录列表-集团层")
    public BizResult ExportGroupReturnBonusHistoryList(@RequestBody @Validated ReturnBonusHistoryPageQueryRequest request) {
        ReturnBonusHistoryPageQueryParam param = ReturnBonusHistoryMapping.INSTANCE.toParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getTradeTimeEnd() != null) {
            param.setTradeTimeEnd(param.getTradeTimeEnd().plusSeconds(1));
        }
        var success= returnBonusHistoryService.ExportReturnBonusHistoryList(param);
        return new BizResult(success);
    }
}
