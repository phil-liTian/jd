package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.GetMCConfigsByProjectRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberCardConfigInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberCardConfigUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberCardConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberCardConfigWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigInsertParam;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigUpdateParam;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigWrapper;
import com.jd.mallcoo.crm.mp.objmapping.MemberCardConfigMapping;
import com.jd.mallcoo.crm.mp.service.MemberCardConfigService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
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
 * 会员等级控制器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-31
 */
@RestController
@Api(tags = "会员等级")
@CheckMaint("XTCRM3.0")
public class MemberCardConfigController {

    @Resource
    private MemberCardConfigService memberCardConfigService;

    /**
     * 查询会员等级
     *
     * @param id 会员等级id
     * @return
     */
    @GetMapping("/membercardconfig")
    @CheckPermission(PermissionList.MEMBER_CARD_CONFIG_EDIT)
    @ApiOperation("查询会员等级")
    @ApiImplicitParam(dataType = "query", name = "id", value = "会员等级id", required = true)
    public BizResult<MemberCardConfigDTO> getById(@RequestParam Long id) {
        MemberCardConfig config = memberCardConfigService.getNormalById(id);
        MemberCardConfigDTO dto = MemberCardConfigMapping.INSTANCE.toDTO(config);
        return new BizResult<>(dto);
    }

    /**
     * 新增会员等级
     *
     * @param request 新增参数
     * @return
     */
    @PostMapping("/membercardconfig/insert")
    @CheckPermission(PermissionList.MEMBER_CARD_CONFIG_EDIT)
    @ApiOperation("新增会员等级")
    public BizResult<Long> insert(@RequestBody @Validated MemberCardConfigInsertRequest request, @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
        MemberCardConfigInsertParam param = MemberCardConfigMapping.INSTANCE.toParam(request);
        return memberCardConfigService.insert(groupId, projectId, param);
    }

    /**
     * 更新会员等级
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("/membercardconfig/update")
    @CheckPermission(PermissionList.MEMBER_CARD_CONFIG_EDIT)
    @ApiOperation("更新会员等级")
    public BizResult<Boolean> update(@RequestBody @Validated MemberCardConfigUpdateRequest request, @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
        MemberCardConfigUpdateParam param = MemberCardConfigMapping.INSTANCE.toParam(request);
        boolean update = memberCardConfigService.update(groupId, projectId, param);
        return new BizResult(update);
    }

    /**
     * 删除会员等级
     *
     * @param id 会员等级id
     * @return
     */
    @GetMapping("/membercardconfig/delete")
    @CheckPermission(PermissionList.MEMBER_CARD_CONFIG_DELETE)
    @ApiOperation("删除会员等级")
    @ApiImplicitParam(dataType = "query", name = "id", value = "会员等级id", required = true)
    public BizResult<Boolean> delete(@RequestParam Long id, @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
        boolean success = memberCardConfigService.delete(groupId, projectId, id);
        return new BizResult(success);
    }

    /**
     * 查询会员池下的会员等级配置
     *
     * @param businessPoolId 会员池id
     * @return
     */
    @GetMapping("/membercardconfig/bypoolid")
    @CheckPermission
    @ApiOperation("查询会员池下的会员等级配置")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "businessPoolId", value = "会员池id", required = true),
            @ApiImplicitParam(dataType = "query", name = "bizStatus", value = "状态，1-正常，3-删除", required = false)
    })
    public BizResult<List<MemberCardConfigDTO>> getSimpleConfigs(@RequestParam Long businessPoolId, @RequestParam(required = false) Integer bizStatus) {
        List<MemberCardConfig> configs = memberCardConfigService.getByBusinessPoolId(businessPoolId, bizStatus);
        List<MemberCardConfigDTO> dto = MemberCardConfigMapping.INSTANCE.toDTO(configs);

        return new BizResult<>(dto);
    }

    /**
     * 查询会员池下已删除的会员等级配置
     *
     * @param businessPoolId 会员池id
     * @return
     */
    @GetMapping("/membercardconfig/deleted/bypoolid")
    @CheckPermission
    @ApiOperation("查询会员池下已删除的会员等级配置")
    @ApiImplicitParam(dataType = "query", name = "businessPoolId", value = "会员池id", required = true)
    public BizResult<List<MemberCardConfigDTO>> getDeletedSimpleConfigs(@RequestParam Long businessPoolId) {
        List<MemberCardConfig> configs = memberCardConfigService.getDeletedByBusinessPoolId(businessPoolId);
        List<MemberCardConfigDTO> dto = MemberCardConfigMapping.INSTANCE.toDTO(configs);

        return new BizResult<>(dto);
    }

    /**
     * 查询集团下的会员池以及会员池的会员等级配置
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    @GetMapping("/membercardconfig/bygroupid")
    @CheckPermission
    @ApiOperation("查询集团下的会员池以及会员池的会员等级配置")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = false),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    public BizResult<List<MemberCardConfigWrapperDTO>> getAllConfigs(@RequestParam(required = false) @Min(0) Long groupId,
                                                                     @RequestParam(required = false) @Min(0) Long projectId) {
        List<MemberCardConfigWrapper> configs = memberCardConfigService.getMemberPoolInclude(groupId, projectId);
        List<MemberCardConfigWrapperDTO> dto = MemberCardConfigMapping.INSTANCE.toWrapperDTO(configs);

        return new BizResult<>(dto);
    }

    /**
     * 查询项目下的所有可用会员等级
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/membercardconfig/getlist/byprojectid")
    @CheckPermission
    @ApiOperation("查询项目下的所有可用会员等级")
    public BizResult<List<MemberCardConfigDTO>> getListByProjectId(@RequestBody @Validated GetMCConfigsByProjectRequest request) {
        return memberCardConfigService.getListByProjectId(request);
    }
}
