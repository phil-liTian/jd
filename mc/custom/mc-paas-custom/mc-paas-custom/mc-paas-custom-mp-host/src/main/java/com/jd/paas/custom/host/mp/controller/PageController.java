package com.jd.paas.custom.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.host.mp.Permission;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.contract.request.page.*;
import com.jd.paas.custom.mp.contract.response.page.PageListResponse;
import com.jd.paas.custom.mp.contract.response.page.TemplateDetailResponse;
import com.jd.paas.custom.mp.contract.response.page.TemplateListResponse;
import com.jd.paas.custom.mp.core.service.page.CustomPageService;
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
 * @Date 2025/3/10 17:29
 * @Desc TODO
 */
@RestController
@RequestMapping("CustomPage")
@Api(tags = "定制页面配置相关接口")
public class PageController {
    @Autowired
    private CustomPageService customPageService;

    //region 页面管理
    @ApiOperation("页面列表")
    @RequestMapping(value = "/pageList", method = RequestMethod.POST)
    @CheckPermission(Permission.PAGE_SETTING_LIST)
    public BizResult<Pager<PageListResponse>> pageList(@RequestBody BasePageRequestV2 request) {
        return new BizResult<>(customPageService.pageList(request));
    }

    @ApiOperation("保存页面配置")
    @RequestMapping(value = "/savePage", method = RequestMethod.POST)
    public BizResult<Boolean> savePage(@RequestBody SavePageRequest request) {
        return new BizResult<>(customPageService.savePage(request));
    }

    @ApiOperation("页面下拉列表")
    @RequestMapping(value = "/pageListByMallid", method = RequestMethod.POST)
    public BizResult<List<PageListResponse>> pageListByMallid(@RequestBody BasePageRequestV2 request) {
        return new BizResult<>(customPageService.pageListByMallid(request));
    }
    //endregion

    @ApiOperation("模板列表")
    @RequestMapping(value = "/templateList", method = RequestMethod.POST)
    public BizResult<Pager<TemplateListResponse>> templateList(@RequestBody TemplateListRequest request) {
        return new BizResult<>(customPageService.templateList(request));
    }

    @ApiOperation("保存模板")
    @RequestMapping(value = "/saveTemplate", method = RequestMethod.POST)
    public BizResult<Boolean> saveTemplate(@RequestBody SaveTemplateRequest request) {
        return new BizResult<>(customPageService.saveTemplate(request));
    }

    @ApiOperation("更新模板")
    @RequestMapping(value = "/updateTemplate", method = RequestMethod.POST)
    public BizResult<Boolean> updateTemplate(@RequestBody SaveTemplateRequest request) {
        return new BizResult<>(customPageService.updateTemplate(request));
    }
    @ApiOperation("删除模板")
    @RequestMapping(value = "/delTemplate", method = RequestMethod.POST)
    public BizResult<Boolean> delTemplate(@RequestBody GetByIdAndMallIdRequest request) {
        return new BizResult<>(customPageService.delTemplate(request));
    }

    @ApiOperation("模板详情")
    @RequestMapping(value = "/templateDetail", method = RequestMethod.POST)
    public BizResult<TemplateDetailResponse> templateDetail(@RequestBody GetByIdAndMallIdRequest request) {
        return new BizResult<>(customPageService.templateDetail(request));
    }
    @ApiOperation("保存模板模块")
    @RequestMapping(value = "/saveTemplateModule", method = RequestMethod.POST)
    public BizResult<Boolean> saveTemplateModule(@RequestBody SaveTemplateModuleRequest request) {
        return new BizResult<>(customPageService.saveTemplateModule(request));

    }
    @ApiOperation("上线")
    @RequestMapping(value = "/templateOnline", method = RequestMethod.POST)
    public BizResult<Boolean> templateOnline(@RequestBody TemplateOnlineRequest request) {
        return new BizResult<>(customPageService.templateOnline(request));
    }

    @ApiOperation("下线")
    @RequestMapping(value = "/templateOffline", method = RequestMethod.POST)
    public BizResult<Boolean> templateOffline(@RequestBody GetByIdAndMallIdRequest request) {
        return new BizResult<>(customPageService.templateOffline(request));
    }
}
