package com.jd.mallcoo.crm.web.controllers;

import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.openapi.contract.MergeMemberRequest;
import com.jd.mallcoo.crm.openapi.contract.RiskUserAuditHistoryInsertRequest;
import com.jd.mallcoo.crm.openapi.contract.RiskUserRecordInsertDTORequest;
import com.jd.mallcoo.crm.openapi.contract.UpdateMemberCardLevelRequest;
import com.jd.mallcoo.crm.service.MemberService;
import com.jd.mallcoo.crm.service.UserActiveService;
import com.jd.mallcoo.crm.service.UserService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.micrometer.core.annotation.Timed;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author zzc
 */
@RestController
@RequestMapping
@Validated
@Api(tags = "会员")
public class MemberController {

    @Autowired
    private MemberService memberService;
    @Autowired
    private UserActiveService userActiveService;
    @Autowired
    private UserService userService;

    @Timed(value = "register", longTask = true)
    @ApiOperation("用户注册")
    @PostMapping("/register")

    public BizResult<MemberDTO> register(@RequestBody RegisterRequest request) {
        BizResult<MemberDTO> res = new BizResult<>();
        MemberDTO dto = memberService.register(request);
        res.setData(dto);
        return res;
    }

    @Timed(value = "updateMember", longTask = true)
    @ApiOperation("会员更新")
    @PostMapping("/updateMember")
    public BizResult<Boolean> updateMember(@RequestBody UpdateMemberRequest request) {
        BizResult<Boolean> res = new BizResult<>();
        res.data = memberService.updateMember(request);
        return res;
    }

    @Timed(value = "getMember", longTask = true)
    @ApiOperation("会员查询")
    @PostMapping("/getMember")
    public BizResult<MemberDTO> getMember(@RequestBody GetMemberRequest request) {
        return memberService.getMember(request);
    }

    @Timed(value = "getMemberWithUserInfo", longTask = true)
    @ApiOperation("会员查询")
    @PostMapping("/getMemberWithUserInfo")
    public BizResult<MemberWithUserInfoDTO> getMemberWithUserInfo(@RequestBody GetMemberWithUserInfoRequest request) {
        return memberService.getMember(request);
    }

    @ApiOperation("卡样列表")
    @PostMapping("/getMemberCardConfigs")
    public BizResult<List<MemberCardConfigDTO>> getMemberCardConfigs(@RequestBody GetMemberCardConfigsRequest request) {
        BizResult<List<MemberCardConfigDTO>> res = new BizResult<>();
        List<MemberCardConfigDTO> memberCardConfigs = memberService.getMemberCardConfigs(request);
        res.data = memberCardConfigs;
        return res;
    }

    @ApiOperation("更改手机号")
    @PostMapping("/changeUserMobile")
    public BizResult<Boolean> changeUserMobile(@RequestBody ChangeUserMobileRequest request) {
        BizResult<Boolean> res = new BizResult<>();
        res.data = memberService.changeUserMobile(request);
        return res;
    }

    @Timed(value = "getGradeRecords", longTask = true)
    @ApiOperation("获取会员升降级记录")
    @PostMapping("/getGradeRecords")
    public BizResult<List<GradeRecordDTO>> getGradeRecords(@RequestBody GetGradeRecordsRequest request) {
        BizResult<List<GradeRecordDTO>> res = new BizResult<>();
        res.data = memberService.getGradeRecordList(request);
        return res;
    }

    @Timed(value = "addUserActive", longTask = true)
    @ApiOperation("新增用户激活记录")
    @PostMapping("/addUserActive")
    public BizResult<Boolean> addUserActive(@RequestBody @Validated AddUserActiveRequest request) {
        return userActiveService.insert(request);
    }

    @Timed(value = "changeUserMobileCheck", longTask = true)
    @ApiOperation("检查新手机号是否已使用")
    @PostMapping("/changeUserMobileCheck")
    public BizResult<Boolean> changeUserMobileCheck(@RequestBody ChangeUserMobileCheckRequest request) {
        BizResult<Boolean> res = new BizResult<>();
        res.data = memberService.changeUserMobileCheck(request);
        return res;
    }

    @ApiOperation("注销接口")
    @PostMapping("/logOfMember")
    public BizResult<Boolean> logOfMember(@RequestBody LogOffMemberRequest request) {
        return memberService.logOff(request);
    }

    @Timed(value = "markRiskUser", longTask = true)
    @PostMapping("/markRiskUser")
    @ApiOperation("标记风险用户进入待审核列表")
    public BizResult markRiskUser(@RequestBody @Validated RiskUserAuditHistoryInsertRequest request) {
        return userService.markRiskUser(request);
    }

    @Timed(value = "riskuserInsert", longTask = true)
    @PostMapping("/riskuserInsert")
    @ApiOperation("新增异常用户")
    public BizResult riskuserInsert(@RequestBody @Validated RiskUserRecordInsertDTORequest request) {
        return userService.riskuserInsert(request);
    }

    @PostMapping("getLastGradeRecord")
    @ApiOperation("查询用户最近一条等级变更记录")
    public BizResult<GradeRecordDTO> getLastGradeRecord(@RequestBody @Validated GetGradeRecordsRequest request) {
        return memberService.getLastGradeRecord(request);
    }

    @PostMapping("/getbyuserid")
    @ApiOperation("按UserId查询用户简要信息")
    public BizResult<UserSimple2DTO> getUserSimple(@RequestBody @Validated GetUserRequest request) {
        UserSimple2DTO userSimple = userService.getSimple(request.getUserId(), request.getProjectId());
        return new BizResult<>(userSimple);
    }

    @PostMapping("/updateMemberCardLevel")
    @ApiOperation("会员工具-调整会员等级")
    public BizResult<?> updateMemberCardLevel(@RequestBody UpdateMemberCardLevelRequest request) {
        return memberService.updateMemberCardLevel(request);
    }

    @PostMapping("/mergeMember")
    @ApiOperation("会员工具-合并会员")
    public BizResult<MemberWithUserInfoDTO> mergeMember(@RequestBody MergeMemberRequest request) {
        return memberService.mergeMember(request);
    }
}
