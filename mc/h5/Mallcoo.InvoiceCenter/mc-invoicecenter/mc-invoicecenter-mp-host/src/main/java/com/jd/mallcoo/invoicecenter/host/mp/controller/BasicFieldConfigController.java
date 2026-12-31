package com.jd.mallcoo.invoicecenter.host.mp.controller;

import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.host.mp.Permission;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdPageRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.ChangeStatusRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.SaveBasicFieldConfigRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.SaveMallInvoiceFieldSetRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.SyncProductFieldSetRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.response.BasicFieldConfigDto;
import com.jd.mallcoo.invoicecenter.mp.contract.response.MallInvoiceFieldSetDto;
import com.jd.mallcoo.invoicecenter.mp.core.service.BasicFieldConfigService;
import com.jd.mallcoo.invoicecenter.mp.core.service.MallInvoiceFieldSetService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author : penghaiqing3
 * @date : 2024/03/21 14:20
 * @desc : 开票字段数据配置
 */
@RestController
@Api(tags = "开票字段数据配置")
@RequestMapping("BasicFieldConfig")
public class BasicFieldConfigController {

    @Autowired
    private BasicFieldConfigService basicFieldConfigService;

    @Autowired
    private MallInvoiceFieldSetService mallInvoiceFieldSetService;


    //region 开票字段维护
    /**
     * 分页获取基础数据配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getBasicFieldConfigPage")
    @ApiOperation("分页获取基础数据配置")
    @CheckPermission(Permission.BasicDataConfig)
    public BizResult<Pager<BasicFieldConfigDto>> getBasicFieldConfigPage(@RequestBody BasePageRequest request) {
        return basicFieldConfigService.getBasicFieldConfigPage(request);
    }

    /**
     * 删除配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/delBasicFieldConfing")
    @ApiOperation("删除配置")
    @CheckPermission(Permission.BasicDataConfig)
    public BizResult delBasicFieldConfing(@RequestBody ChangeStatusRequest<Long> request) {
        return basicFieldConfigService.delBasicConfig(request);
    }

    /**
     * 查询基础配置信息
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getBasicFieldConfig")
    @ApiOperation("查询基础配置信息")
    public BizResult<BasicFieldConfigDto> getBasicFieldConfig(@RequestBody BaseIdRequest<Long> request) {
        return basicFieldConfigService.getBasicFieldConfig(request);
    }


    /**
     * 保存基础配置信息
     * @param request
     * @return
     */
    @PostMapping(value = "/saveBasicFieldConfig")
    @ApiOperation("保存基础配置信息")
    @CheckPermission(Permission.BasicDataConfig)
    public BizResult saveBasicFieldConfig(@RequestBody SaveBasicFieldConfigRequest request) {
        return basicFieldConfigService.saveBasicFieldConfig(request);
    }
    //endregion

    //region 商场开票字段维护
    /**
     * 获取商场开票字段配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getMallInvoiceFieldSetList")
    @ApiOperation("获取商场开票字段配置")
    //@CheckPermission(Permission.MallInvoiceFieldsManager)
    public BizResult<Pager<MallInvoiceFieldSetDto>> getMallInvoiceFieldSetList(@RequestBody BaseMallIdPageRequest request) {
        return mallInvoiceFieldSetService.getMallInvoiceFieldSetList(request);
    }

    /**
     * 删除配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/delMallInvoiceFieldSet")
    @ApiOperation("删除配置")
    @CheckPermission(Permission.MallInvoiceFieldsManager)
    public BizResult delMallInvoiceFieldSet(@RequestBody ChangeStatusRequest<Long> request) {
        return mallInvoiceFieldSetService.delMallInvoiceFieldSet(request);
    }

    /**
     * 查询商场配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getMallInvoiceFieldSet")
    @ApiOperation("查询基础配置信息")
    public BizResult<MallInvoiceFieldSetDto> getMallInvoiceFieldSet(@RequestBody BaseIdRequest<Long> request) {
        return mallInvoiceFieldSetService.getMallInvoiceFieldSet(request);
    }


    /**
     * 保存基础配置信息
     * @param request
     * @return
     */
    @PostMapping(value = "/saveMallInvoiceFieldSet")
    @ApiOperation("保存基础配置信息")
    @CheckPermission(Permission.MallInvoiceFieldsManager)
    public BizResult saveBasicFieldConfig(@RequestBody SaveMallInvoiceFieldSetRequest request) {
        return mallInvoiceFieldSetService.saveMallInvoiceFieldSet(request);
    }
    //endregion

    @PostMapping(value = "/syncProductFieldSet")
    @ApiOperation("同步商场配置字段")
    public BizResult syncProductFieldSet(@RequestBody SyncProductFieldSetRequest request) {
        return mallInvoiceFieldSetService.syncProductFieldSet(request);
    }

    @PostMapping(value = "/copyMallFieldSet")
    @ApiOperation("同步生产环境商场配置字段")
    public BizResult copyMallFieldSet(@RequestBody SyncProductFieldSetRequest request) {
        return mallInvoiceFieldSetService.syncProductMallFieldSet(request);
    }

    @PostMapping(value = "/syncAllFieldSet")
    @ApiOperation("同步开票配置字段")
    public BizResult syncAllFieldSet(@RequestBody SyncProductFieldSetRequest request) {
        return mallInvoiceFieldSetService.syncAllFieldSet(request);
    }


}
