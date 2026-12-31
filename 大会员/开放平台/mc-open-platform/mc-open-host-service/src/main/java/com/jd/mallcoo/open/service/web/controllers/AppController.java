package com.jd.mallcoo.open.service.web.controllers;

import com.jd.mallcoo.open.contract.service.GetAppListPageRequest;
import com.jd.mallcoo.open.contract.service.GetAppListRequest;
import com.jd.mallcoo.open.contract.service.GetAppRequest;
import com.jd.mallcoo.open.contract.service.dto.AppDTO;
import com.jd.mallcoo.open.contract.service.dto.AppSimDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mongo.open.service.AppService;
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

/**
 * @author zhangzhiheng19
 */
@Api(tags = "应用管理")
@RestController
@RequestMapping("/app")
public class AppController {

    @Autowired
    private AppService appService;

    @ApiOperation("查询分页列表")
    @PostMapping("/getAppPageList")
    public BizResult<Pager<AppSimDTO>> getAppPageList(@RequestBody @Validated GetAppListPageRequest request) {

        return appService.getPageList(request);
    }

    @ApiOperation("查询下拉列表")
    @PostMapping("/getAppBriList")
    public BizResult<List<AppSimDTO>> getAppBriList(@RequestBody @Validated GetAppListRequest request) {

        return appService.getBriList(request);
    }

    @ApiOperation("查询详情")
    @PostMapping("/getAppInfo")
    public BizResult<AppDTO> getAppInfo(@RequestBody @Validated GetAppRequest request) {

        return appService.getDetail(request);
    }

}
