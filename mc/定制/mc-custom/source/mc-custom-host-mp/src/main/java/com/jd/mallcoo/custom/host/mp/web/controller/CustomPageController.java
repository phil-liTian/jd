package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.comm.*;
import com.jd.mallcoo.custom.mp.contract.dto.sanlitun.MedalConfigListRequest;
import com.jd.mallcoo.custom.mp.contract.dto.sanlitun.MedalConfigListResponse;
import com.jd.mallcoo.custom.mpcore.service.comm.ConfigTableService;
import com.jd.mallcoo.custom.mpcore.service.comm.CustomPageService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("CustomPage")
@Api(tags = "定制页面配置相关接口")
public class CustomPageController extends BaseController {
    @Autowired
    private CustomPageService customPageService;
    @Autowired
    private ConfigTableService configTableService;

    //region 页面管理
    @ApiOperation("页面列表")
    @RequestMapping(value = "/pageList", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.SANLITUN_Medal)
    public BizResult<Pager<PageListResponse>> pageList(@RequestBody BasePageRequestV2 request) {
        return getResult(x -> customPageService.pageList(x), request);
    }

    @ApiOperation("保存页面配置")
    @RequestMapping(value = "/savePage", method = RequestMethod.POST)
    public BizResult<Boolean> savePage(@RequestBody SavePageRequest request) {
        return getResult(x -> customPageService.savePage(x), request);
    }

    @ApiOperation("页面下拉列表")
    @RequestMapping(value = "/pageListByMallid", method = RequestMethod.POST)
    public BizResult<List<PageListResponse>> pageListByMallid(@RequestBody BasePageRequestV2 request) {
        return getResult(x -> customPageService.pageListByMallid(x), request);
    }
    //endregion

    @ApiOperation("模板列表")
    @RequestMapping(value = "/templateList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPage)
    public BizResult<Pager<TemplateListResponse>> templateList(@RequestBody TemplateListRequest request) {
        return getResult(x -> customPageService.templateList(x), request);
    }
    @ApiOperation("模板日志")
    @RequestMapping(value = "/gettempLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPage)
    public BizResult<List<com.jd.mallcoo.custom.mp.contract.dto.OperateLogExtend<com.jd.mallcoo.custom.mp.contract.dto.comm.PageTemplateConfigLog>>> gettempLogs(@RequestBody IdRequest request) {
        return getResult(x -> customPageService.gettempLogs(x), request);
    }


    @ApiOperation("保存模板")
    @RequestMapping(value = "/saveTemplate", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPage)
    public BizResult<Boolean> saveTemplate(@RequestBody SaveTemplateRequest request) {
        return getResult(x -> customPageService.saveTemplate(x), request);
    }

    @ApiOperation("更新模板")
    @RequestMapping(value = "/updateTemplate", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPageUpdate)
    public BizResult<Boolean> updateTemplate(@RequestBody SaveTemplateRequest request) {
        return getResult(x -> customPageService.updateTemplate(x), request);
    }
    @ApiOperation("删除模板")
    @RequestMapping(value = "/delTemplate", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPageUpdate)
    public BizResult<Boolean> delTemplate(@RequestBody IdRequest request) {
        return getResult(x -> customPageService.delTemplate(x), request);
    }
    @ApiOperation("复制模板")
    @RequestMapping(value = "/copyTemplate", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPageUpdate)
    public BizResult<Boolean> copyTemplate(@RequestBody CopyTemplateRequest request) {
        return getResult(x -> customPageService.copyTemplate(x), request);
    }

    @ApiOperation("保存开发配置")
    @RequestMapping(value = "/saveDevConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPagedevConfig)
    public BizResult<Boolean> saveDevConfig(@RequestBody SaveDevConfigRequest request) {
        return getResult(x -> customPageService.saveDevConfig(x), request);
    }

    @RequestMapping(value = "/TemplateDemographic", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPagedevConfig)
    public BizResult<TemplateDemographicResponse> TemplateDemographic(@RequestBody TemplateDemographicRequest request) {
        return getResult(x -> customPageService.TemplateDemographic(x), request);
    }

    @RequestMapping(value = "/getDays", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPagedevConfig)
    public BizResult<List<String>> getDays(@RequestBody TemplateDemographicRequest request) {
        return getResult(x -> customPageService.getDays(x), request);
    }

    @RequestMapping(value = "/CustomGraphic", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPagedevConfig)
    public BizResult<TemplateDemographicResponse> CustomGraphic(@RequestBody TemplateDemographicRequest request) {
        return getResult(x -> customPageService.CustomGraphic(x), request);
    }

    @RequestMapping(value = "/getCustomGraphicDays", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPagedevConfig)
    public BizResult<List<String>> getCustomGraphicDays(@RequestBody TemplateDemographicRequest request) {
        return getResult(x -> customPageService.getCustomGraphicDays(x), request);
    }

    @ApiOperation("模板详情")
    @RequestMapping(value = "/templateDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPage)
    public BizResult<TemplateDetailResponse> templateDetail(@RequestBody IdRequest request) {
        return getResult(x -> customPageService.templateDetail(x), request);
    }
    @ApiOperation("保存模板模块")
    @RequestMapping(value = "/saveTemplateModule", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPage)
    public BizResult<Boolean> saveTemplateModule(@RequestBody SaveTemplateModuleRequest request) {
        return getResult(x -> customPageService.saveTemplateModule(x), request);
    }
    @ApiOperation("上线")
    @RequestMapping(value = "/templateOnline", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPage)
    public BizResult<Boolean> templateOnline(@RequestBody IdRequest request) {
        return getResult(x -> customPageService.templateOnline(x), request);
    }

    @ApiOperation("回退版本")
    @RequestMapping(value = "/rollback", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CustomPageUpdate)
    public BizResult<Boolean> rollback(@RequestBody RollbackRequest request) {
        return getResult(x -> customPageService.rollback(x), request);
    }
    @ApiOperation("回退版本")
    @RequestMapping(value = "/refTemplateLog", method = RequestMethod.POST)
    public BizResult<Boolean> refTemplateLog(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> customPageService.refTemplateLog(x), request);
    }

    //region 定制可配置UI界面

    @ApiOperation("获取配置信息")
    @RequestMapping(value = "/getConfigList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.UIConfigPage)
    public BizResult<Pager<ConfigResponse>> getConfigList(@RequestBody BasePageRequest request) {
        return getResult(x -> configTableService.getConfigList(x), request);
    }

    @ApiOperation("获取配置信息")
    @RequestMapping(value = "/getConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.UIConfigPage)
    public BizResult<ConfigResponse> getConfig(@RequestBody GetConfigRequest request) {
        return getResult(x -> configTableService.getConfig(x), request);
    }

    @ApiOperation("保存配置信息")
    @RequestMapping(value = "/saveConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.UIConfigPage)
    public BizResult<Boolean> saveConfig(@RequestBody SaveConfigRequest request) {
        return getResult(x -> configTableService.saveConfig(x), request);
    }

    @ApiOperation("获取配置值信息")
    @RequestMapping(value = "/getValue", method = RequestMethod.POST)
    public BizResult<ConfigResponse> getValue(@RequestBody GetConfigRequest request) {
        return configTableService.getValue(request);
    }

    @ApiOperation("保存配置值信息")
    @RequestMapping(value = "/saveValue", method = RequestMethod.POST)
    public BizResult<Boolean> saveValue(@RequestBody SaveValueRequest request) {
        return configTableService.saveValue(request);
    }

    //endregion

}
