package com.jd.mallcoo.crm.mp.web.controllers;

import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.crm.mp.contract.request.ExportTaskPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.domain.ExportTaskPageQueryParam;
import com.jd.mallcoo.crm.mp.objmapping.ExportTaskMapping;
import com.jd.mallcoo.crm.mp.service.ExportTaskMpService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.DownloadRecord;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import java.util.List;

/**
 * 下载中心
 *
 * @author GYH
 * @date 2020-11-09
 */
@RestController
@Api
@CheckMaint("XTCRM3.0")
public class ExportTaskController {
    @Resource
    private ExportTaskMpService exportTaskMpService;

    @PostMapping("/exporttask/page")
    @CheckPermission(PermissionList.DOWNLOAD_LIST)
    @ApiOperation("分页查询导出任务列表")
    public BizResult<Page<ExportTaskDTO>> listPage(@RequestBody @Validated ExportTaskPageQueryRequest request) {
        ExportTaskPageQueryParam param = ExportTaskMapping.INSTANCE.toParam(request);
        IPage<ExportTask> exportTaskPage = exportTaskMpService.getExportTaskList(param);
        List<ExportTaskDTO> list = ExportTaskMapping.INSTANCE.toDTO(exportTaskPage.getRecords());
        Page<ExportTaskDTO> data = new Page<>(request.getPageIndex(), request.getPageSize(), exportTaskPage.getTotal(), list);

        return new BizResult<>(data);
    }

    @GetMapping("/exporttask/detail")
    @CheckPermission(PermissionList.DOWNLOAD_LIST)
    @ApiOperation("导出任务详情")
    @ApiImplicitParam(dataType = "query", name = "taskId", value = "任务id", required = true)
    public BizResult<ExportTaskDetailDTO> Detail(@RequestParam @Validated Long taskId) {
        ExportTask exportTask = exportTaskMpService.getExportTaskDetail(taskId);
        if (exportTask == null) {
            return new BizResult<>(0, "下载任务不存在");
        }
        if (exportTask.getCreaterId() != AuthContextUtil.getCurrentUser().getId()) {
            return new BizResult<>(0, "当前任务不属于您，请检查参数");
        }

        List<DownloadRecord> downloadRecordList = exportTaskMpService.getDownloadRecordList(taskId);
        ExportTaskDetailDTO exportTaskDetail = ExportTaskMapping.INSTANCE.toDetail(exportTask);
        List<DownloadRecordDTO> downloadRecordDTOList = ExportTaskMapping.INSTANCE.toDownloadDTO(downloadRecordList);
        exportTaskDetail.setDownloadRecordList(downloadRecordDTOList);
        return new BizResult<>(exportTaskDetail);
    }
}
