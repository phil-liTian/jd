package com.jd.mallcoo.invitelease.host.open.controller;

import com.jd.mallcoo.invitelease.api.contract.base.CommonRequest;
import com.jd.mallcoo.invitelease.api.contract.base.GetUserAndMallCardResponse;
import com.jd.mallcoo.invitelease.api.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.api.contract.base.invite.*;
import com.jd.mallcoo.invitelease.api.contract.base.invite.ActivityInvitedUserResponse;
import com.jd.mallcoo.invitelease.api.contract.base.invite.InvitedUserResponse;
import com.jd.mallcoo.invitelease.api.contract.base.invite.WeChatInvitSuccessRequest;
import com.jd.mallcoo.invitelease.api.core.service.InviteService;
import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.common.enums.InviteActivityType;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.LoginUtil;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 邀请控制器
 */
@RestController
@RequestMapping("Invite/")
@Tag(name = "邀请接口", description = "邀请相关接口")
public class InviteController extends BaseController {

    @Autowired
    private InviteService inviteService;

    /**
     * 企微邀新成功
     */
    @PostMapping("WeChatInviteSuccess")
    @Operation(summary = "企微邀新成功", description = "企微邀新成功")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public ResponseModel<String> weChatInviteSuccess(@RequestBody WeChatInvitSuccessRequest request) {
        // TODO: 从认证上下文中获取用户ID
         long uid = LoginUtil.getUserId();
         request.setUID(uid);
        return inviteService.weChatInviteSuccess(request);
    }

    /**
     * 邀请付费会员成功逻辑
     */
    @PostMapping("InviteMemberPlueSuccess")
    @Operation(summary = "邀请付费会员成功", description = "邀请付费会员成功逻辑")
    @IgnoreResponseBodyAdvice
    public ResponseModel<String> inviteMemberPlueSuccess(@RequestBody InvitSuccessRequest request) {
        return inviteService.inviteMemberPlueSuccess(request);
    }

    /**
     * 获取邀请人的信息
     */
    @PostMapping("GetInvitedUser")
    @Operation(summary = "获取邀请人的信息", description = "获取邀请人的信息")
    @IgnoreResponseBodyAdvice
    public InvitedUserResponse getInvitedUser(@RequestBody InvitedUserRequest request) {
        return inviteService.getInvitedUser(request);
    }

    /**
     * 邀请奖励记录
     */
    @PostMapping("GetRewardRecord")
    @Operation(summary = "邀请奖励记录", description = "邀请奖励记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public InviteRewardRecordResponse getRewardRecord(@RequestBody InviteRewardRecordRequest request) {
        // TODO: 从认证上下文中获取用户ID
         long uid = LoginUtil.getUserId();
         request.setUID(uid);
        return inviteService.getInviteRewardRecord(request);
    }

    /**
     * 被邀请奖励记录
     */
    @PostMapping("GetBeInviteRewardRecord")
    @Operation(summary = "被邀请奖励记录", description = "被邀请奖励记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public InviteRewardRecordResponse getBeInviteRewardRecord(@RequestBody InviteRewardRecordRequest request) {
        // TODO: 从认证上下文中获取用户ID
         long uid = LoginUtil.getUserId();
         request.setUID(uid);
        return inviteService.getBeInviteRewardRecord(request);
    }

    // region 普通邀新

    /**
     * 邀请记录
     */
    @PostMapping("GetInvitedHistory")
    @Operation(summary = "邀请记录", description = "普通邀新邀请记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public InvitedHistoryResponse getInvitedHistory(@RequestBody InvitedHistoryRequest request) {
        // TODO: 从认证上下文中获取用户ID
         long uid = LoginUtil.getUserId();
         request.setUID(uid);
        return inviteService.getInvitedHistory(request);
    }

    /**
     * 获取活动及邀请人的信息
     */
    @PostMapping("GetActivityAndInvitedUser")
    @Operation(summary = "获取活动及邀请人的信息", description = "获取活动及邀请人的信息")
    @IgnoreResponseBodyAdvice
    public ActivityInvitedUserResponse getActivityAndInvitedUser(@RequestBody InvitedUserRequest request) {
        return inviteService.getActivityAndInvitedUser(request);
    }

    /**
     * 获取当前生效的邀请活动
     */
    @PostMapping("GetInvitingActivity")
    @Operation(summary = "获取当前生效的邀请活动", description = "获取当前生效的邀请活动")
    @IgnoreResponseBodyAdvice
    public InvitingActivityResponse getInvitingActivity(@RequestBody InvitingActivityRequest request) {
        return inviteService.getInvitingActivity(request);
    }

