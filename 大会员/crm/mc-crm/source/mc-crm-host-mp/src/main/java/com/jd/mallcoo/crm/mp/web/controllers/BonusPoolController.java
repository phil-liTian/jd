package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.BonusPool.BonusClearRulesRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.UpdateBonusClearRuleRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusClearRuleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusPoolInfoDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.GetBonusClearRemindDetailDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.GetBonusPoolPageDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.service.BonusClearRemindService;
import com.jd.mallcoo.crm.mp.service.BonusClearService;
import com.jd.mallcoo.crm.mp.service.BonusConfigService;
import com.jd.mallcoo.crm.mp.service.BonusPoolService;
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
 * 积分池管理
 *
 * @author gelian
 * @date 2020/9/2 19:12
 */
@RestController
@Api(tags = "积分池管理")
@CheckMaint("XTCRM3.0")
public class BonusPoolController {

    /**
     * 积分池service实例
     */
    @Autowired
    private BonusPoolService bonusPoolService;

    /**
     * 积分清零规则service实例
     */
    @Autowired
    private BonusClearService bonusClearService;

    /**
     * 消费积分规则service实例
     */
    @Autowired
    private BonusConfigService bonusConfigService;

    /**
     * 积分清零提醒通知service实例
     */
    @Autowired
    private BonusClearRemindService bonusClearRemindService;

    //region 积分池

    /**
     * 获取积分池列表，支持分页
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonuspool/page")
    @ApiOperation("获取积分池列表，支持分页")
    @CheckPermission(PermissionList.BONUS_POOL_LIST)
    public BizResult<Page<GetBonusPoolPageDTO>> getBonusPoolPage(@RequestBody @Validated GetBonusPoolPageRequest request) {
        return bonusPoolService.getPage(request);
    }

    /**
     * 获取指定积分池的详细信息
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonuspool/getdetail")
    @ApiOperation("获取指定积分池的详细信息")
    @CheckPermission
    public BizResult<BonusPoolInfoDTO> getBonusPoolDetail(@RequestBody @Validated GetBonusPoolDetailByIdRequest request) {
        return bonusPoolService.getDetailById(request);
    }
    //endregion


    //region 积分清零规则

    /**
     * 查询指定积分池下的所有积分清零配置规则
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusclearrule/list")
    @ApiOperation("查询指定积分池下的所有积分清零配置规则")
    @CheckPermission
    private BizResult<List<BonusClearRuleDTO>> getBonusClearRules(@RequestBody @Validated BonusClearRulesRequest request) {
        return bonusClearService.getBonusClearRules(request);
    }

    /**
     * 删除指定的积分清零规则
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusclearrule/delete")
    @ApiOperation("删除指定的积分清零规则")
    @CheckPermission(PermissionList.BONUS_CLEAR_RULE)
    public BizResult deleteBonusClearRule(@RequestBody @Validated DeleteBonusClearRuleRequest request) {
        return bonusClearService.deleteBonusClearRule(request);
    }

    /**
     * 更新积分清零规则
     *
     * @param request
     * @return
     */
    @PostMapping("/bonusclearrule/update")
    @ApiOperation("更新积分清零规则")
    @CheckPermission(PermissionList.BONUS_CLEAR_RULE)
    private BizResult updateBonusClearRule(@RequestBody @Validated UpdateBonusClearRuleRequest request) {
        return bonusClearService.updateBonusClearRule(request);
    }
    //endregion


    //region 消费积分规则

    /**
     * 获取指定积分池对应的消费积分规则配置信息
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusconfig/getdetail")
    @ApiOperation("获取指定积分池对应的消费积分规则配置信息")
    @CheckPermission
    public BizResult<BonusConfigDTO> getBonusConfigDetail(@RequestBody @Validated GetBonusConfigDetailRequest request) {
        return bonusConfigService.getDetail(request);
    }

    /**
     * 编辑消费积分规则
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusconfig/update")
    @ApiOperation("编辑消费积分规则")
    @CheckPermission(PermissionList.BONUS_CONFIG)
    public BizResult updateBonusConfig(@RequestBody @Validated UpdateBonusConfigRequest request) {
        return bonusConfigService.updateById(request);
    }

    /**
     * 编辑高级配置
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/adancedsetting/update")
    @ApiOperation("编辑高级配置")
    @CheckPermission(PermissionList.BONUS_ADANCED_SETTING)
    public BizResult updateAdancedSetting(@RequestBody @Validated UpdateBonusConfigRequest request) {
        return bonusConfigService.updateById(request);
    }
    //endregion


    //region 积分清零提醒规则

    /**
     * 获取积分清零提醒规则信息
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusclearremind/getdetail")
    @ApiOperation("获取积分清零提醒规则信息")
    @CheckPermission
    public BizResult<GetBonusClearRemindDetailDTO> getBonusClearRemindDetail(@RequestBody @Validated GetDetailByBonusPoolRequest request) {
        return bonusClearRemindService.getDetailByBonusPool(request);
    }

    /**
     * 编辑积分清零规则提醒配置
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/bonusclearremind/update")
    @ApiOperation("获取积分清零提醒信息")
    @CheckPermission(PermissionList.BONUS_CLEAR_RULE_EDIT)
    public BizResult updateBonusClearRemind(@RequestBody @Validated UpdateBonusClearRemindRequest request) {
        return bonusClearRemindService.updateRemindInform(request);
    }
    //endregion
}
