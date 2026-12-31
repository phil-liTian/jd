package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.zhgjt.FuelConsumptionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhgjt.RechargeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.DeleteIdentityDisplayConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.FuelConsumptionRecordPageListRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.GetIdentityDisplayConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.RechargeRecordPageListRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.SaveIdentityDisplayConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.zhgjt.IdentityDisplayConfigListResponse;
import com.jd.mallcoo.custom.mpcore.client.useridentity.dto.AvailableIdentityTypeDTO;
import com.jd.mallcoo.custom.mpcore.service.custom.ZHGJTService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 中航油控制器
 * @author liuxiaoqing45
 * @date 2026-03-20
 */
@RestController
@RequestMapping("/ZHGJT")
@Api(tags = "珠光集团接口")
public class ZHGJTController extends BaseController {

    @Autowired
    private ZHGJTService zhgjtService;

    /**
     * 分页获取消费记录数据
     * @param request 分页查询请求
     * @return 分页查询结果
     */
    @RequestMapping(value = "/GetFuelConsumptionRecordPageList", method = RequestMethod.POST)
    @ApiOperation("分页获取消费记录数据")
    @CheckPermission(PermissionList.ZHGJTFuelConsumptionRecordAndRechargeRecord)
    public BizResult<Pager<FuelConsumptionRecordDto>> getFuelConsumptionRecordPageList(@RequestBody FuelConsumptionRecordPageListRequest request) {
        return zhgjtService.getFuelConsumptionRecordPageList(request);
    }

    /**
     * 分页获取充值记录数据
     * @param request 分页查询请求
     * @return 分页查询结果
     */
    @RequestMapping(value = "/GetRechargeRecordPageList", method = RequestMethod.POST)
    @ApiOperation("分页获取充值记录数据")
    @CheckPermission(PermissionList.ZHGJTFuelConsumptionRecordAndRechargeRecord)
    public BizResult<Pager<RechargeRecordDto>> getRechargeRecordPageList(@RequestBody RechargeRecordPageListRequest request) {
        return zhgjtService.getRechargeRecordPageList(request);
    }

    /**
     * 导出消费记录
     * @param request 导出请求
     * @return 导出结果
     */
    @RequestMapping(value = "/ExportFuelConsumptionRecord", method = RequestMethod.POST)
    @ApiOperation("导出消费记录")
    @CheckPermission(PermissionList.ZHGJTFuelConsumptionRecordAndRechargeRecord)
    public BizResult exportFuelConsumptionRecord(@RequestBody FuelConsumptionRecordPageListRequest request) {
        return zhgjtService.exportFuelConsumptionRecord(request);
    }

    /**
     * 导出充值记录
     * @param request 导出请求
     * @return 导出结果
     */
    @RequestMapping(value = "/ExportRechargeRecord", method = RequestMethod.POST)
    @ApiOperation("导出充值记录")
    @CheckPermission(PermissionList.ZHGJTFuelConsumptionRecordAndRechargeRecord)
    public BizResult exportRechargeRecord(@RequestBody RechargeRecordPageListRequest request) {
        return zhgjtService.exportRechargeRecord(request);
    }

    /**
     * 查询身份展示配置列表
     */
    @RequestMapping(value = "/GetIdentityConfigList", method = RequestMethod.POST)
    @ApiOperation("查询身份展示配置列表")
    @CheckPermission(PermissionList.IDENTITY_DISPLAY_CONFIG)
    public BizResult<IdentityDisplayConfigListResponse> getIdentityConfigList(@RequestBody GetIdentityDisplayConfigRequest request) {
        return getResult(x -> zhgjtService.getConfigList(x), request);
    }

    /**
     * 保存身份展示配置
     */
    @RequestMapping(value = "/SaveIdentityConfig", method = RequestMethod.POST)
    @ApiOperation("保存身份展示配置")
    @CheckPermission(PermissionList.IDENTITY_DISPLAY_CONFIG)
    public BizResult<Boolean> saveIdentityConfig(@RequestBody SaveIdentityDisplayConfigRequest request) {
        return getResult(x -> zhgjtService.saveConfig(x), request);
    }

    /**
     * 删除身份展示配置
     */
    @RequestMapping(value = "/DeleteIdentityConfig", method = RequestMethod.POST)
    @ApiOperation("删除身份展示配置")
    @CheckPermission(PermissionList.IDENTITY_DISPLAY_CONFIG)
    public BizResult<Boolean> deleteIdentityConfig(@RequestBody DeleteIdentityDisplayConfigRequest request) {
        return getResult(x -> zhgjtService.deleteConfig(x.getMallID(), x.getId()), request);
    }

    /**
     * 查询可用身份类型（供新增选择）
     */
    @RequestMapping(value = "/GetAvailableIdentityTypes", method = RequestMethod.POST)
    @ApiOperation("查询可用身份类型")
    @CheckPermission(PermissionList.IDENTITY_DISPLAY_CONFIG)
    public BizResult<List<AvailableIdentityTypeDTO>> getAvailableIdentityTypes(@RequestBody GetIdentityDisplayConfigRequest request) {
        return getResult(x -> zhgjtService.getAvailableIdentityTypes(x), request);
    }
}