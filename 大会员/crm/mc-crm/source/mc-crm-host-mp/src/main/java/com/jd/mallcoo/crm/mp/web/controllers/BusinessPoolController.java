package com.jd.mallcoo.crm.mp.web.controllers;


import com.jd.mallcoo.crm.enums.BusinessPoolTypeEnum;
import com.jd.mallcoo.crm.mp.contract.request.BusinessPoolInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.BusinessPoolListQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.BusinessPoolPageQuery2Request;
import com.jd.mallcoo.crm.mp.contract.request.BusinessPoolUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.BusinessPoolMapping;
import com.jd.mallcoo.crm.mp.service.BusinessPoolService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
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
 * 业务池控制器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@RestController
@Api(tags = "业务池")
@CheckMaint("XTCRM3.0")
public class BusinessPoolController {

    @Resource
    private BusinessPoolService businessPoolService;

    /**
     * 新增业务池
     *
     * @param request 新增业务池参数
     */
    @PostMapping("/businesspool/insert")
    @ApiOperation("新增业务池")
    @CheckPermission(PermissionList.BUSINESS_POOL_INSERT)
    public BizResult insertBusinessPool(@RequestBody @Validated BusinessPoolInsertRequest request) {
        BusinessPoolTypeEnum businessPoolType = BusinessPoolTypeEnum.getEnum(request.getBusinessPoolType());
        boolean success = businessPoolService.insert(request.getGroupId(), request.getName(), businessPoolType, request.getRemark(), request.getProjectIds());
        return new BizResult(success);
    }

    /**
     * 更新业务池
     *
     * @param request 更新业务池参数
     */
    @PostMapping("/businesspool/update")
    @ApiOperation("更新业务池")
    @CheckPermission(PermissionList.BUSINESS_POOL_EDIT)
    public BizResult updateBusinessPool(@RequestBody @Validated BusinessPoolUpdateRequest request) {
        BusinessPoolTypeEnum businessPoolType = BusinessPoolTypeEnum.getEnum(request.getBusinessPoolType());

        businessPoolService.update(request.getId(), request.getName(), businessPoolType, request.getRemark(), request.getProjectIds());
        return new BizResult();
    }

    /**
     * 查询业务池详情（包含项目集合）
     *
     * @param id 业务池id
     * @return
     */
    @GetMapping("/businesspool")
    @ApiOperation("查询业务池详情（包含项目集合）")
    @ApiImplicitParam(dataType = "query", name = "id", value = "业务池id")
    @CheckPermission
    public BizResult<BusinessPoolWrapperDTO> getBusinessPoolWrapper(@RequestParam @Min(1) Long id) {
        BusinessPoolWrapper wrapperInfo = businessPoolService.getBusinessPoolWrapper(id);
        BusinessPoolWrapperDTO response = BusinessPoolMapping.INSTANCE.toWrapperDTO(wrapperInfo);

        return new BizResult<>(response);
    }

