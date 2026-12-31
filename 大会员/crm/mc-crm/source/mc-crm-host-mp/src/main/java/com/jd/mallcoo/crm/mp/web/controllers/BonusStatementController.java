package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.bonusstatement.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopCommercialSimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.BonusStatementDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.GlobalConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.StatementUnitDTO;
import com.jd.mallcoo.crm.mp.service.BonusStatementService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
@Api(tags = "积分结算")
@RestController
public class BonusStatementController {
    @Autowired
    private BonusStatementService bonusStatementService;


    @PostMapping("bonusstatement/getStatementUnitList")
    @ApiOperation("获取结算单元列表")
    @CheckPermission(PermissionList.STATEMENT_UNIT_LIST)
    public BizResult<Page<StatementUnitDTO>> getStatementUnitList(@RequestBody @Validated StatementUnitPageRequest request) {
        return bonusStatementService.getStatementUnitList(request);
    }

    @PostMapping("bonusstatement/getStatementUnit")
    @ApiOperation("获取结算单元")
    public BizResult<StatementUnitDTO> getStatementUnit(@RequestBody @Validated StatementUnitGetRequest request) {
        return bonusStatementService.getStatementUnit(request);
    }

    @PostMapping("bonusstatement/saveStatementUnit")
    @ApiOperation("保存结算单元")
    @CheckPermission(PermissionList.STATEMENT_UNIT_EDIT)
    public BizResult<?> saveStatementUnit(@RequestBody @Validated StatementUnitSaveRequest request) {
        return bonusStatementService.saveStatementUnit(request);
    }

    @PostMapping("bonusstatement/delStatementUnit")
    @ApiOperation("删除结算单元")
    @CheckPermission(PermissionList.STATEMENT_UNIT_DELETE)
    public BizResult<?> delStatementUnit(@RequestBody @Validated StatementUnitDelRequest request) {
        return bonusStatementService.delStatementUnit(request);
    }

    @PostMapping("bonusstatement/saveStatementUnitRateConfig")
    @ApiOperation("保存结算单位分摊比例配置")
    @CheckPermission(PermissionList.BONUS_STATEMENT_RATE_CONFIG_EDIT)
    public BizResult<?> saveStatementUnitRateConfig(@RequestBody @Validated StatementUnitRateConfigSaveRequest request) {
        return bonusStatementService.saveStatementUnitRateConfig(request);
    }

    @PostMapping("bonusstatement/reCalculteBonusStatement")
    @ApiOperation("积分结算单重新计算")
    @CheckPermission(PermissionList.BONUS_STATEMENT_REC)
    public BizResult<?> reCalculteBonusStatement(@RequestBody @Validated BonusStatementReCalculteRequest request) {
        return bonusStatementService.reCalculteBonusStatement(request);
    }

    @PostMapping("bonusstatement/getBonusStatementList")
    @ApiOperation("获取积分结算单列表")
    @CheckPermission(PermissionList.BONUS_STATEMENT_LIST_BS)
    public BizResult<Page<BonusStatementDTO>> getBonusStatementList(@RequestBody @Validated BonusStatementListGetRequest request) {
        return bonusStatementService.getBonusStatementList(request);
    }

    @PostMapping("bonusstatement/exportExcelsBonusStatement")
    @ApiOperation("积分结算单导出")
    @CheckPermission(PermissionList.BONUS_STATEMENT_EXPORT)
    public BizResult<?> exportExcelsBonusStatement(@RequestBody @Validated BonusStatementexportExcelsRequest request) {
        return bonusStatementService.exportExcelsBonusStatement(request);
    }

    @PostMapping("bonusstatement/saveGlobalConfig")
    @ApiOperation("全局配置保存")
    @CheckPermission(PermissionList.BONUS_STATEMENT_GLOBAL_CONFIG_EDIT)
    public BizResult<?> saveGlobalConfig(@RequestBody @Validated GlobalConfigSaveRequest request) {
        return bonusStatementService.saveGlobalConfig(request);
    }

    @PostMapping("bonusstatement/getGlobalConfig")
    @ApiOperation("获取全局配置")
    @CheckPermission(PermissionList.BONUS_STATEMENT_GLOBAL_CONFIG_VIEW)
    public BizResult<GlobalConfigDTO> getGlobalConfig(@RequestBody @Validated GlobalConfigGetRequest request) {
        return bonusStatementService.getGlobalConfig(request);
    }

    @PostMapping("bonusstatement/getShopList")
    @ApiOperation("获取商户列表")
    public BizResult<List<ShopCommercialSimple>> getShopList(@RequestBody @Validated GetShopListRequest request) {
        return bonusStatementService.getShopList(request);
    }

    @GetMapping("bonusstatement/isUsable")
    @ApiOperation("集团是否可以使用积分结算功能")
    public BizResult<Boolean> isUsable(@RequestParam Long groupId) {
        return bonusStatementService.isUsable(groupId);
    }
}
