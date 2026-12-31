package com.jd.mallcoo.invitelease.host.mp.controller;


import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.host.mp.Permission;
import com.jd.mallcoo.invitelease.mp.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.mp.contract.request.ChangeActivityStatusRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.InviteActivityListRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.InvitingActivityDetailRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.InvitingRecordListRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.InvitingRewardDetailRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.UpdateInvitingActivityRequest;
import com.jd.mallcoo.invitelease.mp.contract.response.*;
import com.jd.mallcoo.invitelease.mp.core.service.InvitingActivityService;
import com.jd.mallcoo.invitelease.mp.core.service.InvitingRecordService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@RestController
@Tag(name = "邀新活动")
@RequestMapping("InviteActivity/")
public class InviteActivityController extends BaseController{

    @Autowired
    private InvitingActivityService activityService;

    @Autowired
    private InvitingRecordService recordService;

    /**
     * partial页面 - 获取邀新活动列表
     *
     * @param request 活动请求参数
     * @return 活动列表
     */
    @PostMapping("ListView")
    @CheckPermission(Permission.InviteActivityList)
    @Operation(summary = "获取邀新活动列表")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Pager<InvitingActivityDto>> listView(@RequestBody InviteActivityListRequest request) {
        
        // 调用Service层获取分页数据
        return activityService.geInvitingActivityList(
                request.getMallId(),
                request.getName(),
                request.getStatus(),
                request.getStartTime(),
                request.getEndTime(),
                null,
                request.getPageIndex(),
                request.getPageSize());
    }

    /**
     * 导出邀请活动列表
     *
     * @param request 导出请求参数
     * @return Excel文件或错误信息
     */
    @GetMapping("ExportInviteList")
    @CheckPermission(Permission.InviteActivityList)
    @IgnoreResponseBodyAdvice
    @Operation(summary = "导出邀请活动列表")
    public ResponseEntity<byte[]> exportInviteList(InviteActivityListRequest request) throws Exception {

        var data = activityService.geInvitingActivityList(
                request.getMallId(),
                request.getName(),
                request.getStatus(),
                request.getStartTime(),
                request.getEndTime(),
                null,
                0,
                10).getData();
        String fileName = "邀请活动列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data.getData(), InvitingActivityDto.class, fileName);
    }

    /**
     * 新增邀新活动
     *
     * @param model 邀新活动信息
     * @return 操作结果
     */
    @PostMapping("DoInviteEdit")
    @CheckPermission(Permission.INVITE_ACTIVITY_EDIT)
    @Operation(summary = "新增邀新活动")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Void> doInviteEdit(@RequestBody UpdateInvitingActivityRequest model) {
        return activityService.doInviteEdit(model);
    }

    /**
     * 编辑邀新活动
     *
     * @param model 邀新活动信息
     * @return 操作结果
     */
    @PostMapping("DoInviteEditV2")
    @CheckPermission(Permission.INVITE_ACTIVITY_EDIT)
    @Operation(summary = "编辑邀新活动")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Void> doInviteEditV2(@RequestBody UpdateInvitingActivityRequest model) {
        return activityService.doInviteEditV2(model);
    }



    /**
     * 获取活动详情
     *
     * @param request 活动详情请求参数
     * @return 活动详情
     */
    @PostMapping("EditInvite")
    @CheckPermission(Permission.INVITE_ACTIVITY_EDIT)
    @Operation(summary = "获取活动详情")
    @IgnoreResponseBodyAdvice
    public ResponseModel<InvitingActivityDto> editInvite(@RequestBody InvitingActivityDetailRequest request) {

        return activityService.getInvitingActivityById(request.getMallId(), request.getId());
    }


