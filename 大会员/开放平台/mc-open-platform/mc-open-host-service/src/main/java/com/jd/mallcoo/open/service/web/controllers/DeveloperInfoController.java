package com.jd.mallcoo.open.service.web.controllers;

import com.jd.mallcoo.open.contract.service.GetDeveloperInfoListPageRequest;
import com.jd.mallcoo.open.contract.service.GetDeveloperInfoListRequest;
import com.jd.mallcoo.open.contract.service.GetDeveloperInfoRequest;
import com.jd.mallcoo.open.contract.service.dto.DeveloperInfoDTO;
import com.jd.mallcoo.open.contract.service.dto.DeveloperInfoSimDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mongo.open.service.DeveloperInfoService;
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
@Api(tags = "开发者管理")
@RestController
@RequestMapping("/developer")
public class DeveloperInfoController {

    @Autowired
    private DeveloperInfoService developerInfoService;

    @ApiOperation("查询分页列表")
    @PostMapping("/getDeveloperInfoPageList")
    public BizResult<Pager<DeveloperInfoSimDTO>> getPageList(@RequestBody @Validated GetDeveloperInfoListPageRequest request) {

        return developerInfoService.getPageList(request);
    }

    @ApiOperation("查询下拉列表")
    @PostMapping("/getDeveloperBriList")
    public BizResult<List<DeveloperInfoSimDTO>> getList(@RequestBody @Validated GetDeveloperInfoListRequest request) {

        return developerInfoService.getList(request);
    }

    @ApiOperation("查询详情")
    @PostMapping("/getDeveloperInfo")
    public BizResult<DeveloperInfoDTO> getDeveloperInfo(@RequestBody @Validated GetDeveloperInfoRequest request) {

        return developerInfoService.getDetail(request.getId());
    }

}
