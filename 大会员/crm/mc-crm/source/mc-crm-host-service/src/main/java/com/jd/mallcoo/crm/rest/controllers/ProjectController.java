package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.domain.GetMallListByQueryParam;
import com.jd.mallcoo.crm.objmapping.ProjectMapping;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.service.ProjectService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author zzc
 */
@RestController
@RequestMapping
@Api(tags = "项目api")
public class ProjectController {
    @Autowired
    private ProjectService projectService;

    @ApiOperation("通过集团Ids查询项目")
    @PostMapping("/getProjectByGroupIds")
    public BizResult<List<ProjectDTO>> getProjectByGroupIds(@RequestBody GetProjectByGroupIdsRequest request) {
        return projectService.getByGroupIds(request.getGroupIds());
    }

    @ApiOperation("通过集团id查询项目列表")
    @GetMapping("/getProjectsByGroupId")
    public BizResult<List<ProjectDTO>> getProjectsByGroupId(@RequestParam Long groupId) {
        List<Project> projects = projectService.getProjectsByGroupId(groupId);
        return new BizResult<>(ProjectMapping.INSTANCE.toDTO(projects));
    }

    @ApiOperation("查询单项目")
    @PostMapping("/getSingleProjectList")
    public BizResult<List<ProjectDTO>> getSingleProjectList(@RequestBody GetSingleProjectRequest request) {
        return projectService.getSingleProjectList();
    }

    @ApiOperation("查询所有商场信息")
    @PostMapping("/getAllMallList")
    public BizResult<List<ResProjectDTO>> getAllMallList() {
        return projectService.getAllMallList();
    }

    @ApiOperation("根据id查询所有商场信息")
    @PostMapping("/getMallListByIds")
    public BizResult<List<ResProjectDTO>> getMallListByIds(@RequestBody GetMallListByIdsRequest request) {
        return projectService.getMallListByIds(request.getMallIds());
    }

    @ApiOperation("根据条件查询所有商场信息")
    @PostMapping("/getMallListByQuery")
    public BizResult<Page<GroupProjectDTO>> getMallListByQuery(@RequestBody GetMallListByQueryRequest request) {
        GetMallListByQueryParam param = ProjectMapping.INSTANCE.toListQueryParam(request);
        var response = projectService.getMallListByQuery(param);
        return new BizResult<>(response);
    }

    @ApiOperation("根据id查询单个商场信息")
    @PostMapping("/getMallById")
    public BizResult<ResProjectDTO> getMallById(@RequestBody GetMallByIdRequest request) {
        return projectService.getMallById(request.getMallId());
    }

    @ApiOperation("根据id查询单个商户信息")
    @PostMapping("/getShopById")
    public BizResult<ShopDTO> getShopById(@RequestBody GetShopByIdRequest request) {
        return projectService.getShopById(request.getShopId());
    }

    @ApiOperation("根据id列表查询所有商户列表")
    @PostMapping("/getShopListByIds")
    public BizResult<List<ShopDTO>> getShopListByIds(@RequestBody GetShopListByIdsRequest request) {
        return projectService.getShopListByIds(request.getIds());
    }

    @ApiOperation("根据商场id列表和商户id列表查询商户列表")
    @PostMapping("/getShopListByMallIds")
    public BizResult<List<ShopDTO>> getShopListByMallIds(@RequestBody GetShopListByMallIdsRequest request) {
        return projectService.getShopListByMallIds(request.getMallIds(), request.getShopIds());
    }

    @ApiOperation("根据项目id查询项目")
    @GetMapping("/getProjectById")
    public BizResult<ProjectDTO> getProjectById(@RequestParam Long id) {
        return projectService.getProjectById(id);
    }
}
