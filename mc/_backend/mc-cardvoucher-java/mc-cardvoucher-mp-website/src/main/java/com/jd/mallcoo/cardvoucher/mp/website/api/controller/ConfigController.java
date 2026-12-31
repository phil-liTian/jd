package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.SaveShopConfigRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.SwitchConfigRequest;
import com.jd.mallcoo.cardvoucher.entity.basic.CouponConfig;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.service.info.CouponDbSwitchService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CouponConfigService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券配置控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/Config/")
@Tag(name = "券配置管理")
@Deprecated
public class ConfigController extends BaseController {

    @Autowired
    private CouponDbSwitchService couponDbSwitchService;

    @Autowired
    private CouponConfigService configService;

    /**
     * 商户券模板审核配置页
     *
     * @return 页面视图
     */
    @GetMapping("ShopConfig")
    @Operation(summary = "商户券模板审核配置页")
    public Object shopConfig() {
        // 页面路由，返回空或页面信息
        return null;
    }

    /**
     * 获取商场对应的券配置
     *
     * @param mallID 商场ID
     * @return 券配置信息
     */
    @PostMapping("GetConfig")
    @Operation(summary = "获取商场对应的券配置")
    @CheckPermission(PermissionList.CV_CONFIG_SHOP_RULE_AUDIT)
    public MPResponse<CouponConfig> getConfig(@RequestParam Long mallID) {
        MPResponse<CouponConfig> response = new MPResponse<>();
        response.setCode(Code.Success.getCode());
        response.setData(configService.getByMallID(mallID));
        return response;
    }

    /**
     * 保存商户券配置
     *
     * @param request 保存请求
     * @return 操作结果
     */
    @PostMapping("SaveShopConfig")
    @Operation(summary = "保存商户券配置")
    @CheckPermission(PermissionList.CV_CONFIG_SHOP_RULE_AUDIT)
    public MPResponse saveShopConfig(@RequestBody SaveShopConfigRequest request) {
        return configService.updateShopRuleConfig(request.getMallID(), request.getIsAuditShopRule());
    }

    /**
     * 新增一条指定的 Switch 开关配置
     */
    @Operation(summary = "新增一条指定的 Switch ")
    @PostMapping("AddSwitchConfig")
    public Result AddSwitchConfig(@RequestBody SwitchConfigRequest request) {
        return couponDbSwitchService.addConfig(request);
    }

    /**
     * 修改一条指定的 Switch 开关配置
     *
     * @param request 保存请求
     * @return 操作结果
     */
    @PostMapping("UpdateSwitchConfig")
    @Operation(summary = "修改一条指定的 Switch 开关配置")
    public Result updateSwitchConfig(@RequestBody SwitchConfigRequest request) {
        return couponDbSwitchService.updateConfig(request);
    }
}