    /**
     * 邀请记录view
     * 对应 C# RecordListView 方法
     *
     * @param request 邀请记录列表查询请求参数
     * @return view页面
     */
    @PostMapping("RecordListView")
    @CheckPermission(Permission.InviteActivityList)
    @Operation(summary = "获取邀请记录列表")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Pager<InvitingRecordDto>> recordListView(@RequestBody InvitingRecordListRequest request) {
        
        var listRet = recordService.getInvitingRecordList(
            request.getMallId(), request.getName(), request.getStatus(), request.getIuid(),
            request.getImobile(), request.getInviteType(), request.getIid(),
            parseDate(request.getStartDate()), parseDate(request.getEndDate()),
            request.getPageIndex(), request.getPageSize(), false);

        return listRet;
    }
    
    /**
     * 解析日期字符串
     */
    private LocalDateTime parseDate(String dateStr) {
        if (dateStr == null || dateStr.trim().isEmpty()) {
            return null;
        }
        try {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            LocalDateTime localDateTime = LocalDateTime.parse(dateStr, formatter);

            return localDateTime;
        } catch (Exception e) {
            return null;
        }
    }

    /**
     * 邀请奖励详情
     * 对应 C# Reward 方法
     *
     * @param request 邀请奖励详情请求参数
     * @return 包含活动信息、记录信息和奖励日志的响应
     */
    @PostMapping("Reward")
    @CheckPermission(Permission.InviteActivityList)
    @Operation(summary = "邀请奖励详情")
    @IgnoreResponseBodyAdvice
    public ResponseModel<RewardedDetailResponse> reward(@RequestBody InvitingRewardDetailRequest request) {
        return recordService.getRewardDetail(request.getMallId(), request.getRid());
    }

    /**
     * 导出邀请记录列表
     * 对应 C# ExportRecordList 方法
     *
     * @param request 邀请记录列表查询请求参数
     * @return Excel文件
     */
    @GetMapping("ExportRecordList")
    @CheckPermission(Permission.InviteActivityList)
    @IgnoreResponseBodyAdvice
    @Operation(summary = "导出邀请记录列表")
    public ResponseEntity<byte[]> exportRecordList(InvitingRecordListRequest request) throws Exception {

        // 获取邀请记录列表（不限制分页，pageIndex=0）
        var listRet = recordService.getInvitingRecordList(
            request.getMallId(), request.getName(), request.getStatus(), request.getIuid(),
            request.getImobile(), request.getInviteType(), request.getIid(),
            parseDate(request.getStartDate()), parseDate(request.getEndDate()), 0, 0, true);

        if (listRet == null || listRet.getData() == null || listRet.getData().getData() == null) {
            return ResponseEntity.ok("暂无数据".getBytes());
        }

        // 生成文件名：邀请活动奖励{时间戳}.xlsx
        String fileName = "邀请活动记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".xlsx";

        return easyExcelExport(listRet.getData().getData(), InvitingRecordDto.class, fileName);
    }

    /**
     * 检查是否有在线的邀新活动
     * 对应 C# IsHasOnlineActivity 方法
     *
     * @param request 检查在线活动请求参数
     * @return 包含 success 字段的响应
     */
    @PostMapping("IsHasOnlineActivity")
    @CheckPermission(Permission.INVITE_ACTIVITY_EDIT)
    @Operation(summary = "检查是否有在线的邀新活动")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Boolean> isHasOnlineActivity(@RequestBody ChangeActivityStatusRequest request) {

        return activityService.isHasOnlineActivity(request.getMallId(), request.getId());
    }

    /**
     * 更新邀新活动状态
     * 对应 C# ChangeInviteActivityStatus 方法
     *
     * @param request 更新活动状态请求参数
     * @return 包含 success 字段的响应
     */
    @PostMapping("ChangeInviteActivityStatus")
    @CheckPermission(Permission.INVITE_ACTIVITY_EDIT)
    @Operation(summary = "更新邀新活动状态")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Boolean> changeInviteActivityStatus(@RequestBody ChangeActivityStatusRequest request) {
        
        return activityService.changeInviteActivityStatus(request.getMallId(), request.getId(), request.getStatus());
    }
}
