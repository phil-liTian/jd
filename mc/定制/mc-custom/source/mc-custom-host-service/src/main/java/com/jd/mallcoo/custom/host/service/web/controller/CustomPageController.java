package com.jd.mallcoo.custom.host.service.web.controller;


import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.dto.comm.ModulResponse;
import com.jd.mallcoo.custom.contract.dto.comm.ModuleRequest;
import com.jd.mallcoo.custom.contract.dto.comm.ModulsByNameRequest;
import com.jd.mallcoo.custom.core.service.comm.CustomPageService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("CustomPage")
@Api(tags = "模板页面")
public class CustomPageController extends BaseContoller {
    @Autowired
    private CustomPageService customPageService;

    @RequestMapping(value = "/getModuls", method = RequestMethod.POST)
    @ApiOperation("根据模板id查询模板配置")
    public BizResult<List<ModulResponse>> getModuls(@RequestBody IdRequest request) {
        return getResult(x -> customPageService.getModuls(x), request);
    }

    @RequestMapping(value = "/getModulsByName", method = RequestMethod.POST)
    @ApiOperation("根据模板名称查询模板配置")
    public BizResult<List<ModulResponse>> getModulsByName(@RequestBody ModulsByNameRequest request) {
        return getResult(x -> customPageService.getModulsByName(x), request);
    }

    @RequestMapping(value = "/getModule", method = RequestMethod.POST)
    @ApiOperation("查询模板下模块配置")
    public BizResult<ModulResponse> getModule(@RequestBody ModuleRequest request) {
        return getResult(x -> customPageService.getModule(x), request);
    }

}
