package com.jd.paas.custom.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.service.core.service.PageTemplateService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 定制页面配置相关接口
 */
@RestController
@RequestMapping("/CustomPage")
@Api(tags = "定制页面配置相关接口")
public class PageController {

    @Autowired
    private PageTemplateService pageTemplateService;

    @ApiOperation("批量上线到期模板")
    @RequestMapping(value = "/batchOnlineTemplates", method = RequestMethod.POST)
    public BizResult<List<Long>> batchOnlineTemplates() {
        return new BizResult<>(pageTemplateService.batchOnlineTemplates());
    }
}
