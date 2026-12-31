package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.response.formatcontent.FormatContentDetailDTO;
import com.jd.paas.custom.api.contract.response.formatcontent.FormatContentListDTO;
import com.jd.paas.custom.api.core.service.FormatContentService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import io.swagger.annotations.ApiParam;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 业态内容管理控制器
 */
@Api(tags = "业态内容管理")
@RestController
@RequestMapping("/formatContent")
public class FormatContentController {

    @Autowired
    private FormatContentService formatContentService;

    /**
     * 获取业态列表
     */
    @GetMapping("/list")
    @ApiOperation("获取业态列表")
    public BizResult<List<FormatContentListDTO>> getFormatContentList() {
        return formatContentService.getFormatContentList();
    }

    /**
     * 获取业态详情
     */
    @GetMapping("/detail")
    @ApiOperation("获取业态详情")
    public BizResult<FormatContentDetailDTO> getFormatContentDetail(
            @ApiParam(value = "业态ID", required = true) @RequestParam Long id) {
        return formatContentService.getFormatContentDetail(id);
    }
}
