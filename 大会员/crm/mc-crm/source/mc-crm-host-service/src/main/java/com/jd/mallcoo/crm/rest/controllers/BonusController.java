package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.openapi.contract.MaxAuditBonusRequest;
import com.jd.mallcoo.crm.service.BonusService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.math.BigDecimal;

/**
 * @author qb
 * 积分Controller
 */
@RestController
@RequestMapping
@Api(tags = "积分")
public class BonusController {
    @Autowired
    private BonusService bonusService;

    @ApiOperation("积分变更")
    @PostMapping("/modifyMemberBonus")
    public BizResult<ModifyMemberBonusDTO> modifyMemberBonus(@RequestBody ModifyMemberBonusRequest request) {
        return bonusService.ModifyMemberBonus(request);
    }

    @ApiOperation("获取用户到期的积分")
    @PostMapping("/getUserExpiredBouns")
    public BizResult<UserExpiredBounsDTO> getUserExpiredBouns(@RequestBody UserExpiredBounsRequest request) {
        return bonusService.GetUserExpiredBouns(request);
    }

    @ApiOperation("查询用户积分列表")
    @PostMapping("/getBonusHistoryList")
    public BizResult<BonusHistoryListDTO> getBonusHistoryList(@RequestBody GetBonusHistoryListRequest request) {
        return bonusService.GetBonusHistoryList(request);
    }

    @ApiOperation("积分超上限查询，mp后台待处理事项使用")
    @PostMapping("/getBonusLimit")
    public BizResult<BonusLimitDTO> getBonusLimit(@RequestBody BonusLimitRequest request) {
        return bonusService.GetBonusLimit(request);
    }

    /**
     * 积分回滚
     *
     * @param request
     * @return
     */
    @ApiOperation("积分回滚")
    @PostMapping("/BonusRollBack")
    public BizResult<BonusRollBackDTO> BonusRollBack(@RequestBody BonusRollBackRequest request) {
        return bonusService.BonusRollBack(request);
    }

    /**
     * 异常积分审核
     *
     * @param request
     * @return
     */
    @ApiOperation("异常积分审核")
    @PostMapping("/auditBonus")
    public BizResult auditBonus(@RequestBody AuditBonusRequest request) {
        return bonusService.auditBonus(request);
    }

    /**
     * 获取异常消费积分可得到的最大积分
     *
     * @return
     */
    @PostMapping("/getMaxAuditBonus")
    @ApiOperation("获取异常消费积分可得到的最大积分")
    public BizResult<BigDecimal> getMaxAuditBonus(@RequestBody @Validated MaxAuditBonusRequest request) {
        BigDecimal bonus = bonusService.getMaxAuditBonus(request);
        return new BizResult<>(bonus);
    }

    @GetMapping("/getUnAuditBonusCount")
    @ApiOperation("异常积分待审核数量")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = false),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    public BizResult<Long> getUnAuditBonusCount(@RequestParam(required = false) Long groupId, Long projectId){
        return new BizResult<>(bonusService.getUnAuditBonusCount(groupId, projectId));
    }
}
