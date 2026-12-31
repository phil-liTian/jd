package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.base.BaseIdRequest;
import com.jd.paas.custom.api.contract.request.page.ModuleRequest;
import com.jd.paas.custom.api.contract.request.page.ModulsByNameRequest;
import com.jd.paas.custom.api.contract.response.page.ModuleResponse;
import com.jd.paas.custom.api.core.service.CustomPageService;
import com.jd.paas.custom.common.utils.BizResultUtil;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025年3月11日10:55:05
 * @Desc 模板页面
 */
@RestController
@RequestMapping("CustomPage")
@Api(tags = "模板页面")
public class PageController {
    @Autowired
    private CustomPageService customPageService;

    @RequestMapping(value = "/getModuls", method = RequestMethod.POST)
    @ApiOperation("根据模板id查询模板配置")
    public BizResult<List<ModuleResponse>> getModules(@RequestBody BaseIdRequest request) {
        return BizResultUtil.success(customPageService.getModules(request));
    }

    @RequestMapping(value = "/getModulsByName", method = RequestMethod.POST)
    @ApiOperation("根据模板名称查询模板配置")
    public BizResult<List<ModuleResponse>> getModulsByName(@RequestBody ModulsByNameRequest request) {
        return BizResultUtil.success(customPageService.getModulsByName(request));
    }

    @RequestMapping(value = "/getModule", method = RequestMethod.POST)
    @ApiOperation("查询模板下模块配置")
    public BizResult<ModuleResponse> getModule(@RequestBody ModuleRequest request) {
        return BizResultUtil.success(customPageService.getModule(request));
    }
}
