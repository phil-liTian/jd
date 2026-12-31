package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.sytgl.SytglParkingAggDto;
import com.jd.mallcoo.custom.contract.dto.sytgl.SytglTabDto;
import com.jd.mallcoo.custom.core.service.custom.SytglService;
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
 * 三亚太古里 C 端只读查询接口
 */
@RestController
@RequestMapping("/SYTGL")
@Api(tags = "三亚太古里 C 端查询接口")
public class SYTGLController extends BaseController {

    @Autowired
    private SytglService sytglService;

    @ApiOperation("C 端查询 Tab 配置")
    @PostMapping("/GetTabConfig")
    public BizResult<List<SytglTabDto>> getTabConfig(@RequestBody BaseMallIDRequest request) {
        return sytglService.getTabConfig(request);
    }

    @ApiOperation("C 端查询车场聚合页配置")
    @PostMapping("/GetParkingAggConfig")
    public BizResult<List<SytglParkingAggDto>> getParkingAggConfig(@RequestBody BaseMallIDRequest request) {
        return sytglService.getParkingAggConfig(request);
    }
}