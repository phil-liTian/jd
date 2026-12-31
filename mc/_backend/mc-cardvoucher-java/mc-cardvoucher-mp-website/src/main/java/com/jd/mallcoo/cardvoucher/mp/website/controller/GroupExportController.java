package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportTaskRequest;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.format.annotation.DateTimeFormat;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * 集团层 - 下载列表控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/GroupExport/")
@Tag(name = "集团导出管理")
@Deprecated
public class GroupExportController extends BaseController {

//    @Autowired
//    private UserExportTaskService uetSer;
//
//    /**
//     * 下载列表
//     *
//     * @return 页面视图
//     */
//    @GetMapping("List")
//    @Operation(summary = "下载列表")
//    public Object list() {
//        Map<String, Object> result = new HashMap<>();
//        result.put("title", "券导出列表下载");
//        return result;
//    }
//
//    /**
//     * 导出列表
//     *
//     * @param request             导出任务
//     * @return 列表视图
//     */
//    @RequestMapping(value = "ListView",method = {RequestMethod.GET,RequestMethod.POST})
//    @Operation(summary = "导出列表")
//    @CheckPermission(PermissionList.CV_GROUP_EXPORT_LIST)
//    public Result<Map<String, Object>> listView(
//            @RequestBody ExportTaskRequest request) {
//        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
//        UserExportTask uet = request.getUet();
//        LocalDateTime createTimeBegin = request.getCreateTimeBegin();
//        LocalDateTime createTimeEnd = request.getCreateTimeEnd();
//        long mGroupID=request.getMGroupID();
//        uet.setGroupID(mGroupID);
//        uet.setUid(currentUser.getId());
//        int pageIndex = request.getPageIndex();
//        int pageSize = request.getPageSize();
//        Result resultData = uetSer.getExportList(uet, createTimeBegin, createTimeEnd, pageIndex, pageSize);
//        Map<String, Object> result = new HashMap<>();
//        if (resultData.getCode() == Code.Success.getCode()) {
////            String pager = new Pager().getJumperForAjax(pageIndex, pageSize, resultData.getCount(), "CardVoucherExport.getList({0})", "pagination");
////            result.put("pager", pager);
//            result.put("list", resultData.getData());
//        }
//        result.put("currentUserName", currentUser.getName());
//        result.put("pageIndex", pageIndex);
//        result.put("pageSize", pageSize);
//        return ResultBuilder.success(result);
//    }
}
