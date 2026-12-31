package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.response.dto.MemberGradingMessageSettingDTO;
import com.jd.mallcoo.crm.mp.service.MemberGradingMessageSettingService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;
import javax.validation.constraints.Min;

/**
 * 会员升降级提醒设置
 *
 * @author zhangzhengping
 * @date 2021-12-24
 */
@RestController
@Api(tags = "降保级提醒设置")
@CheckMaint("XTCRM3.0")
public class MemberGradingMessageSettingController {
    @Resource
    private MemberGradingMessageSettingService memberGradingMessageSettingService;

    /**
     * 查询会员池的会员降级提醒设置
     *
     * @param businessPoolId 会员池id
     * @return
     */
    @GetMapping("/membergradingmessagesetting/getdesetting")
    @CheckPermission
    @ApiOperation("查询降级提醒设置")
    @ApiImplicitParam(dataType = "query", name = "businessPoolId", value = "会员池id", required = true)
    public BizResult<MemberGradingMessageSettingDTO> getDeSetting(@RequestParam @Min(1) Long businessPoolId) {
        MemberGradingMessageSettingDTO setting = memberGradingMessageSettingService.getDeSetting(businessPoolId);
        return new BizResult<>(setting);
    }

    /**
     * 查询会员池的会员保级提醒设置
     *
     * @param businessPoolId 会员池id
     * @return
     */
    @GetMapping("/membergradingmessagesetting/getgradingsetting")
    @CheckPermission
    @ApiOperation("查询降级提醒设置")
    @ApiImplicitParam(dataType = "query", name = "businessPoolId", value = "会员池id", required = true)
    public BizResult<MemberGradingMessageSettingDTO> getGradingSetting(@RequestParam @Min(1) Long businessPoolId) {
        MemberGradingMessageSettingDTO setting = memberGradingMessageSettingService.getGradingSetting(businessPoolId);
        return new BizResult<>(setting);
    }

//    /**
//     * 新增或更新降级提醒
//     *
//     * @param request 新增或更新参数
//     * @return
//     */
//    @PostMapping("/membergradingmessagesetting/insertorupdatede")
//    @CheckPermission(PermissionList.GRADE_CHANGE_RULE_EDIT)
//    @ApiOperation("新增或更新降级提醒")
//    public BizResult insertOrUpdateDe(@RequestBody @Validated MemberGradingMessageSettingRequest request, @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
//        MemberGradingMessageSettingParam param = memberGradingMessageSettingService.toParam(request, GradeTypeEnum.DEGRADE);
//        boolean success = memberGradingMessageSettingService.insertUpdate(groupId, projectId, param);
//        return new BizResult(success);
//    }
//
//    /**
//     * 新增或更新保级提醒
//     *
//     * @param request 新增或更新参数
//     * @return
//     */
//    @PostMapping("/membergradingmessagesetting/insertorupdategrading")
//    @CheckPermission(PermissionList.GRADE_CHANGE_RULE_EDIT)
//    @ApiOperation("新增或更新保级提醒")
//    public BizResult insertOrUpdateGrading(@RequestBody @Validated MemberGradingMessageSettingRequest request, @RequestHeader Long groupId, @RequestHeader(required = false) Long projectId) {
//        MemberGradingMessageSettingParam param = memberGradingMessageSettingService.toParam(request, GradeTypeEnum.GRADING);
//        boolean success = memberGradingMessageSettingService.insertUpdate(groupId, projectId, param);
//        return new BizResult(success);
//    }
}
