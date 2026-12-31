package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.service.*;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 积分规则管理Controller
 *
 * @author gelian
 * @date 2020/9/7 17:48
 */
@RestController
@Api(tags = "积分规则管理")
@CheckMaint("XTCRM3.0")
public class BonusRuleController {

    //region Init
    @Autowired
    private BonusLimitService bonusLimitService;

    @Autowired
    private ReturnBonusRuleService returnBonusRuleService;

    @Autowired
    private BonusConsumeRuleService bonusConsumeRuleService;

    @Autowired
    private BonusActivityRuleService bonusActivityRuleService;

    @Autowired
    private BonusRuleSettingService bonusRuleSettingService;
    //endregion

    //region 积分上限规则配置

    /**
     * 获取指定项目下的积分上限规则配置
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonuslimit/getlist/byproject")
    @ApiOperation("获取指定项目下的积分上限规则配置")
    @CheckPermission
    public BizResult<List<BonusLimitDTO>> getLimits(@RequestBody @Validated GetBonusLimitsRequest request) {
        return bonusLimitService.getLimits(request);
    }

    /**
     * 编辑积分上限规则
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonuslimit/update")
    @ApiOperation("编辑积分上限规则")
    @CheckPermission(PermissionList.BONUS_LIMIT_EDIT)
    public BizResult updateLimit(@RequestBody @Validated UpdateBonusLimitRequest request) {
        return bonusLimitService.updateLimit(request);
    }
    //endregion

    //region 退货退积分规则配置

    /**
     * 获取指定项目下的退货退积分规则
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/returnbonusrule/get/byproject")
    @ApiOperation("编辑积分上限规则")
    @CheckPermission
    public BizResult<ReturnBonusRuleDTO> getByProject(@RequestBody @Validated GetReturnBonusRuleRequest request) {
        return returnBonusRuleService.getByProject(request);
    }

    /**
     * 编辑 退货退积分规则
     *
     * @param request
     * @return
     */
    @PostMapping("/returnbonusrule/update")
    @ApiOperation("编辑积分上限规则")
    @CheckPermission(PermissionList.RETURN_BONUS_RULE)
    public BizResult updateReturnBonusRule(@RequestBody @Validated UpdateReturnBonusRuleRequest request) {
        return returnBonusRuleService.updateReturnBonusRule(request);
    }
    //endregion

    //region 消费积分规则配置

    /**
     * 获取消费积分规则列表，支持分页
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusconsumerule/getpage")
    @ApiOperation("获取消费积分规则列表，支持分页")
    @CheckPermission(PermissionList.BONUS_RULE_LIST)
    public BizResult<Page<BonusRuleDTO>> getBonusConsumeRulePage(@RequestBody @Validated GetBonusRulePageRequest request) {
        return bonusConsumeRuleService.getPage(request);
    }

    /**
     * 删除指定消费积分规则
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusconsumerule/delete")
    @ApiOperation("删除指定消费积分规则")
    @CheckPermission(PermissionList.BONUS_RULE_EDIT)
    public BizResult deleteBonusConsumeRule(@RequestBody @Validated ChangeConsumeRuleStatusRequest request) {
        bonusConsumeRuleService.changeBizStatus(request, BizStatusEnum.DELETED);
        return new BizResult();
    }

    /**
     * 启用 指定消费积分规则
     *
     * @param reuqest
     * @return
     */
    @PostMapping("/bonusconsumerule/enable")
    @ApiOperation("启用 指定消费积分规则")
    @CheckPermission(PermissionList.BONUS_RULE_EDIT)
    public BizResult enableBonusConsumeRule(@RequestBody @Validated ChangeConsumeRuleStatusRequest reuqest) {
        bonusConsumeRuleService.changeBizStatus(reuqest, BizStatusEnum.NORMAL);
        return new BizResult();
    }

    /**
     * 禁用 指定消费积分规则
     *
     * @param reuqest
     * @return
     */
    @PostMapping("/bonusconsumerule/disable")
    @ApiOperation("禁用 指定消费积分规则")
    @CheckPermission(PermissionList.BONUS_RULE_EDIT)
    public BizResult disableBonusConsumeRule(@RequestBody @Validated ChangeConsumeRuleStatusRequest reuqest) {
        bonusConsumeRuleService.changeBizStatus(reuqest, BizStatusEnum.FREEZED);
        return new BizResult();
    }