    /**
     * 获取当前生效的邀请活动（在线）
     */
    @PostMapping("GetInvitingActivityByOnLine")
    @Operation(summary = "获取当前生效的邀请活动(在线)", description = "获取当前生效的邀请活动（在线）")
    @IgnoreResponseBodyAdvice
    public InvitingActivityResponse getInvitingActivityByOnLine(@RequestBody InvitingActivityRequest request) {
        return inviteService.getInvitingActivityByOnLine(request);
    }
    // endregion

    // region 学生邀新

    /**
     * 邀请记录（学生邀新）
     */
    @PostMapping("GetStudentInvitedHistory")
    @Operation(summary = "邀请记录（学生邀新）", description = "学生邀新邀请记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public InvitedHistoryResponse getStudentInvitedHistory(@RequestBody InvitedHistoryRequest request) {
        // TODO: 从认证上下文中获取用户ID
         long uid = LoginUtil.getUserId();
         request.setUID(uid);
        request.setActivityType(InviteActivityType.STUDENT_INVITE.getCode());
        return inviteService.getInvitedHistory(request);
    }

    /**
     * 获取活动及邀请人的信息（学生邀新）
     */
    @PostMapping("GetStudentActivityAndInvitedUser")
    @Operation(summary = "获取活动及邀请人的信息（学生邀新）", description = "获取活动及邀请人的信息（学生邀新）")
    @IgnoreResponseBodyAdvice
    public ActivityInvitedUserResponse getStudentActivityAndInvitedUser(@RequestBody InvitedUserRequest request) {
        request.setActivityType(InviteActivityType.STUDENT_INVITE.getCode());
        return inviteService.getActivityAndInvitedUser(request);
    }

    /**
     * 获取当前生效的邀请活动（学生邀新）
     */
    @PostMapping("GetStudentInvitingActivity")
    @Operation(summary = "获取当前生效的邀请活动（学生邀新）", description = "获取当前生效的邀请活动（学生邀新）")
    @IgnoreResponseBodyAdvice
    public InvitingActivityResponse getStudentInvitingActivity(@RequestBody InvitingActivityRequest request) {
        request.setActivityType(InviteActivityType.STUDENT_INVITE.getCode());
        return inviteService.getInvitingActivity(request);
    }

    /**
     * 获取当前生效的邀请活动（学生邀新在线）
     */
    @PostMapping("GetStudentInvitingActivityByOnLine")
    @Operation(summary = "获取当前生效的邀请活动（学生邀新在线）", description = "获取当前生效的邀请活动（学生邀新在线）")
    @IgnoreResponseBodyAdvice
    public InvitingActivityResponse getStudentInvitingActivityByOnLine(@RequestBody InvitingActivityRequest request) {
        request.setActivityType(InviteActivityType.STUDENT_INVITE.getCode());
        return inviteService.getInvitingActivityByOnLine(request);
    }
    // endregion

    // region 消息中心2.0

    /**
     * 写入订阅授权的Id
     */
    @PostMapping("AuthApply")
    @Operation(summary = "写入订阅授权的Id", description = "写入订阅授权的Id")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public ResponseModel<Boolean> authApply(@RequestBody AuthApplyRequest request) {
        // TODO: 从认证上下文中获取用户ID
         long uid = LoginUtil.getUserId();
         request.setUID(uid);
        return inviteService.authApply(request);
    }
    // endregion

    // region 补发券

    /**
     * 补发券
     */
    @PostMapping("ReissueCoupon")
    @Operation(summary = "补发券", description = "补发券")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Boolean> reissueCoupon(@RequestBody AuthApplyRequest request) {
        return inviteService.reissueCoupon(request);
    }
    // endregion 补发券

    // region 迁移customv1.api接口

    /**
     * 获取用户信息及卡数据
     */
    @PostMapping("GetUserAndMallCard")
    @Operation(summary = "获取用户信息及卡数据", description = "获取用户信息及卡数据")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public GetUserAndMallCardResponse getUserAndMallCard(@RequestBody CommonRequest request) {
        // TODO: 从认证上下文中获取用户ID
         long uid = LoginUtil.getUserId();
         request.setUID(uid);
        return inviteService.getUserAndMallCard(request);
    }
    // endregion
}