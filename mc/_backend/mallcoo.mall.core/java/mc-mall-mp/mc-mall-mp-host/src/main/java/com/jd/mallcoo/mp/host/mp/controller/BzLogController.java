package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.contract.request.bzlog.BzLogListRequest;
import com.jd.mallcoo.mp.mp.contract.request.bzlog.BzLogLogListRequest;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.BzLogCompareResult;
import com.jd.mallcoo.mp.mp.contract.response.BzLogModel;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bzlog.BzLogQueryCondition;
import com.jd.mallcoo.mp.mp.core.service.BzLogService;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.annotation.Resource;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 业务日志控制器
 * 对应 .NET: Mallcoo.BzLog.MP.WebSite.Controllers.BzLogController
 * <p>
 * 提供业务日志的列表查询、详情查看、对比分析等接口，返回 JSON（ApiResponse）。
 * 权限点：BzlogList
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("BzLog/")
@Tag(name = "业务日志")
public class BzLogController extends BaseController {

    /** 日期时间格式化器（用于解析前端传入的操作时间字符串） */
    private static final DateTimeFormatter dateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Resource
    private BzLogService bzLogService;

    /**
     * 获取业务日志类型下拉数据
     * 对应 .NET: BzLogController.List 中的 ViewBag.BzLogList
     * <p>
     * 返回 Bzlog 基础数据字典列表，供前端渲染下拉框。
     *
     * @return 字典列表
     */
    @GetMapping("getBasicData")
    @Operation(summary = "获取业务日志类型下拉数据")
    public ApiResponse<List<BasicData>> getBasicData() {
        if (!hasPermission("BzlogList")) {
            return fail("无权限");
        }
        List<BasicData> list = bzLogService.getBasicDataList();
        return success(list);
    }

    /**
     * 分页查询业务日志列表
     * 对应 .NET: BzLogController.ListView
     *
     * @param request 查询条件（JSON body）
     * @return 分页结果
     */
    @PostMapping("list")
    @Operation(summary = "分页查询业务日志列表")
    public ApiResponse<Pager<BzLogModel>> list(@RequestBody BzLogListRequest request) {
        if (!hasPermission("BzlogList")) {
            return fail("无权限");
        }
        BzLogQueryCondition condition = BzLogQueryCondition.builder()
                .mallId(request.getMallId())
                .startTime(parseDateTime(request.getStartTime()))
                .endTime(parseDateTime(request.getEndTime()))
                .bzTypeId(request.getBzTypeId())
                .bzRefId(request.getBzRefId())
                .tableName(request.getTableName())
                .operator(request.getOperator())
                .pageIndex(request.getPageIndex() == null ? 1 : request.getPageIndex())
                .pageSize(request.getPageSize() == null ? 10 : request.getPageSize());
        Pager<BzLogModel> pager = bzLogService.pageByCondition(condition);
        return success(pager);
    }

    /**
     * 分页查询业务日志列表（对比全部视图，mallId 可选）
     * 对应 .NET: BzLogController.LogListView
     *
     * @param request 查询条件（JSON body）
     * @return 分页结果
     */
    @PostMapping("logList")
    @Operation(summary = "分页查询业务日志列表（对比全部）")
    public ApiResponse<Pager<BzLogModel>> logList(@RequestBody BzLogLogListRequest request) {
        if (!hasPermission("BzlogList")) {
            return fail("无权限");
        }
        BzLogQueryCondition condition = BzLogQueryCondition.builder()
                .mallId(request.getMallId())
                .startTime(parseDateTime(request.getStartTime()))
                .endTime(parseDateTime(request.getEndTime()))
                .bzRefId(request.getBzRefId())
                .tableName(request.getTableName())
                .operator(request.getOperator())
                .pageIndex(request.getPageIndex() == null ? 1 : request.getPageIndex())
                .pageSize(request.getPageSize() == null ? 10 : request.getPageSize());
        Pager<BzLogModel> pager = bzLogService.pageByConditionForCompare(condition);
        return success(pager);
    }

    /**
     * 查询单条日志详情
     * 对应 .NET: BzLogController.GetLogDetail
     *
     * @param id           日志ID
     * @param doReflection 是否强制重新解析
     * @return 日志模型
     */
    @GetMapping("getLogDetail")
    @Operation(summary = "查询单条日志详情")
    public ApiResponse<BzLogModel> getLogDetail(
            @RequestParam("id") String id,
            @RequestParam(value = "doReflection", defaultValue = "false") boolean doReflection) {
        if (!hasPermission("BzlogList")) {
            return fail("无权限");
        }
        BzLogModel model = bzLogService.getLogDetail(id, doReflection);
        return success(model);
    }

    /**
     * 查询对比数据
     * 对应 .NET: BzLogController.CompareDetails
     * <p>
     * queryType=1：选中两条日志的对比；queryType=2：当前日志与临近上一条的对比。
     *
     * @param firstId   第一条日志ID
     * @param secondId  第二条日志ID（queryType=1 时使用）
     * @param refId     关联业务实体ID（queryType=2 时使用）
     * @param tableName 表名（queryType=2 时使用）
     * @param operaTime 操作时间字符串（queryType=2 时使用）
     * @param queryType 对比类型：1=选中两条对比，2=当前与上一条对比
     * @return 对比结果
     */
    @GetMapping("compareDetails")
    @Operation(summary = "查询对比数据")
    public ApiResponse<BzLogCompareResult> compareDetails(
            @RequestParam("firstId") String firstId,
            @RequestParam(value = "secondId", required = false) String secondId,
            @RequestParam(value = "refId", required = false) String refId,
            @RequestParam(value = "tableName", required = false) String tableName,
            @RequestParam(value = "operaTime", required = false) String operaTime,
            @RequestParam(value = "queryType", defaultValue = "0") int queryType) {
        if (!hasPermission("BzlogList")) {
            return fail("无权限");
        }
        List<BzLogModel> result;
        if (queryType == 1) {
            result = bzLogService.getLogDetailsForCompare(firstId, secondId);
        } else if (queryType == 2) {
            LocalDateTime operateTime = parseDateTime(operaTime);
            if (operateTime == null) {
                return fail("操作时间格式错误");
            }
            result = bzLogService.getLogDetailsByTime(firstId, refId, tableName, operateTime);
        } else {
            return fail("不支持的对比类型");
        }
        BzLogCompareResult compareResult = new BzLogCompareResult(
                result != null ? result.size() : 0, result);
        return success(compareResult);
    }

    /**
     * 解析日期时间字符串
     *
     * @param dateTimeStr 日期时间字符串（yyyy-MM-dd HH:mm:ss）
     * @return LocalDateTime，解析失败返回 null
     */
    private LocalDateTime parseDateTime(String dateTimeStr) {
        if (dateTimeStr == null || dateTimeStr.trim().isEmpty()) {
            return null;
        }
        try {
            return LocalDateTime.parse(dateTimeStr, dateTimeFormatter);
        } catch (Exception e) {
            return null;
        }
    }
}
