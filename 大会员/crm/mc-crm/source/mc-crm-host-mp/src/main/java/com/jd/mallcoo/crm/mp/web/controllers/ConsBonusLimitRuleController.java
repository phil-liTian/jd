package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.contract.response.dto.RiskSettingResultDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.ChangeConsumeRuleStatusRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.CategorySimple2;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopCommercialSimple;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.CategoryMapping;
import com.jd.mallcoo.crm.mp.objmapping.ConsBonusHistoryMapping;
import com.jd.mallcoo.crm.mp.objmapping.ConsBonusLimitRuleMapping;
import com.jd.mallcoo.crm.mp.objmapping.ShopMapping;
import com.jd.mallcoo.crm.mp.repository.ConsBonusLimitRuleRepository;
import com.jd.mallcoo.crm.mp.service.ConsBonusHistoryService;
import com.jd.mallcoo.crm.mp.service.ConsBonusLimitRuleService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.Shop;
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
import javax.validation.constraints.Min;
import java.util.List;

@RestController
@Api(tags = "消费积分上线规则管理")
@CheckMaint("XTCRM3.0")
public class ConsBonusLimitRuleController {

    @Resource
    private ConsBonusLimitRuleService consBonusLimitRuleService;

    /**
     * 分页查询消费积分记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/consbonuslimitrule/page")
    @CheckPermission(PermissionList.BONUS_LIMIT)
    @ApiOperation("分页查询消费积分上限")
    @Desensitized
    public BizResult<Page<ConsBonusLimitRuleWrapperDTO>> getWrapperPage(@RequestBody @Validated ConsBonusLimitRulePageQueryRequest request) {
        ConsBonusLimitRulePageQueryParam param = ConsBonusLimitRuleMapping.INSTANCE.toParam(request);
        Page<ConsBonusLimitRuleWrapper> data = consBonusLimitRuleService.getWrapperPage(param);
        Page<ConsBonusLimitRuleWrapperDTO> dto = ConsBonusLimitRuleMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }


    /**
     * 删除指定消费积分规则
     *
     * @param request
     * @return
     */
    @PostMapping("/consbonuslimitrule/delete")
    @ApiOperation("删除指定消费积分上限规则")
    @CheckPermission(PermissionList.BONUS_LIMIT_EDIT)
    public BizResult deleteConsBonusLimitRule(@RequestBody @Validated ConsBonusLimitRuleStatusRequest request) {
        consBonusLimitRuleService.changeBizStatus(request, BizStatusEnum.DELETED);
        return new BizResult();
    }

    /**
     * 启用 指定消费积分规则
     *
     * @param reuqest
     * @return
     */
    @PostMapping("/consbonuslimitrule/enable")
    @ApiOperation("启用 指定消费积分上限规则")
    @CheckPermission(PermissionList.BONUS_LIMIT_EDIT)
    public BizResult enableConsBonusLimitRule(@RequestBody @Validated ConsBonusLimitRuleStatusRequest reuqest) {
        consBonusLimitRuleService.changeBizStatus(reuqest, BizStatusEnum.NORMAL);
        return new BizResult();
    }

    /**
     * 禁用 指定消费积分上限规则
     *
     * @param reuqest
     * @return
     */
    @PostMapping("/consbonuslimitrule/disable")
    @ApiOperation("禁用 指定消费积分上限规则")
    @CheckPermission(PermissionList.BONUS_RULE_EDIT)
    public BizResult disableConsBonusLimitRule(@RequestBody @Validated ConsBonusLimitRuleStatusRequest reuqest) {
        consBonusLimitRuleService.changeBizStatus(reuqest, BizStatusEnum.FREEZED);
        return new BizResult();
    }


    /**
     * 保存消费积分上限规则
     *
     * @param request
     * @return
     */
    @PostMapping("/consbonuslimitrule/save")
    @ApiOperation("保存消费积分上限规则")
    @CheckPermission(PermissionList.BONUS_LIMIT_EDIT)
    public BizResult saveConsBonusLimitRule(@RequestBody @Validated ConsBonusLimitRuleSaveRequest request) {
        consBonusLimitRuleService.saveConsBonusLimitRule(request);
        return new BizResult();
    }

    /**
     * 分页查询消费积分记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/consbonuslimitrule/getconsbonuslimitrule")
    @CheckPermission(PermissionList.BONUS_LIMIT)
    @ApiOperation("根据ID获取消费积分上限")
    public BizResult<ConsBonusLimitRuleDTO> getConsBonusLimitRule(@RequestBody @Validated ConsBonusLimitRuleRequest request) {
        ConsBonusLimitRuleDTO data = consBonusLimitRuleService.getConsBonusLimitRule(request);
        return new BizResult<>(data);
    }

    /**
     * 通过快速查询号查询商户列表
     *
     * @param projectId           项目id
     * @param shopNameOrSearchNum 快速查询号
     * @return
     */
    @GetMapping("/consbonuslimitrule/byshpnameorsearchnum")
    @CheckPermission
    @ApiOperation("通过商户名或快速查询号查询商户列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false),
            @ApiImplicitParam(dataType = "query", name = "ruleId", value = "编辑规则的时候，传入规则ID；添加的时候转0或者null", required = false),
            @ApiImplicitParam(dataType = "query", name = "shopNameOrSearchNum", value = "商户名或快速查询号", required = false)
    })
    public BizResult<List<ShopCommercialSimple>> getShopBySearchNum(@RequestParam(required = false) Long projectId, @RequestParam(required = false) Long ruleId, @RequestParam String shopNameOrSearchNum) {
        List<ShopCommercialSimple> shops = consBonusLimitRuleService.getShopByShopNameOrSearchNum(projectId, ruleId, shopNameOrSearchNum);
        //List<ShopDTO> dto = ShopMapping.INSTANCE.toListDTO(shops);
        return new BizResult<>(shops);
    }

    /**
     * 查询项目下的业态（层级结构）
     */
    @GetMapping("/consbonuslimitrule/levellist")
    @CheckPermission
    @ApiOperation("查询项目下的业态（层级结构）")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false),
            @ApiImplicitParam(dataType = "query", name = "ruleId", value = "编辑规则的时候，传入规则ID；添加的时候转0或者null", required = false),
            @ApiImplicitParam(dataType = "query", name = "categoryName", value = "业态名称，搜索的时候查询", required = false)
    })
    public BizResult<List<CategorySimple2>> getSimpleList(@RequestParam(required = false) Long projectId, @RequestParam(required = false) Long ruleId, @RequestParam String categoryName) {
        List<CategorySimple2> list = consBonusLimitRuleService.getSimpleList(projectId, ruleId, categoryName);
        //List<CategoryLevelSimpleDTO> dto = CategoryMapping.INSTANCE.toLevelSimpleDTOList(list);
        return new BizResult<>(list);
    }

    @GetMapping("/consbonuslimitrule/getrisksetting")
    @ApiOperation("查询风控基础设置-集团层")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目ID", required = true)
    })
    public BizResult<RiskSettingResultDTO> getRiskSetting(@RequestParam Long projectId) {
        RiskSettingResultDTO riskSetting = consBonusLimitRuleService.getRiskSetting(projectId);
        if (riskSetting == null) {
            return new BizResult<>();
        }
        return new BizResult<>(riskSetting);
    }
}