    /**
     * 获取一条指定的消费积分规则明细
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusconsumerule/getdetail")
    @ApiOperation("获取一条指定的消费积分规则明细")
    @CheckPermission(PermissionList.BONUS_RULE_LIST)
    public BizResult<BonusRuleDTO> getBonusConsumeRule(@RequestBody @Validated GetBonusConsumeRuleRequest request) {
        return bonusConsumeRuleService.getBonusRule(request);
    }

    /**
     * 获取生成积分规则得会员卡列表
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusconsumerule/getbonusrulecardlist")
    @ApiOperation("获取消费积分规则得会员卡列表")
    @CheckPermission(PermissionList.BONUS_RULE_LIST)
    public BizResult<List<MccRuleDTO>> getBonusRuleCardList(@RequestBody @Validated GetBonusRuleCardRequest request) {
        return bonusConsumeRuleService.getBonusRuleCardList(request);
    }

    /**
     * 获取生成积分规则的业态列表
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusconsumerule/getbonusrulecategorylist")
    @ApiOperation("动态生成积分规则的业态列表")
    @CheckPermission(PermissionList.BONUS_RULE_LIST)
    public BizResult<List<CategorySimple2>> getBonusRuleCategoryList(@RequestBody @Validated GetBonusRuleCategoryRequest request) {
        return bonusConsumeRuleService.getBonusRuleCategoryList(request);
    }

    /**
     * 获取生成积分规则的商户列表
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusconsumerule/getbonusruleshoplist")
    @ApiOperation("动态生成积分规则的业态列表")
    @CheckPermission(PermissionList.BONUS_RULE_LIST)
    public BizResult<List<ShopCommercialSimple>> getBonusRuleShopList(@RequestBody @Validated GetBonusRuleShopRequest request) {
        return bonusConsumeRuleService.getBonusRuleShopList(request);
    }

    /**
     * 新增/修改 消费积分规则
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusconsumerule/createorupdate")
    @ApiOperation("新增/修改 消费积分规则")
    @CheckPermission(PermissionList.BONUS_RULE_EDIT)
    public BizResult createOrUpdateBonusRule(@RequestBody @Validated UpdateBonusConsumeRuleRequest request) {
        bonusConsumeRuleService.createOrUpdateBonusRule(request);
        return new BizResult();
    }
    //endregion

    //region 消费积分活动规则

    /**
     * 获取消费积分活动规则列表，支持分页
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusactivityrule/getpage")
    @ApiOperation("获取消费积分活动规则列表，支持分页")
    @CheckPermission(PermissionList.BONUS_ACTIVITY_RULE_LIST)
    public BizResult<Page<BonusActivityRuleDTO>> getPage(@RequestBody @Validated GetBonusActivityRulePageRequest request) {
        return bonusActivityRuleService.getPage(request);
    }

    /**
     * 启用 消费积分活动规则
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusactivityrule/enable")
    @ApiOperation("启用 指定消费积分活动规则")
    @CheckPermission(PermissionList.BONUS_ACTIVITY_RULE_EDIT)
    public BizResult enableBonusActivityRule(@RequestBody @Validated ChangeBonusActivityRuleStatusRequest request) {
        return bonusActivityRuleService.ChangeRuleBizStatus(request, BizStatusEnum.NORMAL);
    }

    /**
     * 禁用 消费积分活动规则
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusactivityrule/disable")
    @ApiOperation("禁用 指定消费积分活动规则")
    @CheckPermission(PermissionList.BONUS_ACTIVITY_RULE_EDIT)
    public BizResult disableBonusActivityRule(@RequestBody @Validated ChangeBonusActivityRuleStatusRequest request) {
        return bonusActivityRuleService.ChangeRuleBizStatus(request, BizStatusEnum.FREEZED);
    }

    /**
     * 删除 消费积分活动规则
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusactivityrule/delete")
    @ApiOperation("删除 指定消费积分活动规则")
    @CheckPermission(PermissionList.BONUS_ACTIVITY_RULE_EDIT)
    public BizResult deleteBonusActivityRule(@RequestBody @Validated ChangeBonusActivityRuleStatusRequest request) {
        return bonusActivityRuleService.ChangeRuleBizStatus(request, BizStatusEnum.DELETED);
    }

    /**
     * 消费积分活动规则加载业态和商户。
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusactivityrule/getcategoriesshops")
    @ApiOperation("消费积分活动规则加载业态和商户")
    @CheckPermission(PermissionList.BONUS_ACTIVITY_RULE_LIST)
    public BizResult<GetRuleCategoriesShopsDTO> getRuleCategoriesShops(@RequestBody @Validated GetActivityRuleCategoriesShopsRequest request) {
        return bonusActivityRuleService.getRuleCategoriesShops(request);
    }

    /**
     * 查看消费积分活动规则
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusactivityrule/getdetail/byid")
    @ApiOperation("查看消费积分活动规则")
    @CheckPermission(PermissionList.BONUS_ACTIVITY_RULE_LIST)
    public BizResult<BonusActivityRuleDetailDTO> getRuleDetail(@RequestBody @Validated GetActivityRuleDetailRequest request) {
        return bonusActivityRuleService.getRuleDetail(request);
    }

    /**
     * 编辑消费积分活动规则
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusactivityrule/createorupdate")
    @ApiOperation("编辑消费积分活动规则")
    @CheckPermission(PermissionList.BONUS_ACTIVITY_RULE_EDIT)
    public BizResult updateRule(@RequestBody @Validated UpdateBonusActivityRuleRequest request) {
        return bonusActivityRuleService.updateRule(request);
    }
    //endregion

    /**
     * 获取指定项目对应的消费积分全局配置
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusrulesetting/getdetail")
    @ApiOperation("查看消费积分活动规则")
    @CheckPermission(PermissionList.BONUS_ACTIVITY_RULE_LIST)
    public BizResult<BonusRuleSettingDTO> getDetail(@RequestBody @Validated GetBonusRuleSettingRequest request) {
        return bonusRuleSettingService.getDetail(request);
    }

    /**
     * 编辑全局配置
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusrulesetting/createorupdate")
    @ApiOperation("编辑消费积分活动规则")
    @CheckPermission(PermissionList.BONUS_RULE_SETTING_EDIT)
    public BizResult updateRuleSetting(@RequestBody @Validated UpdateRuleSettingRequest request) {
        return bonusRuleSettingService.updateRuleSetting(request);
    }

    @PostMapping("bonusrulesetting/upgrade")
    @ApiOperation("升级消费积分活动规则")
    @CheckPermission(PermissionList.BONUS_RULE_SETTING_EDIT)
    public BizResult<?> upgradeBonusRuleSetting(@RequestBody @Validated UpgradeBonusRuleSettingRequest request){
        return bonusRuleSettingService.upgradeBonusRuleSetting(request);
    }
}
