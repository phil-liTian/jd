package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UserExportTaskModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportTaskRequest;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.task.UserExportTaskRepository;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.CardVoucherRuleMapping;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户导出任务服务
 * 对应 C#: UserExportTaskService
 */
@Slf4j
@Service
public class UserExportTaskService {

    @Autowired
    private UserExportTaskRepository userExportTaskRepository;


    /**
     * 包内可见，便于单测注入 uid（生产入口走 {@link #getList(ExportTaskRequest)}）。
     */
    public BizResult<ExportListResponse> getList(ExportTaskRequest req) {
        if (req == null) {
            return BizResultUtil.fail("查询参数不能为空");
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        long uid = currentUser != null ? currentUser.getId() : 0L;
        int pageIndex = req.getPageIndex() > 0 ? req.getPageIndex() : 1;
        int pageSize = req.getPageSize() > 0 ? req.getPageSize() : 20;

        Tuple<List<UserExportTask>, Long> data = userExportTaskRepository.getPageList(
                uid,
                req.getExportTaskType(),
                req.getStatus(),
                req.getExportTimeBegin(),
                req.getExportTimeEnd(),
                pageSize,
                pageIndex);

        List<UserExportTaskModel> modelList = CardVoucherRuleMapping.INSTANCE.toUserExportTaskModelList(data.getItem1());
        for (UserExportTaskModel model : modelList) {
            ExportTaskType taskType = CommonEnum.getEnum(model.getExportTaskType(), ExportTaskType.class);
            model.setExportTaskTypeDesc(taskType == null ? "" : taskType.getDesc());
            model.setUserName(currentUser.getName());
            ExportTaskStatus taskStatus = CommonEnum.getEnum(model.getStatus(), ExportTaskStatus.class);
            model.setStatusDesc(taskStatus == null ? "" : taskStatus.getDesc());
        }

        ExportListResponse response = new ExportListResponse();
        response.setList(modelList);
        response.setTotal(data.getItem2() == null ? 0L : data.getItem2());
        return BizResultUtil.success(response);
    }

    /**
     * 新增
     *
     * @param insertModel 插入模型
     */
    public void taskInsert(UserExportTask insertModel) {
        userExportTaskRepository.insert(insertModel);
    }

    /**
     * 查询当前用户当前条件是否在限定时间内再次使用
     *
     * @param userID         用户ID
     * @param queryString    查询条件
     * @param minute         时间（分钟）
     * @param exportTaskType 导出任务类型
     * @return 是否存在
     */
    public boolean getByTimeSlot(long userID, String queryString, int minute, ExportTaskType exportTaskType) {
        return userExportTaskRepository.searchByTimeSlot(userID, queryString, minute, exportTaskType);
    }

    /**
     * 将任务导出状态置为成功
     *
     * @param id          任务主键ID
     * @param downloadUrl 下载地址
     */
    public void success(long id, String downloadUrl) {
        userExportTaskRepository.updateStatusAndUrl(id, downloadUrl, ExportTaskStatus.ExportSuccess, "导出成功.", LocalDateTime.now());
    }

    /**
     * 将任务导出状态置为失败
     *
     * @param id   任务主键ID
     * @param desc 失败原因
     */
    public void fail(long id, String desc) {
        userExportTaskRepository.updateStatus(id, ExportTaskStatus.Failure, desc, LocalDateTime.now());
    }

    /**
     * 获取指定的下载明细
     *
     * @param id  下载任务ID
     * @param uid 用户ID
     * @return 导出任务
     */
    public UserExportTask getByID(long id, long uid) {
        return userExportTaskRepository.getByID(id, uid);
    }

    /**
     * 根据唯一标识获取下载明细
     *
     * @param uniqueId 唯一标识
     * @return 导出任务
     */
    public UserExportTask getByUniqueID(String uniqueId) {
        return userExportTaskRepository.getByUniqueID(uniqueId);
    }


}
