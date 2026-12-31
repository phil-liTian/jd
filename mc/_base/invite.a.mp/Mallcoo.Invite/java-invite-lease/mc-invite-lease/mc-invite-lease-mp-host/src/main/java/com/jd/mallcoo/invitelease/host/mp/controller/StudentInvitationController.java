package com.jd.mallcoo.invitelease.host.mp.controller;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.common.enums.InviteActivityType;
import com.jd.mallcoo.invitelease.common.enums.InviteRecordType;
import com.jd.mallcoo.invitelease.host.mp.Permission;
import com.jd.mallcoo.invitelease.mp.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.mp.contract.request.ChangeActivityStatusRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.InviteActivityListRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.InvitingActivityDetailRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.InvitingRecordListRequest;
import com.jd.mallcoo.invitelease.mp.contract.request.UpdateInvitingActivityRequest;
import com.jd.mallcoo.invitelease.mp.contract.response.InvitingActivityDto;
import com.jd.mallcoo.invitelease.mp.contract.response.InvitingRecordDto;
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

/**
 * 学生邀新活动控制器
 * 对应 C# StudentInvitationController
 * @author mallcoo
 */
@RestController
@Tag(name = "学生邀新活动")
@RequestMapping("StudentInvitation/")
public class StudentInvitationController extends BaseController {

    @Autowired
    private InvitingActivityService activityService;

    @Autowired
    private InvitingRecordService recordService;

    /**
     * 获取学生邀新活动列表
     * 对应 C# ListView 方法
     *
     * @param request 活动列表查询请求参数
     * @return 活动列表
     */
    @PostMapping("ListView")
    @CheckPermission(Permission.STUDENT_INVITATION_LIST)
    @Operation(summary = "获取学生邀新活动列表")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Pager<InvitingActivityDto>> listView(@RequestBody InviteActivityListRequest request) {
        
        // 调用Service层获取分页数据，活动类型为学生邀新
        return activityService.geInvitingActivityList(
                request.getMallId(), request.getName(), request.getStatus(),
                request.getStartTime(), request.getEndTime(),
                InviteActivityType.STUDENT_INVITE.getCode(),
                request.getPageIndex(), request.getPageSize());
    }

    /**
     * 导出学生邀新活动列表
     * 对应 C# ExportInviteList 方法
     *
     * @param request 活动列表查询请求参数
     * @return Excel文件或错误信息
     */
    @GetMapping("ExportInviteList")
    @CheckPermission(Permission.STUDENT_INVITATION_LIST)
    @IgnoreResponseBodyAdvice
    @Operation(summary = "导出学生邀新活动列表")
    public ResponseEntity<byte[]> exportInviteList(InviteActivityListRequest request) throws Exception {

        var data = activityService.geInvitingActivityList(
                request.getMallId(), request.getName(), request.getStatus(),
                request.getStartTime(), request.getEndTime(),
                InviteActivityType.STUDENT_INVITE.getCode(), 0, 10);
        String fileName = "学生邀新活动-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".xlsx";
//        if (data == null || data.getData() == null) {
//            return ResponseEntity.ok("暂无数据".getBytes());
//        }
        return easyExcelExport(data.getData().getData(), InvitingActivityDto.class, fileName);
    }

    /**
     * 获取学生邀新活动详情（新增/编辑）
     * 对应 C# EditInvite 方法
     *
     * @param request 活动详情请求参数
     * @return 活动详情
     */
    @PostMapping("EditInvite")
    @CheckPermission(Permission.STUDENT_INVITATION_EDIT)
    @Operation(summary = "获取学生邀新活动详情")
    @IgnoreResponseBodyAdvice
    public ResponseModel<InvitingActivityDto> editInvite(@RequestBody InvitingActivityDetailRequest request) {

        return activityService.getInvitingActivityById(request.getMallId(), request.getId());
    }

    /**
     * 新增学生邀新活动
     * 对应 C# DoInviteEdit 方法
     *
     * @param model 学生邀新活动信息
     * @return 操作结果
     */
    @PostMapping("DoInviteEdit")
    @CheckPermission(Permission.STUDENT_INVITATION_EDIT)
    @Operation(summary = "新增学生邀新活动")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Void> doInviteEdit(@RequestBody UpdateInvitingActivityRequest model) {
        // 设置活动类型为学生邀新
        model.setActivityType(InviteActivityType.STUDENT_INVITE.getCode());
        return activityService.doInviteEdit(model);
    }

    /**
     * 编辑学生邀新活动
     * 对应 C# DoInviteEditV2 方法
     *
     * @param model 学生邀新活动信息
     * @return 操作结果
     */
    @PostMapping("DoInviteEditV2")
    @CheckPermission(Permission.STUDENT_INVITATION_EDIT)
    @Operation(summary = "编辑学生邀新活动")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Void> doInviteEditV2(@RequestBody UpdateInvitingActivityRequest model) {
        // 设置活动类型为学生邀新
        model.setActivityType(InviteActivityType.STUDENT_INVITE.getCode());
        return activityService.doInviteEditV2(model);
    }

    /**
     * 学生邀新记录view
     * 对应 C# RecordListView 方法
     *
     * @param request 邀请记录列表查询请求参数
     * @return view页面
     */
    @PostMapping("RecordListView")
    @CheckPermission(Permission.STUDENT_INVITATION_LIST)
    @Operation(summary = "获取学生邀新记录列表")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Pager<InvitingRecordDto>> recordListView(@RequestBody InvitingRecordListRequest request) {
        
        var listRet = recordService.getInvitingRecordList(
            request.getMallId(), request.getName(), request.getStatus(), request.getIuid(),
            request.getImobile(), InviteRecordType.STUDENT_INVITE.getCode(), request.getIid(),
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
     * 导出学生邀新记录列表
     * 对应 C# ExportRecordList 方法
     *
     * @param request 邀请记录列表查询请求参数
     * @return Excel文件
     */
    @GetMapping("ExportRecordList")
    @CheckPermission(Permission.STUDENT_INVITATION_LIST)
    @IgnoreResponseBodyAdvice
    @Operation(summary = "导出学生邀新记录列表")
    public ResponseEntity<byte[]> exportRecordList(InvitingRecordListRequest request) throws Exception {

        // 获取学生邀新记录列表（不限制分页，pageIndex=0，邀请类型为学生邀新）
        var listRet = recordService.getInvitingRecordList(
            request.getMallId(), request.getName(), request.getStatus(), request.getIuid(),
            request.getImobile(), InviteRecordType.STUDENT_INVITE.getCode(), request.getIid(),
                parseDate(request.getStartDate()), parseDate(request.getEndDate()), 0, 0, true);

//        if (listRet == null || listRet.getData() == null || listRet.getData().getData() == null) {
//            return ResponseEntity.ok("暂无数据".getBytes());
//        }

        // 生成文件名：学生邀新活动奖励{时间戳}.xlsx
        String fileName = "学生邀新活动记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".xlsx";

        return easyExcelExport(listRet.getData().getData(), InvitingRecordDto.class, fileName);
    }

    /**
     * 更新学生邀新活动状态
     * 对应 C# ChangeInviteActivityStatus 方法
     *
     * @param request 更新活动状态请求参数
     * @return 包含 success 字段的响应
     */
    @PostMapping("ChangeInviteActivityStatus")
    @CheckPermission(Permission.STUDENT_INVITATION_EDIT)
    @Operation(summary = "更新学生邀新活动状态")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Boolean> changeInviteActivityStatus(@RequestBody ChangeActivityStatusRequest request) {

        return activityService.changeInviteActivityStatus(request.getMallId(), request.getId(), request.getStatus());

    }
}