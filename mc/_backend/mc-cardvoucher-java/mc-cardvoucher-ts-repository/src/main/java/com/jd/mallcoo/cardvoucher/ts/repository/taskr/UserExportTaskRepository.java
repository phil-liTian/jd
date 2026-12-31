package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户导出任务仓储
 * 对应 C#: UserExportTaskRepository (Mc.CardVoucher.MP.Repository.Task)
 */
@Repository
public class UserExportTaskRepository extends CardVoucherBaseRepository<UserExportTask, Long> {

    /**
     * 获取一批待处理任务
     *
     * @param limit          一批次获取的数量
     * @param exportTaskType 获取的任务类别
     * @return 用户导出任务列表
     */
    public List<UserExportTask> getWaitList(int limit, ExportTaskType exportTaskType) {
        LocalDateTime fiveDaysAgo = LocalDateTime.now().minusDays(5);

        QueryWrapper<UserExportTask> qw = new QueryWrapper<>();
        qw.ge("CreateTime", fiveDaysAgo)
                .eq("Status", ExportTaskStatus.Queue.getCode())
                .eq("ExportTaskType", exportTaskType.getCode())
                .le("ExportTiming", LocalDateTime.now());
        qw.last("LIMIT " + limit);
        return getList(qw);
    }

    /**
     * 把任务状态改为失败
     *
     * @param uet 用户导出任务表
     */
    public void failure(UserExportTask uet) {
        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", uet.getId())
                .set("Status", ExportTaskStatus.Failure.getCode())
                .set("`Desc`", uet.getDesc());
        updateOne(uw);
    }

    /**
     * 把任务状态改为成功
     *
     * @param uet 用户导出任务表
     */
    public void success(UserExportTask uet) {
        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", uet.getId())
                .set("ExportEndTime", LocalDateTime.now())
                .set("Status", ExportTaskStatus.ExportSuccess.getCode())
                .set("`Desc`", uet.getDesc())
                .set("DownloadUrl", uet.getDownloadUrl());
        updateOne(uw);
    }

    /**
     * 把任务状态改为导出中
     *
     * @param uet 用户导出任务表
     */
    public void exportIn(UserExportTask uet) {
        QueryWrapper<UserExportTask> qw = new QueryWrapper<>();
        qw.eq("id", uet.getId());

        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", uet.getId())
                .set("Status", ExportTaskStatus.ExportIn.getCode())
                .set("ExportInTime", LocalDateTime.now());

        findOneAndUpdate(qw, uw);
    }

    /**
     * 判断用户在限定时间内条件是否再次使用
     *
     * @param userId         用户ID
     * @param queryString    条件
     * @param minute         时间限制
     * @param exportTaskType 导出任务类型
     * @return 是否存在
     */
    public boolean searchByTimeSlot(long userId, String queryString, int minute, ExportTaskType exportTaskType) {
        LocalDateTime timeLimit = LocalDateTime.now().minusMinutes(minute);

        QueryWrapper<UserExportTask> qw = new QueryWrapper<>();
        qw.eq("UID", userId)
                .eq("ExportTaskType", exportTaskType)
                .eq("QueryString", queryString)
                .ge("CreateTime", timeLimit)
                .ne("Status", ExportTaskStatus.Failure.getCode());

        List<UserExportTask> list = getList(qw);
        return list != null && !list.isEmpty();
    }

    /**
     * 查询
     *
     * @param uet             导出条件
     * @param createTimeBegin 导出时间[开始]
     * @param createTimeEnd   导出时间[结束]
     * @param pageSize        数量
     * @param pageIndex       页数
     * @return Tuple(列表, 总数)
     */
    public Tuple getPageList(UserExportTask uet, LocalDateTime createTimeBegin,
                             LocalDateTime createTimeEnd, int pageSize, int pageIndex) {
        QueryWrapper<UserExportTask> qw = getSelectWhere(uet, createTimeBegin, createTimeEnd);

        long count = count(qw);

        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id");
        qw.last("LIMIT " + skip + ", " + pageSize);

        List<UserExportTask> dataList = getList(qw);

        return new Tuple(dataList, count);
    }

    /**
     * 获取查询条件
     *
     * @param uet             用户导出任务
     * @param createTimeBegin 导出时间[开始]
     * @param createTimeEnd   导出时间[结束]
     * @return 查询条件
     */
    private QueryWrapper<UserExportTask> getSelectWhere(UserExportTask uet, LocalDateTime createTimeBegin, LocalDateTime createTimeEnd) {
        QueryWrapper<UserExportTask> qw = new QueryWrapper<>();
        qw.eq("UID", uet.getUid());

        if (uet.getGroupID() > 0) {
            qw.eq("MallID", 0L).eq("GroupID", uet.getGroupID());
        } else {
            qw.eq("MallID", uet.getMallID());
        }

        if (uet.getExportTaskType() > 0) {
            qw.eq("ExportTaskType", uet.getExportTaskType());
        }

        if (uet.getStatus() > 0) {
            qw.eq("Status", uet.getStatus());
        }

        if (createTimeBegin != null) {
            qw.ge("ExportInTime", createTimeBegin);
        }

        if (createTimeEnd != null) {
            qw.le("ExportInTime", createTimeEnd);
        }

        return qw;
    }

    /**
     * 获取指定的下载明细
     *
     * @param id  下载任务ID
     * @param uid 用户ID
     * @return 用户导出任务
     */
    public UserExportTask getByID(long id, long uid) {
        QueryWrapper<UserExportTask> qw = new QueryWrapper<>();
        qw.eq("id", id).eq("UID", uid);
        return get(qw);
    }

    /**
     * 记录导出数据量
     *
     * @param id    任务ID
     * @param count 数据量
     */
    public void recordDataCount(long id, long count) {
        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", id).set("`Count`", count);
        updateOne(uw);
    }

    public void updateExpiredStatus(ExportTaskStatus exportTaskStatus, LocalDateTime dt, ExportTaskStatus upStatus, String format) {
        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("Status", exportTaskStatus.getCode())
                .le("ExportInTime", dt)
                .set("Status", upStatus.getCode())
                .set("`Desc`", format);
        updateMany(uw);
    }

    public void updateStatusAndUrl(long id, String downloadUrl, ExportTaskStatus exportTaskStatus, String desc, LocalDateTime now) {
        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("ExportEndTime", now)
                .set("Status", exportTaskStatus.getCode())
                .set("`Desc`", desc)
                .set("DownloadUrl", downloadUrl);
        updateOne(uw);
    }

    public void updateStatus(long id, ExportTaskStatus exportTaskStatus, String desc, LocalDateTime now) {
        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("ExportEndTime", now)
                .set("Status", exportTaskStatus.getCode())
                .set("`Desc`", desc);
        updateOne(uw);
    }

    public UserExportTask getByUniqueID(String uniqueId) {
        QueryWrapper<UserExportTask> qw = new QueryWrapper<>();
        qw.eq("UniqueID", uniqueId);
        return get(qw);
    }

    /**
     * 券码发放完成后把关联的 UserExportTask 回置为排队中（交由后续 Excel 期处理）。
     * 记录实际成功数量与完成描述；<b>不设置 ExportEndTime</b>（本期不产出文件，任务尚未真正结束）。
     *
     * @param id           UserExportTask 主键
     * @param successCount 发券成功数量（作为可导出条数）
     * @param desc         完成描述
     */
    public void resetToQueue(long id, long successCount, String desc) {
        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("Status", ExportTaskStatus.Queue.getCode())
                .set("`Count`", successCount)
                .set("`Desc`", desc);
        updateOne(uw);
    }
}
