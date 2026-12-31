package com.jd.mallcoo.crm.web.controllers;

import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.service.BonusService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.micrometer.core.annotation.Timed;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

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

    @Timed(value = "modifyMemberBonus", longTask = true)
    @ApiOperation("积分变更")
    @PostMapping("/modifyMemberBonus")
    public BizResult<ModifyMemberBonusDTO> modifyMemberBonus(@RequestBody ModifyMemberBonusRequest request) {
        return bonusService.ModifyMemberBonus(request);
    }

    @Timed(value = "getUserExpiredBouns", longTask = true)
    @ApiOperation("获取用户到期的积分")
    @PostMapping("/getUserExpiredBouns")
    public BizResult<UserExpiredBounsDTO> getUserExpiredBouns(@RequestBody UserExpiredBounsRequest request) {
        return bonusService.GetUserExpiredBouns(request);
    }

    @Timed(value = "getUserExpiredBasicsActivityBouns", longTask = true)
    @ApiOperation("crm增加积分清零计划查询接口")
    @PostMapping("/getUserExpiredBasicsActivityBouns")
    public BizResult<List<UserExpiredBasicsActivityBounsDTO>> getUserExpiredBasicsActivityBouns(@RequestBody UserExpiredBasicsActivityBounsRequest request) {
        return bonusService.GetUserExpiredBasicsActivityBouns(request);
    }

    @Timed(value = "getBonusHistoryList", longTask = true)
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

    @ApiOperation("查询用户积分清零明细")
    @PostMapping("/bonusClearPlan")
    public BizResult<BonusClearPlanDTO> bonusClearPlan(@RequestBody @Validated BonusClearPlanRequest request) {
        BonusClearPlanDTO dto = bonusService.getBonusClearPlan(request.getUserId(), request.getProjectId(),
                request.getBonusPoolId(), request.getCount());
        return new BizResult<>(dto);
    }
}
