package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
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
                .set("``Desc``", uet.getDesc());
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
        QueryWrapper<UserExportTask> readQw = new QueryWrapper<>();
        readQw.eq("id", uet.getId());

        UpdateWrapper<UserExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", uet.getId())
                .set("Status", ExportTaskStatus.ExportIn.getCode())
                .set("ExportInTime", LocalDateTime.now());
        findOneAndUpdate(readQw, uw);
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
                .eq("ExportTaskType", exportTaskType.getCode())
                .eq("QueryString", queryString)
                .ge("CreateTime", timeLimit)
                .ne("Status", ExportTaskStatus.Failure.getCode());
        List<UserExportTask> list = getList(qw);
        return list != null && !list.isEmpty();
    }

    /**
     * 分页查询当前用户导出任务
     *
     * @param uid             用户 ID
     * @param exportTaskType  导出类型；null 不过滤
     * @param status          导出状态；null 不过滤
     * @param exportTimeBegin 导出时间起（ExportInTime）
     * @param exportTimeEnd   导出时间止（ExportInTime）
     * @param pageSize        数量
     * @param pageIndex       页数
     * @return Tuple(列表, 总数)
     */
    public Tuple getPageList(long uid, Integer exportTaskType, Integer status,
                             LocalDateTime exportTimeBegin, LocalDateTime exportTimeEnd,
                             int pageSize, int pageIndex) {
        QueryWrapper<UserExportTask> countQw = buildSelectWhere(
                uid, exportTaskType, status, exportTimeBegin, exportTimeEnd);
        long count = count(countQw);

        QueryWrapper<UserExportTask> qw = buildSelectWhere(
                uid, exportTaskType, status, exportTimeBegin, exportTimeEnd);
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id");
        qw.last("LIMIT " + skip + ", " + pageSize);
        List<UserExportTask> dataList = getList(qw);

        return new Tuple(dataList, count);
    }

    /**
     * 列表查询条件：按当前用户 UID；可选导出类型、状态、导出时间范围。
     */
    QueryWrapper<UserExportTask> buildSelectWhere(long uid, Integer exportTaskType, Integer status,
                                                  LocalDateTime exportTimeBegin,
                                                  LocalDateTime exportTimeEnd) {
        QueryWrapper<UserExportTask> qw = new QueryWrapper<>();
        qw.eq("UID", uid);
        if (exportTaskType != null) {
            qw.eq("ExportTaskType", exportTaskType);
        }
        if (status != null) {
            qw.eq("Status", status);
        }
        if (exportTimeBegin != null && exportTimeEnd != null) {
            if (!exportTimeEnd.isBefore(exportTimeBegin)) {
                qw.ge("ExportInTime", exportTimeBegin).le("ExportInTime", exportTimeEnd);
            }
        } else if (exportTimeBegin != null) {
            qw.ge("ExportInTime", exportTimeBegin);
        } else if (exportTimeEnd != null) {
            qw.le("ExportInTime", exportTimeEnd);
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
        uw.eq("Status", exportTaskStatus.getCode()).le("ExportInTime", dt)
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
}
