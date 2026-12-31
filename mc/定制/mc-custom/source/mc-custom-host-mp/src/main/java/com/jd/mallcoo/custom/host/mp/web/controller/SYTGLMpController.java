package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.sytgl.SytglParkingAggConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.sytgl.SytglTabConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.sytgl.SaveSytglParkingAggConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.sytgl.SaveSytglTabConfigRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.SytglMpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 三亚太古里 MP 运营配置接口
 */
@RestController
@RequestMapping("/SYTGLMp")
@Api(tags = "三亚太古里 MP 运营配置接口")
public class SYTGLMpController extends BaseController {

    @Autowired
    private SytglMpService sytglMpService;

    @ApiOperation("查询 Tab 配置")
    @PostMapping("/GetTabConfig")
    @CheckPermission(PermissionList.SYTGL_MP_TAB_CONFIG_LIST)
    public BizResult<List<SytglTabConfigDto>> getTabConfig(@RequestBody BaseMallIDRequest request) {
        return sytglMpService.getTabConfig(request);
    }

    @ApiOperation("全量保存 Tab 配置")
    @PostMapping("/SaveTabConfig")
    @CheckPermission(PermissionList.SYTGL_MP_TAB_CONFIG_SAVE)
    public BizResult<Boolean> saveTabConfig(@RequestBody SaveSytglTabConfigRequest request) {
        return sytglMpService.saveTabConfig(request);
    }

    @ApiOperation("查询车场聚合页配置")
    @PostMapping("/GetParkingAggConfig")
    @CheckPermission(PermissionList.SYTGL_MP_PARKING_AGG_LIST)
    public BizResult<List<SytglParkingAggConfigDto>> getParkingAggConfig(@RequestBody BaseMallIDRequest request) {
        return sytglMpService.getParkingAggConfig(request);
    }

    @ApiOperation("全量保存车场聚合页配置")
    @PostMapping("/SaveParkingAggConfig")
    @CheckPermission(PermissionList.SYTGL_MP_PARKING_AGG_SAVE)
    public BizResult<Boolean> saveParkingAggConfig(@RequestBody SaveSytglParkingAggConfigRequest request) {
        return sytglMpService.saveParkingAggConfig(request);
    }
}
