package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.service.MemberService;
import com.jd.mallcoo.crm.service.UserActiveService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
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

    @ApiOperation("用户注册")
    @PostMapping("/register")
    public BizResult<MemberDTO> register(@RequestBody RegisterRequest request) {
        BizResult<MemberDTO> res = new BizResult<>();
        MemberDTO dto = memberService.register(request);
        res.setData(dto);
        return res;
    }

    @ApiOperation("会员更新")
    @PostMapping("/updateMember")
    public BizResult<Boolean> updateMember(@RequestBody UpdateMemberRequest request) {
        BizResult<Boolean> res = new BizResult<>();
        res.data = memberService.updateMember(request);
        return res;
    }

    @ApiOperation("会员资料更新")
    @PostMapping("/updateUserInfo")
    public BizResult<Boolean> updateUserInfo(@RequestBody @Validated UpdateUserInfoRequest request){
        BizResult<Boolean> res = new BizResult<>();
        res.data = memberService.updateUserInfo(request);
        return res;
    }

    @ApiOperation("会员查询")
    @PostMapping("/getMember")
    public BizResult<MemberDTO> getMember(@RequestBody GetMemberRequest request) {
        return memberService.getMember(request);
    }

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

    @ApiOperation("获取会员升降级记录")
    @PostMapping("/getGradeRecords")
    public BizResult<List<GradeRecordDTO>> getGradeRecords(@RequestBody GetGradeRecordsRequest request) {
        BizResult<List<GradeRecordDTO>> res = new BizResult<>();
        res.data = memberService.getGradeRecordList(request);
        return res;
    }

    @ApiOperation("新增用户激活记录")
    @PostMapping("/addUserActive")
    public BizResult<Boolean> addUserActive(@RequestBody AddUserActiveRequest request) {
        return userActiveService.insert(request);
    }

    @ApiOperation("检查新手机号是否已使用")
    @PostMapping("/changeUserMobileCheck")
    public BizResult<Boolean> changeUserMobileCheck(@RequestBody ChangeUserMobileCheckRequest request) {
        BizResult<Boolean> res = new BizResult<>();
        res.data = memberService.changeUserMobileCheck(request);
        return res;
    }

    @ApiOperation("注销")
    @PostMapping("/logOfMember")
    public BizResult<Boolean> logOfMember(@RequestBody LogOffMemberRequest request) {
        return memberService.logOff(request);
    }

    @ApiOperation("调整会员等级")
    @PostMapping("/changeMemberLevel")
    public BizResult changeMemberLevel(@Validated @RequestBody ChangeMemberLevelRequest request){
        return memberService.changeMemberLevel(request);
    }
}
