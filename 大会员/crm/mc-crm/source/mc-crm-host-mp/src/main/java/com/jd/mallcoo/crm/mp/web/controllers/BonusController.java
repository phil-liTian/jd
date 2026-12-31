package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.bizlock.aop.annotation.BizLock;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.mp.contract.request.ReturnBonusDifferenceRequest;
import com.jd.mallcoo.crm.mp.contract.request.ReturnConsumeRequest;
import com.jd.mallcoo.crm.mp.contract.request.UserBonusUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.request.WrapperBonusPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusActionDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnConsumeStatusDTO;
import com.jd.mallcoo.crm.mp.domain.BonusWrapper;
import com.jd.mallcoo.crm.mp.domain.BonusWrapperPageQueryParam;
import com.jd.mallcoo.crm.mp.objmapping.BonusMapping;
import com.jd.mallcoo.crm.mp.service.BonusService;
import com.jd.mallcoo.crm.mp.service.ReturnBonusHistoryService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;
import java.util.List;

/**
 * 可用积分
 *
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
@RestController
@Api(tags = "可用积分")
@CheckMaint("XTCRM3.0")
public class BonusController {

    @Resource
    private BonusService bonusService;

    @Resource
    private ReturnBonusHistoryService returnBonusHistoryService;

    /**
     * 分页查询用户可用积分
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bonus/page")
    @CheckPermission({PermissionList.USER_BONUS_LIST,PermissionList.MSD_SHOW})
    @ApiOperation("分页查询用户可用积分")
    @Desensitized
    public BizResult<Page<BonusWrapperDTO>> getWrapperBonus(@RequestBody @Validated WrapperBonusPageQueryRequest request) {
        BonusWrapperPageQueryParam param = BonusMapping.INSTANCE.toPageParam(request);
        Page<BonusWrapper> bonus = bonusService.getWrapperBonus(param);
        Page<BonusWrapperDTO> page = BonusMapping.INSTANCE.toPageResponse(bonus);
        return new BizResult<>(page);
    }

    /**
     * 退货退积分
     *
     * @param request 退货退积分参数
     * @return
     */
    @PostMapping("/bonus/returnconsume")
    @CheckPermission(PermissionList.RETURN_COMMODITY_BONUS)
    @ApiOperation("退货退积分")
    public BizResult<ReturnConsumeStatusDTO> returnConsume(@RequestBody @Validated ReturnConsumeRequest request) {
        return returnBonusHistoryService.returnConsume(request);
    }

    /**
     * 手动调整用户积分
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/bonus/updateuserbonus")
    @CheckPermission({PermissionList.USER_BONUS_EDIT,PermissionList.MSD_OP})
    @ApiOperation("手动调整用户积分")
    //@StopDuplicateSubmitAop(prefix = "updateUserBonus", keys = {"memberId", "projectId", "bonusTime"})
    @BizLock(nameTemplate = {"request.memberId", "request.projectId", "request.bonusTime"})
    public BizResult updateUserBonus(@RequestBody @Validated UserBonusUpdateRequest request) {
        return bonusService.updateUserBonus(request);
    }

    /**
     * 查询积分变更记录、超上限积分记录 筛选项积分类型数据源
     *
     * @return
     */
    @GetMapping("/bonus/historyuser/bonusactions")
    @CheckPermission
    @ApiOperation("查询积分变更记录、超上限积分记录 筛选项积分类型数据源")
    public BizResult<List<BonusActionDTO>> getBonusHistoryUserBonusActions() {
        List<BonusActionDTO> list = bonusService.buildBonusHistoryUserBonusActions();
        return new BizResult<>(list);
    }

    @PostMapping("/bonus/returnbonusdifference")
    @CheckPermission
    @ApiOperation("退货退积分ALIPAY补差价")
    public BizResult returnBonusDifference(@RequestBody @Validated ReturnBonusDifferenceRequest request) {
        bonusService.returnBonusDifference(request.getId(), request.getReturnAmountDifference());
        return new BizResult();
    }

    /**
     * 导出用户可用积分
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/bonus/export")
    @CheckPermission(PermissionList.USER_BONUS_LIST_EXPORT)
    @ApiOperation("导出用户可用积分")
    public BizResult ExportUserBonus(@RequestBody @Validated WrapperBonusPageQueryRequest request) {
        BonusWrapperPageQueryParam param = BonusMapping.INSTANCE.toPageParam(request);
        var success = bonusService.ExportListByGroup(param);
        return new BizResult(success);
    }
}
