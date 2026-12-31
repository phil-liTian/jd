package com.jd.mallcoo.invitelease.host.service.controller;

import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.service.contract.request.InviteSuccessRequest;
import com.jd.mallcoo.invitelease.service.contract.request.StudentInvitSuccessRequest;
import com.jd.mallcoo.invitelease.service.contract.response.ResponseModel;
import com.jd.mallcoo.invitelease.service.core.service.InviteService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;

/**
 * 邀请控制器
 */
@RestController
@RequestMapping("/Invite")
public class InviteController {

    @Autowired
    private InviteService inviteService;

    /**
     * 注册邀新成功
     * 对应.NET接口：SBSHGCInviteSuccess
     */
    @PostMapping("/SBSHGCInviteSuccess")
    @IgnoreResponseBodyAdvice
    public ResponseModel<String> inviteSuccess(@RequestBody InviteSuccessRequest request) {
        // 设置创建时间和申请时间为当前时间
        LocalDateTime currentTime = LocalDateTime.now();
        request.setCreateTime(currentTime);
        request.setApplyTime(currentTime);
        
        // 调用邀请服务处理业务逻辑
        return inviteService.inviteSuccess(request);
    }

    /**
     * 学生邀新成功
     * 对应.NET接口：StudentInviteSuccess
     */
    @PostMapping("/StudentInviteSuccess")
    @IgnoreResponseBodyAdvice
    public ResponseModel<String> studentInviteSuccess(@RequestBody StudentInvitSuccessRequest request) {
        LocalDateTime currentTime = LocalDateTime.now();
        request.setAuthTime(currentTime);
        request.setApplyTime(currentTime);
        // 调用邀请服务处理业务逻辑
        return inviteService.studentInviteSuccess(request);
    }
}
