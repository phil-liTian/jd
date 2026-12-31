package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.GetMallListByQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.ProjectMapping;
import com.jd.mallcoo.crm.mp.service.ProjectService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.validation.constraints.Min;
import java.util.List;

/**
 * 项目控制器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@RestController
@Api(tags = "项目")
@CheckMaint("XTCRM3.0")
public class ProjectController {

    @Resource
    private ProjectService projectService;

    /**
     * 查询项目（包含集团名称、会员池名称、积分池名称）
     *
     * @param id 项目id
     * @return
     */
    @GetMapping("/project/wrap")
    @CheckPermission
    @ApiOperation("查询项目（包含集团名称、会员池名称、积分池名称）")
    @ApiImplicitParam(paramType = "query", name = "id", value = "项目id")
    public BizResult<ProjectWrapperDTO> getProject(@RequestParam @Min(1) Long id) {
        ProjectWrapper projectWrapper = projectService.getWrapperProject(id);
        ProjectWrapperDTO response = ProjectMapping.INSTANCE.toWrapperResponse(projectWrapper);

        return new BizResult<>(response);
    }

    /**
     * 新建项目
     *
     * @param request 新建项目参数
     */
    @PostMapping("/project/insert")
    @CheckPermission(PermissionList.PROJECT_EDIT)
    @ApiOperation("新建项目")
    public BizResult insert(@RequestBody @Validated ProjectInsertRequest request) {
        ProjectInsertParam param = ProjectMapping.INSTANCE.toInsertParam(request);
        return projectService.insert(param);
    }

    /**
     * 查询集团下的项目列表
     *
     * @param groupId 集团id
     * @return
     */
    @GetMapping("/project/baselist/bygroup")
    @CheckPermission
    @ApiOperation("查询集团下的项目列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = false),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    public BizResult<List<ProjectBaseDTO>> listBaseProjects(@RequestParam(required = false) Long groupId, Long projectId) {
        if (groupId == null && projectId == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团Id和项目Id不能同时为空");
        }
        List<ProjectBase> projects = projectService.listSimpleProjects(groupId, null, null);
        List<ProjectBaseDTO> data = ProjectMapping.INSTANCE.toDTO(projects);

        return new BizResult<>(data);
    }

    /**
     * 查询集团下没有被分配业务池的项目集合
     *
     * @param groupId          集团id
     * @param businessPoolType 未被分配的业务池类型
     * @param businessPoolId   业务池id
     * @return
     */
    @GetMapping("/project/baselist/bygroup/exclude")
    @CheckPermission(PermissionList.PROJECT_LIST)
    @ApiOperation("查询集团下没有被分配业务池的项目集合")
    @ApiImplicitParams({
            @ApiImplicitParam(paramType = "query", name = "groupId", value = "集团id", required = true),
            @ApiImplicitParam(paramType = "query", name = "businessPoolType", value = "未被分配的业务池类型，取值：1-会员池,2-积分池,3-会员积分池", required = true, allowableValues = "1,2,3"),
            @ApiImplicitParam(paramType = "query", name = "businessPoolId", value = "业务池id")
    })
    public BizResult<List<ProjectBaseDTO>> listBaseProjects(@RequestParam @Min(1) Long groupId, @RequestParam @InList(value = {1, 2, 3}) Integer businessPoolType, @RequestParam(required = false) Long businessPoolId) {
        List<ProjectBase> projects = projectService.listSimpleProjects(groupId, businessPoolType, businessPoolId);
        List<ProjectBaseDTO> data = ProjectMapping.INSTANCE.toDTO(projects);

        return new BizResult<>(data);
    }

    /**
     * 查询所有项目
     *
     * @return
     */
    @GetMapping("project/baselist/all")
    @CheckPermission
    @ApiOperation("查询所有项目")
    public BizResult<List<ProjectBaseDTO>> listAllBaseProjects() {
        List<ProjectBase> projects = projectService.listAllSimpleProjects();
        List<ProjectBaseDTO> data = ProjectMapping.INSTANCE.toDTO(projects);
        return new BizResult<>(data);
    }

    /**
     * 分页查询项目集合
     *
     * @param request 分页查询参数
     * @return
     */
    @PostMapping("/projects/page")
    @CheckPermission(PermissionList.PROJECT_LIST)
    @ApiOperation("分页查询项目集合")
    public BizResult<Page<ProjectSimpleDTO>> listSimpleProjects(@RequestBody @Validated ProjectPageQueryRequest request) {
        ProjectSimplePageParam param = ProjectMapping.INSTANCE.toPageParam(request);
        Page<ProjectSimple> data = projectService.listSimpleProjects(param);
        Page<ProjectSimpleDTO> response = ProjectMapping.INSTANCE.toPageResponse(data);

        return new BizResult<>(response);
    }

    /**
     * 更新项目基础信息
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("/project/baseupdate")
    @CheckPermission(PermissionList.PROJECT_EDIT)
    @ApiOperation("更新项目基础信息")
    public BizResult update(@RequestBody @Validated ProjectUpdateRequest request) {
        ProjectUpdateParam param = ProjectMapping.INSTANCE.toParam(request);
        return projectService.update(param);
    }

    @ApiOperation("根据条件查询所有商场信息")
    @CheckPermission(PermissionList.PROJECT_LIST)
    @PostMapping("/projects/getMallListByQuery")
    public BizResult<Page<GroupProjectDTO>> getMallListByQuery(@RequestBody GetMallListByQueryRequest request) {
        GetMallListByQueryParam param = ProjectMapping.INSTANCE.toListQueryParam(request);
        var response = projectService.getMallListByQuery(param);
        return new BizResult<>(response);
    }
}
