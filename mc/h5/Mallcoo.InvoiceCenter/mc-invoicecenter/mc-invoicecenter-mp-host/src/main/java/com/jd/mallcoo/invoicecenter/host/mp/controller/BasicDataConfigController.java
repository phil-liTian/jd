package com.jd.mallcoo.invoicecenter.host.mp.controller;

import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.common.enums.CommonEnum;
import com.jd.mallcoo.invoicecenter.host.mp.Permission;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.*;
import com.jd.mallcoo.invoicecenter.mp.contract.response.*;
import com.jd.mallcoo.invoicecenter.mp.core.service.BasicDataConfigService;
import com.jd.mallcoo.invoicecenter.mp.core.service.InvoceConfigService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Comparator;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 14:20
 * @desc : 基础数据配置
 */
@RestController
@Api(tags = "基础数据配置")
@RequestMapping("BasicDataConfig")
public class BasicDataConfigController {

    @Autowired
    private BasicDataConfigService basicDataConfigService;

    /**
     * 分页获取基础数据配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getBasicDataConfigPage")
    @ApiOperation("分页获取基础数据配置")
    @CheckPermission(Permission.BasicDataConfig)
    public BizResult<Pager<BasicDataConfigDto>> getBasicDataConfigPage(@RequestBody BasicDataConfigPageRequest request) {
        return basicDataConfigService.getBasicDataConfigPage(request);
    }

    /**
     * 删除配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/delBasicDataConfing")
    @ApiOperation("删除配置")
    @CheckPermission(Permission.BasicDataConfig)
    public BizResult delBasicDataConfing(@RequestBody ChangeStatusRequest<Long> request) {
        return basicDataConfigService.delBasicConfig(request);
    }

    /**
     * 查询基础配置信息
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getBasicDataConfig")
    @ApiOperation("查询基础配置信息")
    public BizResult<BasicDataConfigDto> getBasicDataConfig(@RequestBody BaseIdRequest<Long> request) {
        return basicDataConfigService.getBasicDataConfig(request);
    }


    /**
     * 保存基础配置信息
     * @param request
     * @return
     */
    @PostMapping(value = "/saveBasicDataConfig")
    @ApiOperation("保存基础配置信息")
    @CheckPermission(Permission.BasicDataConfig)
    public BizResult saveBasicDataConfig(@RequestBody SaveBasicDataConfigRequest request) {
        return basicDataConfigService.saveBasicDataConfig(request);
    }

    /**
     * 查询基础配置信息
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getBasicDataConfigList")
    @ApiOperation("查询基础配置信息")
    public BizResult<List<BasicDataConfigSimpleDto>> getBasicDataConfigList(@RequestBody BasicDataConfigListRequest request) {
        return basicDataConfigService.getBasicDataConfigList(request);
    }
}
