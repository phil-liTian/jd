package com.jd.mallcoo.service.core.service.taskz;

import com.jd.mallcoo.enums.taskz.ExportTaskStatus;
import com.jd.mallcoo.enums.taskz.ExportTaskType;
import com.jd.mallcoo.pojo.taskz.UserExportTask;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.taskz.model.UserExportInfoModel;
import com.jd.mallcoo.service.contract.dto.v1.taskz.param.AddUserExportTaskParam;
import com.jd.mallcoo.service.contract.dto.v1.taskz.param.GetUserExportWaitListParam;
import com.jd.mallcoo.service.contract.dto.v1.taskz.param.UpdateUserExportTaskParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.taskz.UserExportTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.UUID;

/**
 * 导出任务service
 */
@Service
public class ExportTaskService {

    @Autowired
    private UserExportTaskRepository userExportRepo;

    /**
     * 获取一批指定类别下的待处理导出任务
     *
     * @param request
     * @return
     */
    public APIResponse<List<UserExportInfoModel>> getWaitList(GetUserExportWaitListParam request) {
        APIResponse<List<UserExportInfoModel>> response = new APIResponse<>();

        // 基础入参校验
        if (request == null || request.getExportType() == ExportTaskType.None.getCode()) {
            return response.setResponse(APIClientCode.ParamError);
        }

        List<UserExportTask> taskList = userExportRepo.getWaitList(request.getLimit(), request.getExportType());

        response.setData(CouponMapping.INSTANCE.toUserExportInfoModelList(taskList));
        return response;
    }

    /**
     * 新增导出任务
     *
     * @param request
     * @return
     */
    public APIResponse<UserExportInfoModel> addTask(AddUserExportTaskParam request) {
        APIResponse<UserExportInfoModel> response = new APIResponse<>();

        // 基础入参校验
        if (request == null || (request.getMallID() <= 0 && request.getGroupID() <= 0) || request.getExportTaskType() == ExportTaskType.None.getCode()
                || request.getStatus() == ExportTaskStatus.None.getCode()) {
            return response.setResponse(APIClientCode.ParamError);
        }

        // 保存到数据库
        UserExportTask task = CouponMapping.INSTANCE.mapAddUserExportTaskParamToUserExportTask(request);
        task.setCreateTime(LocalDateTime.now());
        task.setExportTiming(task.getExportInTime());
        task.setUniqueID(UUID.randomUUID().toString().replace("-", ""));
        userExportRepo.addInfo(task);

        response.setData(CouponMapping.INSTANCE.toUserExportInfoModel(task));
        return response;
    }

    /**
     * 修改指定导出任务
     *
     * @param request
     * @return
     */
    public APIResponse<UserExportInfoModel> updateTask(UpdateUserExportTaskParam request) {
        APIResponse<UserExportInfoModel> response = new APIResponse<>();
        // 基础入参校验
        if (request == null || request.getID() <= 0 && request.getExportTaskType() == ExportTaskType.None.getCode()
                || request.getStatus() == ExportTaskStatus.None.getCode()) {
            return response.setResponse(APIClientCode.ParamError);
        }

        UserExportTask task = userExportRepo.updateInfo(request);
        if (task == null) {
            return response.setResponse(APIClientCode.DataIsNull, "未找到要修改的任务");
        }

        response.setData(CouponMapping.INSTANCE.toUserExportInfoModel(task));
        return response;
    }
}
