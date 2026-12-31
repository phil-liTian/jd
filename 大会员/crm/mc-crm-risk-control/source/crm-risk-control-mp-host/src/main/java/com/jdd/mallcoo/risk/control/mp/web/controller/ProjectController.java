package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.mp.service.ProjectService;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.ProjectSimpleDTO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
@Api(tags = "项目")
@RestController
@Validated
public class ProjectController {

    @Autowired
    private ProjectService projectService;

    @GetMapping("/project/simplelist")
    @ApiOperation("查询集团下的项目简要信息列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = true)
    })
    @CheckPermission
    public BizResult<List<ProjectSimpleDTO>> getSimpleProjects(@RequestParam Long groupId) {
        return new BizResult<>(projectService.getSimpleProjects(groupId));
    }
}
