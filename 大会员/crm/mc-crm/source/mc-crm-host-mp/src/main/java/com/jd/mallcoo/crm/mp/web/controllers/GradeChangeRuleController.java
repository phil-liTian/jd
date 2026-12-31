package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.GradeChangeRuleUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeChangeAvailableConditionDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeChangeRuleWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.GradeChangeAvailableCondition;
import com.jd.mallcoo.crm.mp.domain.GradeChangeRuleUpdateParam;
import com.jd.mallcoo.crm.mp.domain.GradeChangeRuleWrapper;
import com.jd.mallcoo.crm.mp.objmapping.GradeChangeRuleMapping;
import com.jd.mallcoo.crm.mp.service.GradeChangeRuleService;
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
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 会员升降级规则控制器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-31
 */
@RestController
@Api(tags = "会员升降级规则")
@CheckMaint("XTCRM3.0")
public class GradeChangeRuleController {

    /**
     * 查询会员池升降级规则
     *
     * @param memberPoolId 会员池id
     * @param projectId    项目Id
     * @return
     */
    @GetMapping("/gradechangerule/bymemberpoolid")
    @CheckPermission
    @ApiOperation("查询会员池升降级规则")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "memberPoolId", value = "会员池id", required = true),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    public BizResult<List<GradeChangeRuleWrapperDTO>> getByMemberPoolId(@RequestParam @Min(1) Long memberPoolId, Long projectId) {
        List<GradeChangeRuleWrapper> rules = gradeChangeRuleService.listByMemberPoolId(memberPoolId, projectId);

        List<GradeChangeRuleWrapperDTO> dto = GradeChangeRuleMapping.INSTANCE.toDTO(rules);

        return new BizResult<>(dto);
    }

    @Resource
    private GradeChangeRuleService gradeChangeRuleService;

    /**
     * 更新会员升降级规则
     *
     * @param request 更新会员升降级规则参数
     * @return
     */
    @PostMapping("/gradechangerule/update")
    @CheckPermission(PermissionList.GRADE_CHANGE_RULE_EDIT)
    @ApiOperation("更新会员升降级规则")
    public BizResult<Boolean> update(@RequestBody @Validated List<GradeChangeRuleUpdateRequest> request, @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
        List<GradeChangeRuleUpdateParam> params = GradeChangeRuleMapping.INSTANCE.toParams(request);
        boolean success = gradeChangeRuleService.update(groupId, projectId, params);
        return new BizResult<>(success);
    }

    /**
     * 删除会员升降级规则
     *
     * @param id 会员升降级规则id
     * @return
     */
    @GetMapping("/gradechangerule/delete")
    @CheckPermission(PermissionList.GRADE_CHANGE_RULE_EDIT)
    @ApiOperation("删除会员升降级规则")
    @ApiImplicitParam(dataType = "query", name = "id", value = "会员升降级规则id", required = true)
    public BizResult<Boolean> delete(@RequestParam @Min(1) Long id, @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
        boolean success = gradeChangeRuleService.deleteBizById(groupId, projectId, id);
        return new BizResult<>(success);
    }

    /**
     * 删除会员升降级条件
     *
     * @param gradeConditionId 会员升降级条件id
     * @return
     */
    @GetMapping("/gradechangerule/gradecondition/delete")
    @CheckPermission(PermissionList.GRADE_CHANGE_RULE_EDIT)
    @ApiOperation("删除会员升降级条件")
    @ApiImplicitParam(dataType = "query", name = "gradeConditionId", value = "会员升降级条件id", required = true)
    public BizResult deleteGradeCondition(@RequestParam @Min(1) Long gradeConditionId, @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
        return gradeChangeRuleService.deleteGradeConditionBizById(groupId, projectId, gradeConditionId);
    }

    /**
     * 查询升降级时间条件列表
     *
     * @param gradeChangeType 升降级类型，1-升级，2-降级
     * @return
     */
    @GetMapping("/gradechangerule/timecondition")
    @CheckPermission
    @ApiOperation("查询升降级时间条件列表")
    @ApiImplicitParam(dataType = "query", name = "gradeChangeType", value = "升降级类型，1-升级，2-降级", required = true)
    public BizResult<List<GradeChangeAvailableConditionDTO>> listGradeChangeTimeCondition(@RequestParam @NotNull Integer gradeChangeType) {
        List<GradeChangeAvailableCondition> conditions = gradeChangeRuleService.listGradeChangeTimeCondition(gradeChangeType);
        List<GradeChangeAvailableConditionDTO> dto = GradeChangeRuleMapping.INSTANCE.toConditionDTO(conditions);

        return new BizResult<>(dto);
    }

    /**
     * 查询升降级内容条件列表
     *
     * @param gradeChangeType 升降级类型，1-升级，2-降级
     * @return
     */
    @GetMapping("/gradechangerule/contentcondition")
    @CheckPermission
    @ApiOperation("查询升降级内容条件列表")
    @ApiImplicitParam(dataType = "query", name = "gradeChangeType", value = "升降级类型，1-升级，2-降级", required = true)
    public BizResult<List<GradeChangeAvailableConditionDTO>> listGradeChangeContentCondition(@RequestParam @NotNull Integer gradeChangeType) {
        List<GradeChangeAvailableCondition> conditions = gradeChangeRuleService.listGradeChangeContentCondition(gradeChangeType);
        List<GradeChangeAvailableConditionDTO> dto = GradeChangeRuleMapping.INSTANCE.toConditionDTO(conditions);

        return new BizResult<>(dto);
    }
}
