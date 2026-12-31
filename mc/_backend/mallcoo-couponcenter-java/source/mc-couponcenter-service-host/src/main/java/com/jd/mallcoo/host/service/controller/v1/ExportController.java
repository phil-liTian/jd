package com.jd.mallcoo.host.service.controller.v1;

import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.taskz.model.UserExportInfoModel;
import com.jd.mallcoo.service.contract.dto.v1.taskz.param.AddUserExportTaskParam;
import com.jd.mallcoo.service.contract.dto.v1.taskz.param.UpdateUserExportTaskParam;
import com.jd.mallcoo.service.contract.dto.v1.taskz.param.GetUserExportWaitListParam;
import com.jd.mallcoo.service.core.service.taskz.ExportTaskService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 导出任务相关接口
 */
@RestController
@RequestMapping("ExportTask/v1")
@Api(tags = "导出任务相关接口")
public class ExportController {

    // 服务注入
    @Autowired
    private ExportTaskService exportTaskService;

    // 获取一批指定类别下的待处理导出任务
    /**
     * 获取一批指定类别下的待处理导出任务
     * @param request 请求参数
     * @return APIResponse<List<UserExportInfoModel>>
     */
    @PostMapping("GetWaitList")
    @ApiOperation(value = "获取一批指定类别下的待处理导出任务")
    public APIResponse<List<UserExportInfoModel>> getWaitList(@RequestBody GetUserExportWaitListParam request) {
        return exportTaskService.getWaitList(request);
    }

    // 新增导出任务
    /**
     * 新增导出任务
     * @param request 请求参数
     * @return APIResponse<UserExportInfoModel>
     */
    @PostMapping("AddTask")
    @ApiOperation(value = "新增导出任务")
    public APIResponse<UserExportInfoModel> addTask(@RequestBody AddUserExportTaskParam request) {
        return exportTaskService.addTask(request);
    }

    // 修改指定导出任务
    /**
     * 修改指定导出任务
     * @param request 请求参数
     * @return APIResponse<UserExportInfoModel>
     */
    @PostMapping("UpdateTask")
    @ApiOperation(value = "修改指定导出任务")
    public APIResponse<UserExportInfoModel> updateTask(@RequestBody UpdateUserExportTaskParam request) {
        return exportTaskService.updateTask(request);
    }
}