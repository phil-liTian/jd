package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.MpSendUserMsgTask;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.List;

/**
 * 后台发券任务发券结束后给对应用户推送消息通知任务表 仓储
 * 对应 C#: MpSendUserMsgTaskRepository
 */
@Repository
public class MpSendUserMsgTaskRepository extends ExtCardVoucherBaseRepository<MpSendUserMsgTask, Long> {

    private final List<Integer> needHandleTaskStatusList = Arrays.asList(
            TaskStatusEnum.Wait.getCode(), TaskStatusEnum.Fail.getCode());

    /**
     * 获取一批待处理任务
     *
     * @param maxCount 最大次数
     * @param limit    限制数量
     * @return 任务列表
     */
    public List<MpSendUserMsgTask> getWaitList(int maxCount, int limit) {
        QueryWrapper<MpSendUserMsgTask> qw = new QueryWrapper<>();
        qw.in("TaskStatus", needHandleTaskStatusList)
                .lt("`Count`", maxCount)
                .le("ExecTime", LocalDateTime.now())
                .ge("CreateTime", LocalDateTime.now().minusDays(3));
        return getList(qw, limit);
    }

    /**
     * 结束任务
     *
     * @param id         任务ID
     * @param desc       描述
     * @param taskStatus 任务状态
     * @param execTime   执行时间
     */
    public void finish(Long id, String desc, TaskStatusEnum taskStatus, LocalDateTime execTime) {
        UpdateWrapper<MpSendUserMsgTask> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("TaskStatus", taskStatus)
                .setSql("`Count` = `Count` + 1")
                .set("`Desc`", desc)
                .set("UpdateTime", LocalDateTime.now());
        if (execTime != null) {
            uw.set("ExecTime", execTime);
        }

        updateOne(uw);
    }

    /**
     * 添加一条指定后台发券的用户推送任务
     *
     * @param info 后台发券详情信息
     * @return 任务实体
     */
    public MpSendUserMsgTask add(MPPutInInfoTRuleInfo info) {
        QueryWrapper<MpSendUserMsgTask> qw = new QueryWrapper<>();
        qw.eq("UserID", info.getUserID())
                .eq("MPPICRID", info.getMpPutInCouponRuleID());
        MpSendUserMsgTask task = get(qw);

        if (task == null) {
            task = getEntityForMPPutInInfoTRuleInfo(info);
            try {
                insert(task);
                return task;
            } catch (Exception ex) {
                task = get(qw);
            }
        }
        if (task == null) {
            return null;
        }

        UpdateWrapper<MpSendUserMsgTask> uw = new UpdateWrapper<>();
        uw.eq("UserID", info.getUserID())
                .eq("MPPICRID", info.getMpPutInCouponRuleID())
                .setSql("SuccessCount = SuccessCount + 1")
                .set("ExecTime", LocalDateTime.now())
                .set("UpdateTime", LocalDateTime.now());
        return findOneAndUpdate(qw, uw);
    }

    /**
     * 将后台发券明细信息转换为对应的用户消息推送任务
     *
     * @param info 后台发券详情信息
     * @return 任务实体
     */
    private static MpSendUserMsgTask getEntityForMPPutInInfoTRuleInfo(MPPutInInfoTRuleInfo info) {
        MpSendUserMsgTask task = new MpSendUserMsgTask();
        task.setMallID(info.getMallID());
        task.setNodeID(info.getNodeID());
        task.setMpPutInCouponRuleID(info.getMpPutInCouponRuleID());
        task.setUserID(info.getUserID());
        task.setMobile(info.getPhoneNumber());
        task.setSuccessCount(1);
        task.setCount(0);
        task.setTaskStatus(TaskStatusEnum.NeedNotHandle.getCode());
        task.setExecTime(LocalDateTime.now());
        task.setCreateTime(LocalDateTime.now());
        task.setUpdateTime(LocalDateTime.now());
        task.setDesc("目前无需执行");
        return task;
    }

    /**
     * 获取一批需要解禁的任务
     *
     * @param mppicrId 后台发券规则ID
     * @param limit    限制数量
     * @return 任务列表
     */
    public List<MpSendUserMsgTask> getListByNeedNotHandle(long mppicrId, int limit) {
        QueryWrapper<MpSendUserMsgTask> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mppicrId)
                .eq("TaskStatus", TaskStatusEnum.NeedNotHandle.getCode());
        qw.select("id");
        return getList(qw, limit);
    }

    /**
     * 根据ID解禁一批指定的任务（将任务状态从无须执行变更为待执行）
     *
     * @param ids ID集合
     */
    public void lifeBanByIds(List<Long> ids) {
        UpdateWrapper<MpSendUserMsgTask> uw = new UpdateWrapper<>();
        uw.in("id", ids)
                .set("TaskStatus", TaskStatusEnum.Wait)
                .set("ExecTime", LocalDateTime.now())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }
}