    /**
     * 通过项目id查询业务池详情（包含项目集合）
     *
     * @param projectId        项目id
     * @param businessPoolType 业务池类型
     * @return
     */
    @GetMapping("/businesspool/byprojectid")
    @ApiOperation("通过项目id查询业务池详情（包含项目集合）")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id"),
            @ApiImplicitParam(dataType = "query", name = "businessPoolType", value = "业务池类型，1-会员池，2-积分池")
    })
    @CheckPermission
    public BizResult<BusinessPoolWrapperDTO> getBusinessPoolWrapper(@RequestParam @Min(1) Long projectId, Integer businessPoolType) {
        BusinessPoolWrapper wrapperInfo = businessPoolService.getBusinessPoolWrapperByProjectId(projectId, businessPoolType);
        BusinessPoolWrapperDTO response = BusinessPoolMapping.INSTANCE.toWrapperDTO(wrapperInfo);

        return new BizResult<>(response);
    }

    /**
     * 分页查询业务池列表
     *
     * @param request 业务池列表查询参数
     * @return
     */
    @PostMapping("/businesspools/page")
    @ApiOperation("分页查询业务池列表")
    @CheckPermission(PermissionList.BUSINESS_POOL_LIST)
    public BizResult<Page<BusinessPoolSimpleDTO>> listBusinessPoolSimple(@RequestBody @Validated BusinessPoolListQueryRequest request) {
        BusinessPoolPageParam param = BusinessPoolMapping.INSTANCE.toParam(request);
        Page<BusinessPoolSimple> data = businessPoolService.listSimpleBusinessPools(param);

        List<BusinessPoolSimpleDTO> list = BusinessPoolMapping.INSTANCE.toSimpleDTO(data.getList());
        Page<BusinessPoolSimpleDTO> page = new Page<>(data.getPageIndex(), data.getPageSize(), data.getTotalCount(), list);

        return new BizResult<>(page);
    }

    /**
     * 分页查询会员池列表
     *
     * @param request 会员池列表查询参数
     * @return
     */
    @PostMapping("/businesspools/member/page")
    @ApiOperation("分页查询会员池列表")
    @CheckPermission(PermissionList.MEMBER_POOL_LIST)
    public BizResult<Page<BusinessPoolSimpleDTO>> listMemberBusinessPoolSimple(@RequestBody @Validated BusinessPoolListQueryRequest request) {
        BusinessPoolPageParam param = BusinessPoolMapping.INSTANCE.toParam(request);
        Page<BusinessPoolSimple> data = businessPoolService.listSimpleBusinessPools(param);

        List<BusinessPoolSimpleDTO> list = BusinessPoolMapping.INSTANCE.toSimpleDTO(data.getList());
        Page<BusinessPoolSimpleDTO> page = new Page<>(data.getPageIndex(), data.getPageSize(), data.getTotalCount(), list);

        return new BizResult<>(page);
    }

    /**
     * 查询集团下业务池集合（包含项目列表）
     *
     * @param groupId 集团id
     * @return
     */
    @GetMapping("/businesspools/group")
    @ApiOperation("查询集团下业务池集合（包含项目列表）")
    @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id")
    @CheckPermission
    public BizResult<List<BusinessPoolSimpleDTO>> listBusinessPoolSimple(@RequestParam @Min(1) Long groupId) {
        List<BusinessPoolSimple> businessPools = businessPoolService.listSimpleBusinessPools(groupId);
        List<BusinessPoolSimpleDTO> response = BusinessPoolMapping.INSTANCE.toSimpleDTO(businessPools);

        return new BizResult<>(response);
    }

    /**
     * 查询集团下业务池列表
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    @GetMapping("/businesspools/base/group")
    @ApiOperation("查询集团下业务池列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = false),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    @CheckPermission
    public BizResult<List<BusinessPoolSimple2DTO>> listBusinessPoolSimple2(@RequestParam(required = false) Long groupId, Long projectId) {
        List<BusinessPoolSimple2> businessPools = businessPoolService.listSimple2BusinessPools(groupId, projectId);
        List<BusinessPoolSimple2DTO> response = BusinessPoolMapping.INSTANCE.toSimple2DTO(businessPools);

        return new BizResult<>(response);
    }

    /**
     * 分页查询用户的业务池列表（包含会员等级、可用积分）
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/businesspool/getuserwrapperpool")
    @ApiOperation("用户的业务池列表（包含会员等级、可用积分）")
    @CheckPermission
    public BizResult<Page<BusinessPoolWrapper2DTO>> getPageIncludeCardLevelAndBonus(@RequestBody @Validated BusinessPoolPageQuery2Request request) {
        BusinessPoolPageQuery2Param param = BusinessPoolMapping.INSTANCE.toParam2(request);
        Page<BusinessPoolWrapper2> data = businessPoolService.getPageIncludeCardLevelAndBonus(param);

        Page<BusinessPoolWrapper2DTO> dto = BusinessPoolMapping.INSTANCE.toPage2(data);
        return new BizResult<>(dto);
    }
}
