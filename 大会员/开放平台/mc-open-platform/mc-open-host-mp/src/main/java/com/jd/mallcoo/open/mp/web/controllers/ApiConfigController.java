package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.*;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.service.ApiConfigService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@Api(tags = "接口配置管理")
@RestController
@RequestMapping("/apiconfig")
public class ApiConfigController {

    @Autowired
    private ApiConfigService apiConfigService;

    @ApiOperation("查询接口列表")
    @PostMapping("/getList")
    public BizResult<Pager<ApiConfigDTO>> getList(@RequestBody @Validated GetApiConfigListPageRequest request) {

        return apiConfigService.getList(request);
    }

    @ApiOperation("查询接口配置详情")
    @PostMapping("/getApiConfig")
    public BizResult<ApiConfigDetailDTO> getApiConfig(@RequestBody @Validated SimApiConfigRequest request) {

        return apiConfigService.getApiConfig(request.getId());
    }

    @ApiOperation("编辑接口配置")
    @PostMapping("/updateApiConfig")
    public BizResult updateApiConfig(@RequestBody @Validated UpdateApiConfigRequest request) {

        return apiConfigService.updateApiConfig(request);
    }

    @ApiOperation("编辑已发布接口配置")
    @PostMapping("/updateSimApiConfig")
    public BizResult updateApiConfig(@RequestBody @Validated UpdateSimApiConfigRequest request) {

        return apiConfigService.updateSimApiConfig(request);
    }

    @ApiOperation("发布/下架")
    @PostMapping("/updatePublishStatus")
    public BizResult updatePublishStatus(@RequestBody @Validated UpdateApiConfigStatusRequest request) {

        return apiConfigService.updatePublishStatus(request);
    }

    @ApiOperation("新增接口配置")
    @PostMapping("/addApiConfig")
    public BizResult addApiConfig(@RequestBody @Validated AddApiConfigRequest request) {

        return apiConfigService.addApiConfig(request);
    }

    @ApiOperation("删除接口配置")
    @PostMapping("/deleteApiConfig")
    public BizResult deleteApiConfig(@RequestBody @Validated SimApiConfigRequest request) {

        return apiConfigService.deleteApiConfig(request.getId());
    }

    @ApiOperation("从swagger导入接口配置")
    @PostMapping("/importApiConfig")
    public BizResult<ApiParamDTO> importApiConfig(@RequestBody @Validated ImportApiConfigRequest request) {

        return apiConfigService.importApiConfig(request);
    }

    @ApiOperation("生成markdown文档")
    @PostMapping("/generateMarkdownDoc")
    public BizResult<ApiDocDTO> generateMarkdownDoc(@RequestBody @Validated SimApiConfigRequest request) {

        return apiConfigService.generateMarkdownDoc(request.getId());
    }

    @ApiOperation("接口调试")
    @PostMapping("/debugApiConfig")
    public BizResult<OpenApiDTO> debugApiConfig(@RequestBody @Validated DebugApiRequest request) {

        return apiConfigService.debugApiConfig(request);
    }

    @ApiOperation("查询热更新记录列表")
    @PostMapping("/getDiffVersionApiList")
    public BizResult<List<ApiConfigDTO>> getDiffVersionApiList(@RequestBody @Validated GetApiHistoryListRequest request) {

        return apiConfigService.getDiffVersionApiList(request);
    }
}

