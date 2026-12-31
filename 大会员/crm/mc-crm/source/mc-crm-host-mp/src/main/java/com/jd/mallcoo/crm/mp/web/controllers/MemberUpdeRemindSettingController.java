package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.mp.contract.request.MemberUpdeRemindSettingUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberGradingMessageSettingDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberUpdeRemindSettingDTO;
import com.jd.mallcoo.crm.mp.domain.MemberGradingMessageSettingParam;
import com.jd.mallcoo.crm.mp.domain.MemberUpdeRemindSettingUpdateParam;
import com.jd.mallcoo.crm.mp.domain.MemberUpdeRemindSettingWrapper;
import com.jd.mallcoo.crm.mp.objmapping.MemberUpdeRemindSettingMapping;
import com.jd.mallcoo.crm.mp.service.MemberGradingMessageSettingService;
import com.jd.mallcoo.crm.mp.service.MemberUpdeRemindSettingService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.validation.constraints.Min;

/**
 * 会员升降级提醒设置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
@RestController
@Api(tags = "会员升降级提醒设置")
@CheckMaint("XTCRM3.0")
public class MemberUpdeRemindSettingController {

    @Resource
    private MemberUpdeRemindSettingService memberUpdeRemindSettingService;

    @Resource
    private MemberGradingMessageSettingService memberGradingMessageSettingService;

    /**
     * 新增或更新升降级预提醒设置
     *
     * @param request 新增或更新参数
     * @return
     */
    @PostMapping("/memberupderemindsetting/insertorupdate")
    @CheckPermission(PermissionList.GRADE_CHANGE_RULE_EDIT)
    @ApiOperation("新增或更新升降级预提醒设置")
    public BizResult insertOrUpdate(@RequestBody @Validated MemberUpdeRemindSettingUpdateRequest request,  @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
        MemberUpdeRemindSettingUpdateParam param = MemberUpdeRemindSettingMapping.INSTANCE.toParam(request);

        boolean success = memberUpdeRemindSettingService.insertOrUpdate(groupId, projectId, param);
        //return new BizResult(success);
        MemberGradingMessageSettingParam paramDe = memberGradingMessageSettingService.toParam(request.getMemberDeMessageSettingRequest(), GradeTypeEnum.DEGRADE,request.getGroupId(),request.getMemberPoolId());
        boolean successDe = memberGradingMessageSettingService.insertUpdate(groupId, projectId, paramDe);


        MemberGradingMessageSettingParam paramGrading = memberGradingMessageSettingService.toParam(request.getMemberGradingMessageSettingRequest(), GradeTypeEnum.GRADING,request.getGroupId(),request.getMemberPoolId());
        boolean successGrading = memberGradingMessageSettingService.insertUpdate(groupId, projectId, paramGrading);

        return new BizResult(success&&successDe&&successGrading);
    }

    /**
     * 查询会员池的会员升降级预提醒设置
     *
     * @param businessPoolId 会员池id
     * @return
     */
    @GetMapping("/memberupderemindsetting/getbybusinesspoolid")
    @CheckPermission
    @ApiOperation("查询会员池的会员升降级预提醒设置")
    @ApiImplicitParam(dataType = "query", name = "businessPoolId", value = "会员池id", required = true)
    public BizResult<MemberUpdeRemindSettingDTO> getByBusinessPoolId(@RequestParam @Min(1) Long businessPoolId) {
        MemberUpdeRemindSettingWrapper setting = memberUpdeRemindSettingService.getByMemberPoolId(businessPoolId);
        MemberGradingMessageSettingDTO setting_de = memberGradingMessageSettingService.getDeSetting(businessPoolId);
        MemberGradingMessageSettingDTO setting_Grading = memberGradingMessageSettingService.getGradingSetting(businessPoolId);
        MemberUpdeRemindSettingDTO dto = MemberUpdeRemindSettingMapping.INSTANCE.toWrapperDTO(setting);
        dto.setMemberDeMessageSettingDTO(setting_de);
        dto.setMemberGradingMessageSettingDTO(setting_Grading);
        return new BizResult<>(dto);
    }
}
